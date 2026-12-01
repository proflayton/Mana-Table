using Mana.Contracts;
using Mana.Renderer;
using Mana.Table.Presentation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Rectangle = Microsoft.Xna.Framework.Rectangle;
using Point = Microsoft.Xna.Framework.Point;
using ButtonState = Microsoft.Xna.Framework.Input.ButtonState;
using Keys = Microsoft.Xna.Framework.Input.Keys;

namespace Mana.Table;

internal sealed partial class TableApplication
{
    private static readonly Rectangle BoardViewport = new(0, 54, 1600, 724);
    private readonly BoardViewMotion boardViewMotion = new();
    private BoardView boardView = BoardView.Identity;
    private bool followTurnEnabled, boardPointerActivity, boardViewportChanged;
    private Point boardViewport;
    private BoardView? manualBoardView;
    private bool boardPanning, boardKeyboardPanning;
    private Point boardPanOrigin;
    private BoardView boardPanView;

    private void UpdateBoardCamera(MouseState mouse, KeyboardState keys, TimeSpan elapsed, bool keyboardAvailable)
    {
        if (!TableStudyEnabled || CardCollectionOpen || OverlayOpen || turnPassRequest != null
            || textFocus || chatFocus || dragging || readingId != null || mouse.LeftButton == ButtonState.Pressed) {
            boardPanning = false; return;
        }
        if (keyboardAvailable && keys.IsKeyDown(Keys.Home) && previousKeys.IsKeyUp(Keys.Home)) {
            manualBoardView = null; boardPanning = false; SetStudyFocus(null); return;
        }
        if (keyboardAvailable && !boardPanning && pressed == null
            && mouse.LeftButton == ButtonState.Released && mouse.MiddleButton == ButtonState.Released) {
            var delta = CameraKeyboardPan.Offset(keys, elapsed);
            if (delta != Vector2.Zero) {
                manualBoardView = boardView with { Offset = boardView.Offset + delta };
                boardKeyboardPanning = true;
                session.CancelAdvance();
            }
        }
        // Retain pointer capture until release, including outside the board.
        if (!BoardViewport.Contains(pointer) && !boardPanning) return;
        int wheel = mouse.ScrollWheelValue - previousMouse.ScrollWheelValue;
        if (wheel != 0 && pressed == null) {
            var start = manualBoardView ?? boardView;
            float scale = Math.Clamp(start.Scale * MathF.Pow(1.18f, wheel / 120f), .45f, 8);
            manualBoardView = new(pointer.ToVector2() - start.Inverse(pointer.ToVector2()) * scale, scale);
            session.CancelAdvance();
        }
        if (mouse.MiddleButton == ButtonState.Pressed && previousMouse.MiddleButton == ButtonState.Released && pressed == null) {
            boardPanning = true; boardPanOrigin = pointer; boardPanView = boardView;
            session.CancelAdvance();
        }
        if (boardPanning && mouse.MiddleButton == ButtonState.Pressed)
            manualBoardView = boardPanView with { Offset = boardPanView.Offset + (pointer - boardPanOrigin).ToVector2() };
        if (mouse.MiddleButton == ButtonState.Released) boardPanning = false;
    }

    private void SetTurnFollow(bool enabled)
    {
        followTurnEnabled = enabled;
        if (enabled) boardViewMotion.Resume();
        else { manualBoardView = null; boardPanning = false; boardViewMotion.Reset(); boardView = BoardView.Identity; }
    }

