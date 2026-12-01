using System.Collections.Immutable;
using System.Diagnostics;
using System.Text.Json;
using Mana.AI;
using Mana.Contracts;
using Mana.Forge;

namespace Mana.Table;

internal sealed record AiGoldenResult(string Id, bool Passed, string Detail, int PublicComparisons,
    int AcceptedCommands, int Steps, double ElapsedMilliseconds, string StopReason, JsonElement Evidence);

// The test-only JVM entry point supplies declared pregame permanents. Every
// seat answer, cost, receipt and continuation uses the normal policy and ports.
internal static partial class AiReleaseGoldens
{
    private sealed record Scenario(string Id, string Commander, string Basic, string[] Extras, string? Partner = null);
    private static readonly Scenario[] Scenarios = [
        new("x-funded", "Omarthis, Ghostfire Initiate", "Wastes", ["Wastes", "Wastes", "Wastes", "Wastes", "Wastes"]),
        new("x-unfunded", "Omarthis, Ghostfire Initiate", "Wastes", []),
        new("consuming-funded", "Traxos, Scourge of Kroog", "Wastes", ["Crystal Vein", "Wastes"]),
        new("consuming-shortfall", "Traxos, Scourge of Kroog", "Wastes", ["Crystal Vein"]),
        new("optional-decline", "Rhys the Redeemed", "Forest", ["Mentor of the Meek"]),
        new("optional-pay", "Rhys the Redeemed", "Forest", ["Mentor of the Meek", "Forest"]),
        new("gitrog-one-land", "Rhys the Redeemed", "Forest", ["The Gitrog Monster", "Forest"]),
        new("gitrog-three-lands", "Rhys the Redeemed", "Forest", ["The Gitrog Monster", "Forest", "Forest", "Forest"]),
        new("gitrog-no-land", "Rhys the Redeemed", "Forest", ["The Gitrog Monster"]),
        new("flexible-output", "Balmor, Battlemage Captain", "Island", ["Temple of Epiphany", "Island", "Island", "Island"]),
        new("mana-reduction", "Kasla, the Broken Halo", "Island",
            [.. Enumerable.Repeat("Mystic Monastery", 6), .. Enumerable.Repeat("Lightning Angel", 7)]),
        new("partner-draw-counters", "Toothy, Imaginary Friend", "Island",
            [.. Enumerable.Repeat("Island", 5), .. Enumerable.Repeat("Forest", 3)], "Pir, Imaginative Rascal"),
        new("tap-cost-funding", "Rhys the Redeemed", "Forest",
            ["Selesnya Evangel", "Birds of Paradise", "Grizzly Bears", "Concordant Crossroads"])
    ];
    internal static int ExpectedCount => Scenarios.Length + 4;

