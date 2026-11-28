using Mana.Contracts;

namespace Mana.Runtime;

/// <summary>Admission facts shared by human readback and the host's owned AI
/// reads. Validation grants no command, source offer, or inspection authority.</summary>
public static class GameplayObservation
{
    public static void ValidateAudience(GameSnapshot? state, string? gameId, int? seatId)
    {
        if (state != null && (gameId != null && state.Id != gameId || seatId != null && state.ViewerId != seatId))
            throw new IOException("The match connection returned an observation for another game or viewer.");
    }

    public static void Validate(GameSnapshot? previous, GameSnapshot? state, string? gameId = null, int? seatId = null)
    {
        ValidateAudience(state, gameId ?? previous?.Id, seatId ?? previous?.ViewerId);
        bool currentPrefix = previous == null || state == null || state.Revision >= previous.Revision;
        if (previous != null && currentPrefix) UndoFacts.ValidateProgress(previous, state);
        ValidateExecutions(currentPrefix ? previous : null, state);
        if (state == null) return;
        FiniteResolutionFacts.Validate(state); FiniteStackYieldFacts.Validate(state);
        PriorityContinuationFacts.Validate(state); HumanParticipationFacts.Validate(state);
        MatchProgressWitness.Validate(state);
    }

    public static void ValidateExecutions(GameSnapshot? previous, GameSnapshot? state)
    {
        if (state == null) return;
        ExecutionFrames.Validate(state);
        if (state.Executions is { } frame && previous?.Id == state.Id && previous.ViewerId == state.ViewerId
                && frame.LastSequence < (previous.Executions?.LastSequence ?? 0))
            throw new ArgumentException("Execution history cannot move backward within one game and viewer.", nameof(state));
    }
}