    private void UpdateBoardView()
    {
        if (match is not { } state || tableScene == null) {
            boardViewMotion.Reset(); boardView = BoardView.Identity; return;
        }
        if (TableStudyEnabled) {
            var targetView = manualBoardView ?? (StudyFocusActive
                ? FrameStudyMat(tableScene.Seat(studyFocusOwner!.Value).Geometry,
                    tableScene.Seat(state.ViewerId).Geometry, state.Viewer)
                : TableViewGeometry.Overview(tableScene));
            boardView = boardViewMotion.Navigate(state.Id, state.ViewerId, targetView, now, preferences.ReducedMotion,
                dragging || pressed?.Card != null || readingId != null || OverlayOpen,
                direct: boardPanning || boardKeyboardPanning);
            return;
        }
        bool enabled = followTurnEnabled && !TableStudyEnabled && state.Players.Length is 3 or 4;
        bool blocked = OverlayOpen || readingId != null || matchPresentation.Cards.HasReaderTransition
            || pressed != null || dragging || previousMouse.LeftButton == ButtonState.Pressed
            || boardViewportChanged || boardPointerActivity && pointer.Y is >= 54 and < 778
            || HitAt(pointer)?.Card != null || state.Stack.Length > 0 || state.Combat != null
            || state.Decision is { Payload: not PriorityPayload }
            || state.DecisionOwnerId != null && state.ActionClass is not ("priority" or "waiting");
        Vector2 target = state.ActivePlayerId == state.ViewerId ? Vector2.Zero
            : TableLayout.SeatIndex(state, state.ActivePlayerId.GetValueOrDefault(state.ViewerId)) switch {
                0 => new(28, 0), 1 => new(0, 8), 2 => new(-28, 0), _ => Vector2.Zero
            };
        var footprints = enabled ? TableViewGeometry.BoardFootprints(tableScene).ToList() : [];
        if (enabled) {
            // Existing displayed poses include transient elevation/flight. Guard
            // those too, without retaining faces in the view controller.
            foreach (var card in matchPresentation.Cards.Cards.Where(card => card.Request.UsesTableCamera && !card.Focused))
                footprints.Add(boardView.Inverse(card.Display).Bounds);
        }
        boardView = boardViewMotion.Update(new(state.Id, state.Turn, state.ActivePlayerId, state.ViewerId,
            state.Players.Length, enabled, blocked, session.NeedsRecovery, preferences.ReducedMotion, target),
            now, footprints, enabled ? TableViewGeometry.FixedReservations(state, tableScene) : [], new(0, 54, 1600, 724));
    }

    private BoardView FrameStudyMat(SeatGeometry subject, SeatGeometry localSeat, Player? viewer)
    {
        // Frame the complete physical setup, including zones beside the cloth.
        // A near-seat row needs the clear width between both side portraits.
        var mat = TableViewGeometry.PlayerSetupBounds(subject);
        var area = subject.Frame.IsLocal ? new Rectangle(160, 170, 1280, 530) : new Rectangle(195, 170, 995, 530);
        // Reachable cards and captions must clear fixed local controls. Keep
        // the normal zoom when the complete setup can move clear.
        var occupied = localSeat.TurnControls.Reservations.ToList();
        occupied.AddRange(seatReadoutPlans.Values.SelectMany(plan => plan.Pieces));
        occupied.Add(new((int)localSeat.Hero.X - 55, (int)localSeat.Hero.Y - 55, 110, 110));
        // Reserve the physical counter space even while empty, so receiving a
        // first counter does not move an already focused battlefield.
        if (localSeat.PublicCounterArea is { } counters) occupied.Add(counters);
        if (viewer is { } player) {
            if (PlanManaHalo(player, 3).Bounds is { IsEmpty: false } mana) occupied.Add(mana);
        }
        var complete = Frame(mat, area);
        if (complete.Scale > 1 || subject.PlaymatBounds is not { } battlefield) return complete;
        // A long off-cloth row must not turn battlefield focus into a zoom-out.
        // Frame the field higher in the same workspace; its nearby zones keep
        // their anchors and remain available through the overview and panning.
        var field = Frame(battlefield, new(160, 92, 1280, 608));
        return field.Scale > complete.Scale ? field : complete;

        BoardView Frame(Rectangle bounds, Rectangle viewport) {
            var preferred = BoardView.Frame(bounds, viewport);
            var shown = preferred.Apply(bounds);
            if (DecisionWorkspaceLayout.TranslateComplete([shown], viewport, occupied) is { } clear)
                return preferred with { Offset = preferred.Offset + (clear.Location - shown.Location).ToVector2() };
            return DecisionWorkspaceLayout.Fit(shown, viewport, occupied) is { } fitted
                ? BoardView.Frame(bounds, fitted) : BoardView.Identity;
        }
    }
}