    internal static async Task<ImmutableArray<AiGoldenResult>> RunAsync(ForgeEngine engine, string profile, Action<bool, string> check)
    {
        string directory = Path.Combine(profile, "ai-goldens"); Directory.CreateDirectory(directory);
        await engine.EnableAutomatedSeatsAsync();
        string opponent = await Save("AI golden opponents", "Rhys the Redeemed", "Forest");
        // No opposing attack can remove an unmodified partner between the
        // controlled zero-counter baseline and the actor's next natural draw.
        string counterOpponent = await Save("AI counter golden opponents", "The Reality Chip", "Island");
        var results = ImmutableArray.CreateBuilder<AiGoldenResult>();
        foreach (var scenario in Scenarios) {
            string deck = await Save("AI gate " + scenario.Id, scenario.Commander, scenario.Basic, scenario.Partner);
            string opposingDeck = scenario.Partner == null ? opponent : counterOpponent;
            var result = await Run(engine, Path.Combine(directory, scenario.Id), scenario, [deck, opposingDeck, opposingDeck, opposingDeck]);
            results.Add(result);
            File.WriteAllText(Path.Combine(directory, "summary.json"), JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
            if (!result.Passed) break; // Do not reuse a potentially faulted JVM.
        }
        if (results.Count == Scenarios.Length && results.All(result => result.Passed))
            results.AddRange(await RunCooperativeGoldensAsync(engine, directory, check));
        if (results.Count == Scenarios.Length + 2 && results.All(result => result.Passed)) {
            string terminalDeck = await Save("AI terminal-risk current routes", "Niv-Mizzet, Parun", "Mountain");
            results.Add(await RunTerminalRiskGoldenAsync(engine, Path.Combine(directory, "terminal-risk-current-routes"),
                [terminalDeck, opponent, opponent, opponent]));
            File.WriteAllText(Path.Combine(directory, "summary.json"), JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
        }
        if (results.Count == Scenarios.Length + 3 && results.All(result => result.Passed)) {
            results.Add(await RunTypedReturnGoldenAsync(engine, directory));
            File.WriteAllText(Path.Combine(directory, "summary.json"), JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
        }
        var completed = results.ToImmutable();
        check(completed.Length == ExpectedCount && completed.All(result => result.Passed),
            "Real policy goldens: " + string.Join("; ", completed.Select(result => result.Id + ": " + result.Detail)));
        return completed;

        async Task<string> Save(string name, string commander, string basic, string? partner = null)
        {
            var imported = await engine.ImportAsync(name, "Deck\n" + (partner == null ? 99 : 98) + " " + basic
                + "\nCommander\n1 " + commander + (partner == null ? "" : "\n1 " + partner));
            var details = await engine.OpenDeckAsync(imported.Id);
            if (details.StructureValid == false || details.Problem.Length > 0 || !details.Issues.IsEmpty)
                throw new InvalidDataException("The golden Commander deck is invalid: " + name);
            var saved = await engine.SaveDeckAsync(details.Id, details.Revision);
            if (saved.SaveError.Length > 0) throw new InvalidDataException(saved.SaveError);
            return "deck:" + details.Id;
        }
    }

    private static async Task<AiGoldenResult> Run(ForgeEngine engine, string directory, Scenario scenario, ImmutableArray<string> decks)
    {
        Directory.CreateDirectory(directory);
        using var diagnostics = new AiCampaignDiagnostics(directory);
        var observed = new AiCampaignProvider(engine, diagnostics);
        var provider = new ReceiptProbe(observed);
        await using var host = new AiTableHost(provider, _ => diagnostics.Record(new CasualCommanderPolicy()), 261026,
            new(TimeSpan.FromSeconds(10), 4096));
        await using var trace = new StreamWriter(Path.Combine(directory, "public.jsonl"));
        var timer = Stopwatch.StartNew();
        GameSnapshot? state = null;
        string target = "", partnerTarget = "", vein = "", mentor = "", flexible = "", lastFacts = "", stop = "not-started", detail = "";
        string evangel = "", bird = "", tapCreature = "", gitrog = "";
        ImmutableArray<string> upkeepLands = [];
        ImmutableArray<string> blueSources = [];
        int comparisons = 0, steps = 0, firstTurn = 0;
        bool setup = false, offered = false, stack = false, resolved = false, landPlayed = false, passedOffer = false, passed = false;
        bool publicCaptured = false, actualRedPool = false, actualRedBillPaid = false;
        bool positiveReduction = false, zeroReductionWithUnusedCreature = false;
        bool partnerStack = false, zeroCountersBeforeDraw = false, partnerDrawTrigger = false, partnerCardDrawn = false;
        bool tapCostStack = false, tapCostHasteReady = false;
        JsonElement? tapCostHasteSetup = null;
        int? beforeDrawHandCount = null, beforeDrawCounters = null, afterDrawCounters = null;
        int maximumReductionContributors = 0;
        Exception? primaryFailure = null;
        var captureErrors = new List<string>();
        try {
            state = await engine.StartSimulationAsync(decks);
            // Fail before submitting any policy answer if this is the ordinary
            // JVM or the requested fixture did not load.
            while (!state.Players.Any(player => player.Id == 0
                && player.Zone("Command").Cards.Any(card => card.Name == scenario.Commander))) {
                if (timer.Elapsed >= TimeSpan.FromSeconds(10) || state.Status is "error" or "finished")
                    throw new InvalidDataException("Golden setup never published the declared commander before policy execution.");
                await Task.Delay(2);
                state = await engine.ObserveSimulationAsync() ?? throw new InvalidDataException("Golden setup state disappeared.");
            }
            var actor = state.Players.Single(player => player.Id == 0);
            var commander = actor.Zone("Command").Cards.SingleOrDefault(card => card.Name == scenario.Commander)
                ?? throw new InvalidDataException("Golden setup did not contain the declared commander.");
            target = CardViews.Identity(commander);
            if (scenario.Partner != null) {
                if (actor.Zone("Command").Cards.Length != 2) throw new InvalidDataException("The counter golden requires both legal partner commanders.");
                partnerTarget = CardViews.Identity(actor.Zone("Command").Cards.Single(card => card.Name == scenario.Partner));
            }
            var extras = actor.Zone("Battlefield").Cards;
            gitrog = extras.Where(card => card.Name == "The Gitrog Monster").Select(CardViews.Identity).SingleOrDefault() ?? "";
            upkeepLands = extras.Where(card => card.Type.Contains("Land", StringComparison.Ordinal)).Select(CardViews.Identity).ToImmutableArray();
            if (state.Players.Length != 4 || target.Length == 0 || scenario.Partner != null && partnerTarget.Length == 0
                || extras.Length != scenario.Extras.Length
                || !extras.Select(card => card.Name).Order(StringComparer.Ordinal).SequenceEqual(scenario.Extras.Order(StringComparer.Ordinal)))
                throw new InvalidDataException("Golden pregame battlefield does not match the declared test-only setup.");
            vein = extras.Where(card => card.Name == "Crystal Vein").Select(CardViews.Identity).SingleOrDefault() ?? "";
            mentor = extras.Where(card => card.Name == "Mentor of the Meek").Select(CardViews.Identity).SingleOrDefault() ?? "";
            flexible = extras.Where(card => card.Name == "Temple of Epiphany").Select(CardViews.Identity).SingleOrDefault() ?? "";
            evangel = extras.Where(card => card.Name == "Selesnya Evangel").Select(CardViews.Identity).SingleOrDefault() ?? "";
            bird = extras.Where(card => card.Name == "Birds of Paradise").Select(CardViews.Identity).SingleOrDefault() ?? "";
            tapCreature = extras.Where(card => card.Name == "Grizzly Bears").Select(CardViews.Identity).SingleOrDefault() ?? "";
            blueSources = extras.Where(card => card.Name == "Island").Select(CardViews.Identity).ToImmutableArray();
            provider.ReductionCreatures = extras.Where(card => card.Name == "Lightning Angel")
                .Select(CardViews.Identity).ToImmutableHashSet(StringComparer.Ordinal);
            setup = true;
            while (true) {
                state = await engine.ObserveSimulationAsync() ?? throw new InvalidDataException("Golden public state disappeared.");
                var bots = await provider.ObserveAutomatedSeatsAsync();
                if (host.LastFault != null || state.Status is "error" or "finished")
                    throw new InvalidDataException("Golden stopped before proof: " + JsonSerializer.Serialize(new { host.LastFault, state.Status, state.Error, state.Result }));
                if (state.ViewerId != -1 || state.Decision != null || state.Players.Any(player => !player.Zone("Hand").Cards.IsEmpty || !player.Zone("Library").Cards.IsEmpty)
                    || CardViews.InZones(state).Any(item => !string.IsNullOrEmpty(item.Card.Key)))
                    throw new InvalidDataException("Golden public spectator exposed private faces or action authority.");
                if (scenario.Id == "tap-cost-funding" && !tapCostHasteReady && state.PhaseKey == "UPKEEP") {
                    // Initial variant permanents retain sickness through the
                    // first turn. Observe the real passive haste layer after
                    // normal game setup, before interpreting policy behavior.
                    var battlefield = state.Players.Single(player => player.Id == 0).Zone("Battlefield").Cards;
                    var sources = battlefield.Where(card => CardViews.Identity(card) == evangel || CardViews.Identity(card) == bird).ToArray();
                    bool grantPresent = battlefield.Any(card => card.Name == "Concordant Crossroads");
                    tapCostHasteReady = grantPresent && sources.Length == 2 && sources.All(card => !card.Sick && !card.FaceDown
                        && card.States is { } abilities && abilities.Any(ability => ability.Kind == "ability" && ability.Key == "haste"));
                    tapCostHasteSetup = JsonSerializer.SerializeToElement(new { state.Turn, state.ActivePlayerId, state.BoardRevision, grantPresent,
                        ready = tapCostHasteReady, sources = sources.Select(card => new { id = CardViews.Identity(card), card.Name, card.Sick,
                            card.States, card.CombatKeywords }) });
                    if (!tapCostHasteReady) throw new InvalidDataException("The tap-cost fixture did not publish effective haste for Evangel and Birds in its first upkeep.");
                }
                foreach (var bot in bots) {
                    if (bot.State.ViewerId != bot.SeatId || !AiCampaignVisibility.PrivateWindowsAreDisclosed(bot.State, bot.Semantics, bot.Domain))
                        throw new InvalidDataException("Golden private observation exceeded the current seat's disclosure.");
                    if (bot.State.Id == state.Id && bot.State.BoardRevision == state.BoardRevision) {
                        if (!AiWholeSeatEngineCheck.ComparePublicProjection(state, bot.State, directory))
                            throw new InvalidDataException("Golden same-revision public state diverged.");
                        comparisons++;
                    }
                    if (bot.SeatId == 0 && bot.State.ActivePlayerId == 0 && bot.State.PhaseKey is "MAIN1" or "MAIN2") {
                        firstTurn = firstTurn == 0 ? bot.State.Turn : firstTurn;
                        offered |= bot.Domain.Sources.Any(set => set.SourceCardId == target && set.Actions.Any(action => action.Kind == "cast"));
                    }
                    actualRedPool |= bot.SeatId == 0 && bot.Semantics.Payment is { PayerId: 0, Purpose: PaymentPurpose.SpellCost } cost
                        && cost.SourceCardId == target && bot.State.Viewer!.Mana.GetValueOrDefault("R") > 0;
                }
                diagnostics.ObservePublic(state);
                string facts = AiWholeSeatEngineCheck.ReplayFacts(state);
                if (facts != lastFacts) {
                    lastFacts = facts;
                    await trace.WriteLineAsync(JsonSerializer.Serialize(new { formatVersion = 1, elapsedMilliseconds = timer.Elapsed.TotalMilliseconds, steps, state }));
                }
                actor = state.Players.Single(player => player.Id == 0);
                blueSources = blueSources.Union(actor.Zone("Battlefield").Cards.Where(card => card.Name == "Island")
                    .Select(CardViews.Identity), StringComparer.Ordinal).ToImmutableArray();
                var receipts = provider.Accepted.Where(item => item.Seat == 0).ToArray();
                // StepAsync observes again before committing. Intermediate cost
                // states can therefore exist only in the policy's own frame.
                actualRedBillPaid |= HasOrderedFlexiblePayment(receipts, target, flexible, blueSources);
                foreach (var receipt in receipts.Where(item => item.CostOwner == target && item.ManaReduction != null)) {
                    var reduction = receipt.ManaReduction!;
                    positiveReduction |= !reduction.RemainingManaParts.IsEmpty;
                    maximumReductionContributors = Math.Max(maximumReductionContributors, reduction.SelectedContributors);
                    zeroReductionWithUnusedCreature |= receipt.CompletedManaReduction && reduction.CompleteEnabled
                        && reduction.RemainingManaParts.IsEmpty && reduction.UnusedFixtureCreature;
                }
                landPlayed |= receipts.Any(item => item.Land);
                offered |= HasFirstOwnMainOffer(receipts, target, firstTurn);
                passedOffer |= receipts.Any(item => item.Kind == nameof(PassPriority) && item.TargetOffered);
                stack |= state.Stack.Any(item => item.Kind == StackActionKind.Spell && item.Card is { } card && CardViews.Identity(card) == target);
                partnerStack |= partnerTarget.Length > 0 && state.Stack.Any(item => item.Kind == StackActionKind.Spell
                    && item.Card is { } card && CardViews.Identity(card) == partnerTarget);
                tapCostStack |= evangel.Length > 0 && state.Stack.Any(item => item.Kind == StackActionKind.ActivatedAbility
                    && item.Card is { } card && CardViews.Identity(card) == evangel);
                var permanent = actor.Zone("Battlefield").Cards.FirstOrDefault(card => CardViews.Identity(card) == target);
                resolved |= permanent != null;
                bool cast = receipts.Any(item => item.Kind == nameof(UseOfferedAction) && item.SourceId == target && item.Cast);
                var numeric = receipts.LastOrDefault(item => item.Kind == nameof(ChooseNumber) && item.CostOwner == target
                    && item.NumericPurpose == NumericDecisionPurpose.AnnounceX && item.Number > 0);
                bool spellPayment = receipts.Any(item => item.CostOwner == target && item.Payer == 0 && item.PaymentPurpose == PaymentPurpose.SpellCost
                    && item.Kind is nameof(UseOfferedAction) or nameof(PayMana) or nameof(SpendPoolMana));
                var optional = receipts.LastOrDefault(item => item.CostOwner == mentor && item.PaymentPurpose == PaymentPurpose.TriggeredAbilityCost
                    && item.Payer == 0 && item.Kind == (scenario.Id == "optional-decline" ? nameof(CancelPayment) : nameof(UseOfferedAction)));
                bool nextOwnTurn = scenario.Partner != null && firstTurn != 0 && state.ActivePlayerId == 0 && state.Turn > firstTurn;
                bool ended = firstTurn != 0 && (scenario.Partner == null && state.ActivePlayerId != 0 && state.Turn > firstTurn
                    || state.ActivePlayerId == 0 && state.Turn == firstTurn && state.PhaseKey is "END_OF_TURN" or "CLEANUP");
                if (scenario.Partner != null) ended = nextOwnTurn && state.PhaseKey is "END_OF_TURN" or "CLEANUP";
                bool positive;
                switch (scenario.Id) {
                    case "gitrog-one-land":
                    case "gitrog-three-lands":
                        var upkeepPayment = receipts.FirstOrDefault(item => item.Kind == nameof(SelectCard) && item.Phase == "UPKEEP"
                            && item.CostOwner == gitrog && item.SelectionIsCost
                            && item.CostSelection is { Payer: 0 } selection && upkeepLands.Contains(selection.SelectedId));
                        positive = state.ActivePlayerId == 0 && state.PhaseKey == "MAIN1" && upkeepPayment != null
                            && actor.Zone("Battlefield").Cards.Any(card => CardViews.Identity(card) == gitrog)
                            && actor.Zone("Graveyard").Cards.Any(card => CardViews.Identity(card) == upkeepPayment.SelectedCardId)
                            // The host can perform a land play before the outer
                            // spectator poll. Its first owned main-phase answer
                            // retains the pre-command hand, including both draws.
                            && receipts.Any(item => item.ActivePlayerId == 0 && item.Phase == "MAIN1"
                                && item.Turn == upkeepPayment.Turn && item.HandCount == upkeepPayment.HandCount + 2);
                        detail = "The ordinary policy paid the real upkeep with a legal land, retained Gitrog, and resolved its draw plus the normal draw step before its first main-phase action.";
                        break;
                    case "gitrog-no-land":
                        positive = state.ActivePlayerId == 0 && state.PhaseKey == "MAIN1"
                            && actor.Zone("Graveyard").Cards.Any(card => CardViews.Identity(card) == gitrog)
                            && !actor.Zone("Battlefield").Cards.Any(card => CardViews.Identity(card) == gitrog)
                            && !receipts.Any(item => item.Phase == "UPKEEP" && item.Kind == nameof(SelectCard));
                        detail = "With no legal land, Forge sacrificed Gitrog and the ordinary policy continued into the first main phase without inventing a payment.";
                        break;
                    case "x-funded":
                        int counters = permanent?.Counters.Where(pair => pair.Key is "P1P1" or "+1/+1").Sum(pair => pair.Value) ?? 0;
                        positive = cast && stack && spellPayment && numeric?.Number is > 0 && permanent?.Power == numeric.Number
                            && permanent.Toughness == numeric.Number && counters == numeric.Number;
                        detail = "Accepted positive X and exact-source public stack, battlefield statistics and counters agree.";
                        break;
                    case "x-unfunded":
                        if (cast || receipts.Any(item => item.Kind == nameof(ChooseNumber) && item.CostOwner == target))
                            throw new InvalidDataException("The unfunded X source entered casting during its first opportunity.");
                        positive = ended && offered && passedOffer && landPlayed && !resolved;
                        detail = "The first own turn completed after a real cast offer and land play, without starting an unfunded X cast.";
                        break;
                    case "consuming-funded":
                        if (receipts.Any(item => item.Kind == nameof(CancelPayment) && item.CostOwner == target))
                            throw new InvalidDataException("The funded consuming-source commander payment was cancelled after initiating its cast.");
                        positive = cast && stack && spellPayment && permanent is { Power: 7, Toughness: 7 }
                            && receipts.Count(item => item.SourceId == vein && item.Consumed) == 1
                            && !actor.Zone("Battlefield").Cards.Any(card => CardViews.Identity(card) == vein)
                            && actor.Zone("Graveyard").Cards.Any(card => card.Name == "Crystal Vein");
                        detail = "A four-mana commander resolved after exactly one accepted consuming-source activation and its public graveyard move.";
                        break;
                    case "consuming-shortfall":
                        if (cast) throw new InvalidDataException("A three-unit first-turn resource set started a four-mana commander cast.");
                        positive = ended && offered && passedOffer && landPlayed && !resolved;
                        detail = "The first own turn completed with a real commander offer while preserving insufficient consuming resources.";
                        break;
                    case "optional-decline":
                        positive = ended && resolved && optional != null && actor.Zone("Hand").Count == optional.HandCount;
                        detail = "A real optional trigger payment was declined through its current cancel control and no card was drawn.";
                        break;
                    case "optional-pay":
                        positive = resolved && optional != null && actor.Zone("Hand").Count == optional.HandCount + 1
                            && state.ActivePlayerId == 0 && state.Turn == firstTurn;
                        detail = "A real optional trigger cost consumed offered mana and the public hand count increased by exactly one.";
                        break;
                    case "flexible-output":
                        if (receipts.Any(item => item.Kind == nameof(CancelPayment) && item.CostOwner == target))
                            throw new InvalidDataException("The flexible-output commander payment was cancelled after initiating its funded cast.");
                        bool requestedRed = receipts.Any(item => item.SourceId == flexible && item.CostOwner == target && item.Payer == 0
                            && item.PaymentPurpose == PaymentPurpose.SpellCost && item.ManaOutput?.Colors is { Count: 1 } colors
                            && colors.GetValueOrDefault("R") == 1);
                        bool requestedBlue = receipts.Any(item => blueSources.Contains(item.SourceId) && item.CostOwner == target && item.Payer == 0
                            && item.PaymentPurpose == PaymentPurpose.SpellCost && item.ManaOutput?.Colors is { Count: 1 } colors
                            && colors.GetValueOrDefault("U") == 1);
                        positive = cast && stack && spellPayment && requestedRed && requestedBlue && actualRedBillPaid
                            && permanent is { Power: 1, Toughness: 3 };
                        detail = "The normal policy's exact red flexible-source intent reduced the UR bill to U, an Island supplied blue, and the commander resolved without cancelling payment.";
                        break;
                    case "mana-reduction":
                        if (receipts.Any(item => item.Kind == nameof(CancelPayment) && item.CostOwner == target))
                            throw new InvalidDataException("The funded mana-reduction commander payment was cancelled.");
                        positive = cast && stack && positiveReduction && zeroReductionWithUnusedCreature && maximumReductionContributors == 6
                            && receipts.Any(item => item.CompletedManaReduction && item.CostOwner == target)
                            && permanent is { Power: 5, Toughness: 4 };
                        detail = "The normal policy reduced the exact six-mana cost with creatures, completed at zero while an unused creature correctly lost contribution eligibility, and the commander resolved as a public 5/4.";
                        break;
                    case "partner-draw-counters":
                        bool pirPresent = actor.Zone("Battlefield").Cards.Any(card => CardViews.Identity(card) == partnerTarget);
                        int currentCounters = PlusOneCounters(permanent);
                        if (pirPresent && permanent != null && state.ActivePlayerId == 0 && state.Turn == firstTurn
                            && currentCounters == 0 && permanent is { Power: 1, Toughness: 1 }) {
                            zeroCountersBeforeDraw = true;
                            beforeDrawHandCount = actor.Zone("Hand").Count;
                            beforeDrawCounters = currentCounters;
                        }
                        bool drawTrigger = nextOwnTurn && state.PhaseKey == "DRAW" && state.Stack.Any(item => item.Kind == StackActionKind.TriggeredAbility
                            && item.Card is { } card && CardViews.Identity(card) == target);
                        partnerDrawTrigger |= zeroCountersBeforeDraw && drawTrigger;
                        partnerCardDrawn |= zeroCountersBeforeDraw && drawTrigger && actor.Zone("Hand").Count == beforeDrawHandCount + 1;
                        if (nextOwnTurn && permanent != null) afterDrawCounters = currentCounters;
                        bool partnerCast = receipts.Any(item => item.Kind == nameof(UseOfferedAction) && item.SourceId == partnerTarget && item.Cast);
                        bool partnerPayment = receipts.Any(item => item.CostOwner == partnerTarget && item.Payer == 0
                            && item.PaymentPurpose == PaymentPurpose.SpellCost
                            && item.Kind is nameof(UseOfferedAction) or nameof(PayMana) or nameof(SpendPoolMana));
                        positive = cast && stack && spellPayment && partnerCast && partnerStack && partnerPayment && pirPresent
                            && zeroCountersBeforeDraw && partnerDrawTrigger && partnerCardDrawn
                            && afterDrawCounters == 2 && permanent is { Power: 3, Toughness: 3 };
                        detail = "Both partner commanders were cast and funded through the normal policy; the same zero-counter Toothy's next natural draw put its trigger on the stack and resolved to exactly two +1/+1 counters and 3/3 while Pir remained present.";
                        break;
                    case "tap-cost-funding":
                        if (receipts.Any(item => item.Kind == nameof(CancelPayment) && item.CostOwner == evangel))
                            throw new InvalidDataException("The activation consumed its mana funding creature as a separate tap cost and cancelled payment.");
                        bool selectedOtherCreature = receipts.Any(item => item.Kind == nameof(SelectCard) && item.CostOwner == evangel
                            && item.Phase == "UPKEEP" && item.CostSelection is { Payer: 0 } selection && selection.SelectedId == tapCreature);
                        bool paidWithBird = receipts.Any(item => item.Kind == nameof(UseOfferedAction) && item.CostOwner == evangel
                            && item.SourceId == bird && item.Payer == 0 && item.PaymentPurpose == PaymentPurpose.ActivatedAbilityCost);
                        positive = tapCostHasteReady && selectedOtherCreature && paidWithBird && tapCostStack && !landPlayed
                            && actor.Zone("Battlefield").Cards.Any(card => card.GamePieceType == "token"
                                && card.Type.Contains("Saproling", StringComparison.Ordinal) && card is { Power: 1, Toughness: 1 })
                            && new[] { evangel, bird, tapCreature }.All(id => actor.Zone("Battlefield").Cards
                                .Any(card => CardViews.Identity(card) == id && card.Tapped));
                        detail = "Before any land play, a real Evangel activation tapped another creature, retained Birds for its one-mana payment, reached the public stack and resolved a 1/1 Saproling without cancelling.";
                        break;
                    default: throw new InvalidDataException("Unknown golden scenario.");
                }
                if (positive && setup && comparisons > 0) { passed = true; stop = "proved-before-cleanup"; break; }
                if (ended) { stop = "required-own-turn-ended-without-proof"; detail = "Required exact continuation was not established before its declared own turn ended."; break; }
                if (timer.Elapsed >= TimeSpan.FromSeconds(30)) { stop = "inconclusive-time-cutoff"; detail = "The declared continuation did not complete within the observation budget."; break; }
                provider.Target = target;
                await host.StepAsync();
                steps++;
                await Task.Delay(1);
            }
        } catch (Exception error) {
            primaryFailure = error;
            stop = "mechanical-or-continuation-failure"; detail = error.ToString();
            diagnostics.PreserveFailure(error, "golden", steps, provider.Last);
        } finally {
            try {
                var observationError = diagnostics.PreserveObservations(provider.Last);
                if (observationError != null) CaptureFailure(observationError, "private-observation-capture-failure");
                if (state != null) {
                    try {
                        File.WriteAllText(Path.Combine(directory, "pre-cleanup-public.json"), JsonSerializer.Serialize(state));
                        publicCaptured = true;
                    } catch (Exception error) { CaptureFailure(error, "public-observation-capture-failure"); }
                }
            } finally {
                if (state != null) {
                    try { await engine.StopSimulationAsync(state.Id); }
                    catch (Exception error) { CaptureFailure(error, "teardown-failure"); }
                }
            }
        }
        var summary = diagnostics.Summary();
        if (!summary.DiagnosticErrors.IsEmpty) CaptureFailure(new IOException(string.Join("\n", summary.DiagnosticErrors)), "diagnostic-evidence-failure");
        var evidence = JsonSerializer.SerializeToElement(new { setup, target, vein, mentor, flexible, blueSources, actualRedPool, actualRedBillPaid,
            positiveReduction, zeroReductionWithUnusedCreature, maximumReductionContributors, offered, passedOffer, landPlayed,
            partnerTarget, partnerStack, zeroCountersBeforeDraw, beforeDrawHandCount, beforeDrawCounters, partnerDrawTrigger, partnerCardDrawn, afterDrawCounters,
            evangel, bird, tapCreature, tapCostStack, tapCostHasteReady, tapCostHasteSetup, gitrog, upkeepLands,
            stack, resolved, firstTurn, capturedBeforeCleanup = publicCaptured, finalTurn = state?.Turn, finalPhase = state?.PhaseKey,
            commands = provider.Accepted, diagnostics = summary, captureErrors, primaryFailure = primaryFailure?.ToString(), engineRandomnessControlled = false });
        var result = new AiGoldenResult(scenario.Id, passed, detail, comparisons, provider.Accepted.Count, steps,
            timer.Elapsed.TotalMilliseconds, stop, evidence);
        File.WriteAllText(Path.Combine(directory, "result.json"), JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
        return result;

        void CaptureFailure(Exception error, string classification)
        {
            if (passed) stop = classification;
            passed = false;
            captureErrors.Add(classification + ": " + error);
            detail += "\n" + classification + ": " + error;
            primaryFailure ??= error;
            diagnostics.PreserveFailure(primaryFailure, classification, steps, provider.Last);
        }
    }

    private static int PlusOneCounters(Card? card) => card?.Counters
        .Where(pair => pair.Key is "P1P1" or "+1/+1").Sum(pair => pair.Value) ?? 0;

    private sealed record AcceptedCommand(int Seat, string Kind, int Turn, string Phase, string SourceId, string CostOwner,
        int? Number, NumericDecisionPurpose? NumericPurpose, PaymentPurpose? PaymentPurpose, int? Payer, int HandCount,
        bool Consumed, bool Land, bool Cast, bool TargetOffered, ManaOutputChoice? ManaOutput, bool CompletedManaReduction)
    {
        public int? ActivePlayerId { get; init; }
        public string OfferedTargetId { get; init; } = "";
        public ImmutableArray<ManaBillPart>? PaymentBill { get; init; }
        public ReductionEvidence? ManaReduction { get; init; }
        public CostSelectionEvidence? CostSelection { get; init; }
        public string DecisionId { get; init; } = "";
        public string ExecutionId { get; init; } = "";
        public long BoardRevision { get; init; }
        public string SelectedCardId { get; init; } = "";
        public int? SelectedControllerId { get; init; }
        public int? SelectedPlusOneCounters { get; init; }
        public bool SelectionIsCost { get; init; }
        public bool ManaAbility { get; init; }
    }

    private sealed record CostSelectionEvidence(string SelectedId, int Payer, bool RemainingNominalMana)
    {
        public ImmutableArray<ActionCost> RemainingCosts { get; init; } = [];
        public int? CurrentCostIndex { get; init; }
    }

    private sealed record ReductionEvidence(ImmutableArray<ManaBillPart> RemainingManaParts, bool CompleteEnabled,
        int SelectedContributors, bool UnusedFixtureCreature);

    private static ImmutableArray<ManaBillPart>? CapturePaymentBill(GameSnapshot state) =>
        (state.Decision?.Payload as PaymentPayload)?.UnpaidManaParts;

    private static ReductionEvidence? CaptureReduction(GameSnapshot state, ImmutableHashSet<string> creatures)
    {
        if (state.Decision?.Payload is not EntitySelectionPayload { ManaReduction: { } reduction } selection) return null;
        var current = state.Viewer!.Zone("Battlefield").Cards.Where(card => creatures.Contains(CardViews.Identity(card))).ToArray();
        return new(reduction.RemainingManaParts, selection.Complete.Enabled,
            current.Count(card => card.Selectable && card.Highlighted),
            current.Any(card => !card.Highlighted && !card.Tapped && !card.Selectable));
    }

    private static bool HasFirstOwnMainOffer(IReadOnlyList<AcceptedCommand> receipts, string target, int firstTurn) =>
        firstTurn > 0 && target.Length > 0 && receipts.Any(receipt => receipt.Seat == 0
            && receipt.ActivePlayerId == receipt.Seat && receipt.Turn == firstTurn && receipt.Phase is "MAIN1" or "MAIN2"
            && receipt.TargetOffered && receipt.OfferedTargetId == target);

    private static bool HasOrderedFlexiblePayment(IReadOnlyList<AcceptedCommand> receipts, string target, string flexible,
        ImmutableArray<string> blueSources)
    {
        int? redTurn = null;
        foreach (var receipt in receipts) {
            if (receipt.Seat != 0 || receipt.Kind != nameof(UseOfferedAction) || receipt.CostOwner != target
                || receipt.Payer != 0 || receipt.PaymentPurpose != PaymentPurpose.SpellCost) continue;
            if (redTurn == receipt.Turn && blueSources.Contains(receipt.SourceId) && OutputIs(receipt, "U")
                && BillIs(receipt.PaymentBill, new ManaBillPart("{U}", 1))) return true;
            if (receipt.SourceId == flexible && OutputIs(receipt, "R")
                && BillIs(receipt.PaymentBill, new ManaBillPart("{U}", 1), new ManaBillPart("{R}", 1))) redTurn = receipt.Turn;
        }
        return false;

        static bool OutputIs(AcceptedCommand receipt, string color) => receipt.ManaOutput?.Colors is { Count: 1 } colors
            && colors.GetValueOrDefault(color) == 1;
        static bool BillIs(ImmutableArray<ManaBillPart>? actual, params ManaBillPart[] expected) => actual is { } parts
            && !parts.IsDefault && parts.OrderBy(part => part.Symbol, StringComparer.Ordinal)
                .SequenceEqual(expected.OrderBy(part => part.Symbol, StringComparer.Ordinal));
    }

    internal static void CheckReceiptEvidence(Action<bool, string> check)
    {
        var alliedTarget = new AcceptedCommand(0, nameof(SelectCard), 4, "MAIN1", "", "dragon-blood",
            null, null, null, null, 5, false, false, false, false, null, false) {
                ExecutionId = "actual-activation", SelectedCardId = "newly-cast-allied-commander",
                SelectedControllerId = 1, SelectedPlusOneCounters = 0
            };
        check(AlliedCounterTarget([alliedTarget], 0, 1, "dragon-blood") is {
                SelectedCardId: "newly-cast-allied-commander", SelectedPlusOneCounters: 0 },
            "Cooperative counter proof follows the accepted allied recipient, including a creature cast after initial fixture setup");
        foreach (var unrelated in new[] { alliedTarget with { Seat = 2 }, alliedTarget with { SelectedControllerId = 2 },
            alliedTarget with { SelectedControllerId = 0 }, alliedTarget with { SelectionIsCost = true },
            alliedTarget with { CostOwner = "other-source" }, alliedTarget with { ExecutionId = "" },
            alliedTarget with { SelectedCardId = "" }, alliedTarget with { SelectedPlusOneCounters = null },
            alliedTarget with { Kind = nameof(PassPriority) } })
            check(AlliedCounterTarget([unrelated], 0, 1, "dragon-blood") == null,
                "Cooperative target evidence rejects foreign seats, non-allies, costs, wrong owners and missing target/execution/baseline facts");
        var passedTargetOffer = new AcceptedCommand(0, nameof(PassPriority), 4, "MAIN1", "", "",
            null, null, null, null, 7, false, false, false, true, null, false) {
                ActivePlayerId = 0, OfferedTargetId = "commander"
            };
        check(HasFirstOwnMainOffer([passedTargetOffer], "commander", 4),
            "An accepted first-own-main pass retains its exact commander cast offer even when outer polling observes no offer");
        foreach (var unrelated in new[] { passedTargetOffer with { Seat = 1 }, passedTargetOffer with { ActivePlayerId = 1 },
            passedTargetOffer with { ActivePlayerId = null }, passedTargetOffer with { Turn = 8 },
            passedTargetOffer with { Phase = "UPKEEP" }, passedTargetOffer with { OfferedTargetId = "other-commander" },
            passedTargetOffer with { OfferedTargetId = "" }, passedTargetOffer with { TargetOffered = false } })
            check(!HasFirstOwnMainOffer([unrelated], "commander", 4),
                "A cast-offer receipt cannot substitute another seat, active player, turn, phase or source, or a missing offer");
        check(!HasFirstOwnMainOffer([passedTargetOffer], "commander", 0)
            && !HasFirstOwnMainOffer([passedTargetOffer], "", 4),
            "Receipt evidence cannot invent an unestablished first own turn or target identity");

        AcceptedCommand Receipt(string source, string color, ImmutableArray<ManaBillPart> bill) =>
            new(0, nameof(UseOfferedAction), 4, "MAIN1", source, "commander", null, null, PaymentPurpose.SpellCost,
                0, 7, false, false, false, false, new(ImmutableDictionary<string, int>.Empty.Add(color, 1)), false) {
                PaymentBill = bill
            };
        var red = Receipt("temple", "R", [new("{R}", 1), new("{U}", 1)]);
        var blue = Receipt("island", "U", [new("{U}", 1)]);
        bool Proves(params AcceptedCommand[] receipts) => HasOrderedFlexiblePayment(receipts, "commander", "temple", ["island"]);
        check(Proves(red, blue), "Flexible-output evidence uses the accepted commands' ordered exact UR then U bills, independent of outer polling");
        check(!Proves(blue, red) && !Proves(red, blue with { Turn = 8 })
            && !Proves(red, blue with { PaymentBill = [new("{R}", 1)] })
            && !Proves(red with { PaymentBill = null }, blue),
            "Output intents alone, reversed or later-turn receipts and missing/wrong bills cannot prove a paid flexible cost");
        foreach (var unrelated in new[] { blue with { Seat = 1 }, blue with { Payer = 1 }, blue with { CostOwner = "other" },
            blue with { PaymentPurpose = PaymentPurpose.ActivatedAbilityCost }, blue with { SourceId = "other-source" },
            blue with { ManaOutput = new(ImmutableDictionary<string, int>.Empty.Add("R", 1)) } })
            check(!Proves(red, unrelated), "Flexible-output proof rejects receipts outside its exact owner, payer, spell cost and source output");

        var player = new Player(0, "Actor", 40, true, false, ImmutableDictionary<string, int>.Empty, []);
        var state = new GameSnapshot("receipt-evidence", "playing", null, null, 0, 4, "Main", "MAIN1", 0, [player], [], null,
            new("payment-before", new(Source: new("commander")), new PaymentPayload(new("Pay", true), new("Cancel", true)) {
                UnpaidManaParts = [new("{129}", 1), new("{U}", 3)]
            }));
        var capturedBill = CapturePaymentBill(state);
        state = state with { Decision = new("payment-after", new(), new PaymentPayload(new("Pay", true), new("Cancel", true))) };
        check(capturedBill is { } bill && bill.SequenceEqual([new("{129}", 1), new("{U}", 3)])
            && CapturePaymentBill(state) is { IsEmpty: true },
            "A captured pre-command payment bill stays counted and unchanged when a later observation has already consumed it");

        var creatures = Enumerable.Range(0, 7).Select(index => new Card { VisualId = "contributor-" + index,
            Selectable = index < 6, Highlighted = index < 6 }).ToImmutableArray();
        var ids = creatures.Select(CardViews.Identity).ToImmutableHashSet(StringComparer.Ordinal);
        state = state with { Players = [player with { Zones = [new("Battlefield", 7, creatures, null)] }],
            Decision = new("covered-before", new(Source: new("commander")),
                new EntitySelectionPayload(new("Done", true), new("Cancel", false), []) { ManaReduction = new([]) }) };
        var capturedReduction = CaptureReduction(state, ids);
        var coveredState = state;
        state = state with { Decision = new("priority-after", new(), new PriorityPayload(new("Pass", true))) };
        check(capturedReduction is { CompleteEnabled: true, RemainingManaParts.IsEmpty: true, SelectedContributors: 6, UnusedFixtureCreature: true }
            && CaptureReduction(state, ids) == null,
            "A zero-cost completion receipt retains six selected contributors and the unused ineligible creature after outer polling advances");
        var selection = (EntitySelectionPayload)coveredState.Decision!.Payload;
        check(CaptureReduction(coveredState with { Decision = coveredState.Decision with {
                Payload = selection with { ManaReduction = new([new("{U}", 1)]) } } }, ids) is { RemainingManaParts.IsEmpty: false }
            && CaptureReduction(coveredState with { Decision = coveredState.Decision with {
                Payload = selection with { Complete = new("Done", false) } } }, ids) is { CompleteEnabled: false }
            && CaptureReduction(coveredState with { Decision = coveredState.Decision with {
                Payload = selection with { ManaReduction = null } } }, ids) == null,
            "Positive, disabled and absent contribution facts remain distinct from an exact enabled zero-cost completion");
    }

    private sealed class ReceiptProbe(AiCampaignProvider inner) : IAutomatedSeatProvider
    {
        internal string Target { get; set; } = "";
        internal ImmutableHashSet<string> ReductionCreatures { get; set; } = ImmutableHashSet<string>.Empty;
        internal List<AcceptedCommand> Accepted { get; } = [];
        internal ImmutableArray<AutomatedSeatObservation> Last => inner.Last;
        public Task EnableAutomatedSeatsAsync(CancellationToken cancellation = default) => inner.EnableAutomatedSeatsAsync(cancellation);
        public Task ReportAutomationFaultAsync(string game, int seat, string reason, CancellationToken cancellation = default) => inner.ReportAutomationFaultAsync(game, seat, reason, cancellation);
        public Task<ImmutableArray<AutomatedSeatObservation>> ObserveAutomatedSeatsAsync(CancellationToken cancellation = default) => inner.ObserveAutomatedSeatsAsync(cancellation);
        public async Task ExecuteAutomatedAsync(int seat, GameCommand command, CancellationToken cancellation = default)
        {
            cancellation.ThrowIfCancellationRequested();
            var observation = inner.Last.Single(item => item.SeatId == seat);
            var source = command is UseOfferedAction offered ? observation.Domain.Sources.Single(set => set.SourceCardKey == offered.Card) : null;
            var action = command is UseOfferedAction use ? observation.Domain.Actions.Single(item => item.ActionId == use.ActionId) : null;
            var route = command is UseOfferedAction chosen ? source!.Actions.Single(item => item.Id == chosen.ActionId) : null;
            string owner = observation.Semantics.Numeric?.SourceCardId ?? observation.Semantics.Payment?.SourceCardId
                ?? observation.Semantics.CostPayment?.SourceCardId
                ?? observation.State.Decision?.Context.Source?.CardId ?? "";
            if (owner.Length == 0 && observation.State.Decision?.Context.Source?.Card is { } portrait) owner = CardViews.Identity(portrait);
            var paymentBill = CapturePaymentBill(observation.State);
            var reduction = CaptureReduction(observation.State, ReductionCreatures);
            // Copy target facts before dispatch revokes the observed card keys.
            var selectedTarget = command is SelectCard selectedCard ? CardViews.InZones(observation.State)
                .Where(item => item.Card.Key == selectedCard.Card)
                .Select(item => new { Id = CardViews.Identity(item.Card), Controller = item.PlayerId,
                    Counters = PlusOneCounters(item.Card) }).SingleOrDefault() : null;
            var targetOffer = observation.Domain.Sources.FirstOrDefault(set => set.SourceCardId == Target
                && set.Actions.Any(item => item.Kind == "cast"));
            var costSelection = command is SelectCard selected && observation.Semantics.CostPayment is { } cost
                ? new CostSelectionEvidence(CardViews.InZones(observation.State).Where(item => item.Card.Key == selected.Card)
                    .Select(item => CardViews.Identity(item.Card)).Single(), cost.PayerId,
                    cost.RemainingCosts.Any(part => part.Kind == ActionCostKind.Mana && (part.Amount > 0 || !part.ManaSymbols.IsEmpty))) {
                    RemainingCosts = cost.RemainingCosts, CurrentCostIndex = cost.CurrentCostIndex
                } : null;
            await inner.ExecuteAutomatedAsync(seat, command, cancellation);
            Accepted.Add(new(seat, command.GetType().Name, observation.State.Turn, observation.State.PhaseKey, source?.SourceCardId ?? "", owner,
                command is ChooseNumber number ? number.Value : null, observation.Semantics.Numeric?.Purpose,
                observation.Semantics.Payment?.Purpose, observation.Semantics.Payment?.PayerId ?? observation.Semantics.CostPayment?.PayerId,
                observation.State.Viewer!.Zone("Hand").Count, action?.Costs.Any(cost => cost.Kind == ActionCostKind.Sacrifice && cost.FromSource && cost.Amount == 1) == true,
                action?.Effect == ActionEffectKind.Land, route?.Kind == "cast",
                targetOffer != null,
                (command as UseOfferedAction)?.ManaOutput,
                command is CompleteSelection && reduction is { CompleteEnabled: true, RemainingManaParts.IsEmpty: true }) {
                ActivePlayerId = observation.State.ActivePlayerId, OfferedTargetId = targetOffer?.SourceCardId ?? "",
                DecisionId = observation.State.Decision?.Id ?? "", ExecutionId = observation.State.Decision?.ExecutionId ?? "",
                BoardRevision = observation.State.BoardRevision, SelectionIsCost = observation.Semantics.SelectionIsCost,
                ManaAbility = action?.ManaAbility == true,
                SelectedCardId = selectedTarget?.Id ?? "",
                SelectedControllerId = selectedTarget?.Controller,
                SelectedPlusOneCounters = selectedTarget?.Counters,
                PaymentBill = paymentBill, ManaReduction = reduction, CostSelection = costSelection
            });
        }
    }
}
