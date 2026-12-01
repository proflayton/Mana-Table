using System.Collections.Immutable;
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Mana.AI;
using Mana.Contracts;
using Mana.Forge;

namespace Mana.Table;

internal sealed record AiCampaignResult(int Match, string StopReason, string? MechanicalFailure, int Turns, int Steps,
    int DevelopedSeats, int Accepted, int OfferedRoutesUsed, int PublicComparisons, double ElapsedMilliseconds, AiCampaignEvidence Evidence,
    AiCampaignContinuation Continuation)
{
    public string Profile { get; init; } = "smoke";
    public AiCampaignGoal Goal { get; init; }
    public AiCampaignOutcomeProof? Outcome { get; init; }
    public string? ConfigurationId { get; init; }
    public string? ConfigurationSha256 { get; init; }
    public ConfiguredSimulationSetup? Setup { get; init; }
    public ImmutableArray<ConfiguredSimulationParticipant> Participants { get; init; } = [];
    public ImmutableArray<AiCampaignDeckQualification> DeckQualification { get; init; } = [];
    public AiCampaignStepWaitEvidence? Scheduling { get; init; }
}

// Sequential games reuse the existing JVM lane. Budgets stop tests explicitly;
// the driver never fabricates a bot response or disguises a test stop as a win.
internal static class AiEngineCampaign
{
    internal static async Task RunStandaloneAsync(ForgePaths paths, AiCampaignLimits? limits = null, string? productionJar = null)
    {
        Directory.CreateDirectory(paths.Profile);
        await using var engine = new ForgeEngine(paths);
        await engine.InitializeAsync();
        File.WriteAllText(Path.Combine(paths.Profile, "campaign-runtime.json"), JsonSerializer.Serialize(new {
            engineJar = paths.Jar, engineJarSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(paths.Jar))),
            paths.Java, paths.Resources
        }, new JsonSerializerOptions { WriteIndented = true }));
        var provenance = productionJar == null ? null : AiReleaseEvaluation.VerifyRuntime(paths, productionJar);
        await RunAsync(engine, paths.Profile, limits ?? AiCampaignLimits.Smoke, (passed, detail) => {
            File.AppendAllText(Path.Combine(paths.Profile, "campaign-progress.log"), detail + "\n");
            if (!passed) throw new InvalidOperationException(detail);
        }, paths, provenance);
    }

    internal static async Task<ImmutableArray<AiCampaignResult>> RunAsync(ForgeEngine engine, string profile, AiCampaignLimits limits, Action<bool, string> check,
        ForgePaths? runtime = null, AiReleaseRuntime? runtimeEvidence = null)
    {
        if (limits.Matches is < 1 or > 16 || limits.Turns is < 8 or > 160 || limits.MatchTime <= TimeSpan.Zero
            || !Enum.IsDefined(limits.Goal) || !Enum.IsDefined(limits.Mode) || string.IsNullOrWhiteSpace(limits.Profile)
            || limits.Mode == AiCampaignMode.Cooperative && limits.Matches > 2)
            throw new ArgumentOutOfRangeException(nameof(limits));
        string directory = Path.Combine(profile, "ai-campaign"); Directory.CreateDirectory(directory);
        AiCampaignContinuation.CheckRegression(check);
        AiCampaignNumericInvestment.CheckRegression(check);
        AiCampaignPaymentCancellation.CheckRegression(check);
        await AiCampaignStaleAuthority.CheckRegressionAsync(check);
        CheckDisclosureBounds(check);
        foreach (var manifest in AiCampaignDecks.All) manifest.Validate();
        await engine.EnableAutomatedSeatsAsync();
        if (limits.Mode == AiCampaignMode.Cooperative && !engine.SupportsConfiguredSimulation)
            throw new NotSupportedException("The cooperative campaign requires explicit simulation team setup.");
        var saved = new List<string>();
        var bindings = ImmutableArray.CreateBuilder<AiCampaignDeckBinding>();
        foreach (var manifest in AiCampaignDecks.All) {
            try {
                var imported = await engine.ImportAsync("AI campaign " + manifest.Id, manifest.List);
                var details = await engine.OpenDeckAsync(imported.Id);
                if (details.StructureValid == false || details.Problem.Length > 0 || !details.Issues.IsEmpty)
                    throw new InvalidDataException("Campaign deck " + manifest.Id + " failed engine validation: " + JsonSerializer.Serialize(details.Issues) + details.Problem);
                var committed = await engine.SaveDeckAsync(details.Id, details.Revision);
                if (committed.SaveError.Length > 0) throw new InvalidDataException(committed.SaveError);
                string handle = "deck:" + committed.Id + ":" + committed.LibraryToken;
                bindings.Add(await AiCampaignQualification.BindDeckAsync(engine, manifest, committed, handle));
                saved.Add(handle);
            } catch (Exception error) {
                File.WriteAllText(Path.Combine(directory, "setup-failure.json"), JsonSerializer.Serialize(new {
                    classification = "mechanical-setup-failure", manifest.Id, manifest.Hash, manifest.List, failure = error.ToString()
                }, new JsonSerializerOptions { WriteIndented = true }));
                throw;
            }
        }
        File.WriteAllText(Path.Combine(directory, "manifest.json"), JsonSerializer.Serialize(new {
            formatVersion = 2, audience = "host-private", deckVersion = AiCampaignDecks.Version, limits,
            timeCutoffScope = "Checked between completed engine steps; engine requests and teardown can extend elapsed wall time.",
            engineRandomnessControlled = false, seedScope = "Policy tie-breaking only. Forge currently uses process-global SecureRandom; these are not seeded engine replays.",
            policy = new CasualCommanderPolicy().Descriptor.Id,
            policyAssemblySha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(CasualCommanderPolicy).Assembly.Location))),
            planningAssemblySha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(Mana.Planning.ManaFundingPlanner).Assembly.Location))),
            harnessAssemblySha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(AiEngineCampaign).Assembly.Location))),
            productionEngineSha256 = runtimeEvidence?.ProductionEngineSha256,
            launchJarSha256 = runtime == null ? null : Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(runtime.Jar))),
            runtimeEvidence,
            runtimeQualification = runtimeEvidence?.ResourceProvenance == "exact-source-release-package-build-metadata"
                ? "source-package-bound" : "unbound-to-release-package",
            qualificationScope = "Defining mechanics are attributed to each exact deck version. A bounded prefix, another deck's witness, or a cutoff never qualifies a deck; human review remains pending.",
            decks = AiCampaignDecks.All.Select((deck, index) => new { deck.Id, deck.Hash, deck.Commanders, deck.LandCount,
                spells = deck.SpellNames.Length, deck.IntendedMechanics, list = deck.List, binding = bindings[index] })
        }, new JsonSerializerOptions { WriteIndented = true }));
        var results = new List<AiCampaignResult>();
        for (int index = 0; index < limits.Matches; index++) {
            var rotation = Enumerable.Range(0, 4).Select(seat => saved[(seat + index) % 4]).ToImmutableArray();
            var orderedBindings = Enumerable.Range(0, 4).Select(seat => bindings[(seat + index) % 4]).ToImmutableArray();
            var specification = limits.Mode == AiCampaignMode.Cooperative ? CooperativeSpecification() : null;
            var result = await Match(engine, Path.Combine(directory, "match-" + index), index, rotation, limits, orderedBindings, specification);
            results.Add(result);
            if (result.MechanicalFailure != null) {
                // The shared JVM may be blocked or compromised. Do not turn
                // its follow-on connection timeouts into independent failures.
                File.WriteAllText(Path.Combine(directory, "unrun-rotations.json"), JsonSerializer.Serialize(new {
                    failedMatch = index, reason = "Earlier mechanical failure; the shared engine was not reused.",
                    unrunMatches = Enumerable.Range(index + 1, limits.Matches - index - 1).ToArray()
                }, new JsonSerializerOptions { WriteIndented = true }));
                break;
            }
        }
        File.WriteAllText(Path.Combine(directory, "summary.json"), JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
        check(results.All(result => result.MechanicalFailure == null), "Diverse AI campaign mechanical results: "
            + string.Join("; ", results.Select(result => $"match {result.Match}: {result.MechanicalFailure ?? result.StopReason}, turn {result.Turns}, {result.Accepted} accepted commands")));
        check(results.All(result => result.DeckQualification.All(deck => deck.MechanicalIntegrity != "failed"
                && deck.RequiredWitnesses.All(witness => witness.Status != "failed"))),
            "Per-deck campaign integrity: an observed wrong consequence fails the run; unobserved or inconclusive required mechanics never become implicit passes.");
        check(results.All(result => result.Continuation.Conclusive), "Diverse AI campaign continuation results: "
            + string.Join("; ", results.Select(result => $"match {result.Match}: {result.Continuation.Classification}, turn {result.Turns}/{limits.Turns}, goal {limits.Goal}"))
            + ". A time cutoff is inconclusive; historical accepted commands do not establish completion or diagnose a policy loop.");
        check(results.All(result => result.DevelopedSeats >= 3 && result.Accepted >= 12 && result.OfferedRoutesUsed >= 8 && result.PublicComparisons > 0),
            "Every bounded diverse match develops multiple real battlefields and compares same-revision public projections; absent rare mechanics remain explicit coverage gaps.");
        return results.ToImmutableArray();
    }

    internal static MatchSetupSpecification CooperativeSpecification() => new(MatchRulesets.CooperativeCommander,
        Enumerable.Range(0, 4).Select(index => new MatchSeatAssignment(index, index < 2 ? 17 : 42,
            index < 2 ? MatchSeatRole.Party : MatchSeatRole.Opposition)).ToImmutableArray());

    internal static void CheckDisclosureBounds(Action<bool, string> check)
    {
        var face = new Card { Name = "Forest", Type = "Basic Land - Forest", ManaCost = "no cost" };
        Player Player(int id, ImmutableArray<Card> hand, ImmutableArray<Card> library, Card? top = null) => new(id,
            "Seat " + id, 40, false, false, ImmutableDictionary<string, int>.Empty,
            [new("Hand", hand.Length, hand, null), new("Library", library.Length, library, top)]);
        var revealed = new GameSnapshot("disclosure-conformance", "playing", null, null, 0, 1, "Main", "MAIN1", 0,
            [Player(0, [], []), Player(1, [face], []), Player(2, [], [])], [], null,
            new("disclosure", new(), new RevealPayload([new(null, face.Name, face)])));
        check(AiCampaignVisibility.PrivateWindowsAreDisclosed(revealed),
            "One current anonymous reveal authorizes its exact read-only face window");
        var keyedReveal = revealed with {
            Players = [revealed.Players[0], Player(1, [face with { Key = "opaque-read-only-key", VisualId = null!, CombatId = null! }], []), revealed.Players[2]] };
        check(AiCampaignVisibility.PrivateWindowsAreDisclosed(keyedReveal),
            "A current reveal's bounded face remains read-only when its projection retains an opaque key without physical identity");
        var otherFace = new CardFace("Undisclosed reverse", "Creature", "{U}", "Undisclosed reverse rules", 1, 1, "reverse", "back");
        bool AcceptsFace(Card candidate) => AiCampaignVisibility.PrivateWindowsAreDisclosed(revealed with {
            Players = [revealed.Players[0], Player(1, [candidate], []), revealed.Players[2]] });
        check(!AcceptsFace(face with { Text = "Undisclosed library card: Hidden Sentinel" })
                && !AcceptsFace(face with { OtherFace = otherFace })
                && !AcceptsFace(face with { Power = 4, Toughness = 4 })
                && !AcceptsFace(face with { CombatKeywords = ["hexproof"] })
                && !AcceptsFace(face with { States = [new("extra", "Undisclosed ability", "ability", 1, null, "Hidden rules text")] }),
            "An anonymous face disclosure cannot authorize additional rules text, another face, statistics or readable abilities");
        check(AcceptsFace(face with { Edition = "a different occurrence printing", CollectorNumber = "42", Tapped = true }),
            "Anonymous face matching permits legitimate printing metadata and occurrence-state differences");
        var duplicate = keyedReveal with { Players = [keyedReveal.Players[0], keyedReveal.Players[1], Player(2, [face], [])] };
        check(!AiCampaignVisibility.PrivateWindowsAreDisclosed(duplicate)
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(keyedReveal with { Decision = null })
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(keyedReveal, domain: DecisionActionDomain.None with { PoolManaColors = ["U"] })
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(revealed with {
                    Players = [revealed.Players[0], Player(1, [face with { Selectable = true }], []), revealed.Players[2]] })
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(revealed with {
                    Players = [revealed.Players[0], Player(1, [face with { CombatId = "undisclosed-physical-identity" }], []), revealed.Players[2]] }),
            "A reveal cannot authorize extra hidden copies, outlive its decision, disclose physical identity or grant action permissions");
        var keyedOptions = keyedReveal with { Decision = new("options", new(),
            new OptionsPayload(new([new(0, face.Name, face)], new(1, 1)))) };
        check(AiCampaignVisibility.PrivateWindowsAreDisclosed(keyedOptions),
            "A current explicit card choice accounts for its exact anonymous read-only opponent-hand face without granting source authority");
        var nonland = face with { Name = "Visible creature", Type = "Creature", ManaCost = "{1}", Power = 1, Toughness = 1 };
        var mixedHand = keyedOptions with { Players = [keyedOptions.Players[0], Player(1, [face, nonland], []), keyedOptions.Players[2]],
            Decision = new("mixed-hand", new(), new OptionsPayload(new([new(0, nonland.Name, nonland)], new(1, 1), [new(null, face.Name, face)]))) };
        check(AiCampaignVisibility.PrivateWindowsAreDisclosed(mixedHand)
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(mixedHand with { Decision = new("missing-extra-face", new(),
                    new OptionsPayload(new([new(0, nonland.Name, nonland)], new(1, 1)))) })
                && GameCommandPermissions.Allows(mixedHand, new ChooseOptions(mixedHand.Id, mixedHand.Decision!.Id, [0]))
                && !GameCommandPermissions.Allows(mixedHand, new ChooseOptions(mixedHand.Id, mixedHand.Decision!.Id, [1])),
            "A mixed opponent-hand choice requires explicit current extra faces while readable noneligible cards gain no choice index");
        GameSnapshot OptionFace(Card card) => keyedOptions with {
            Players = [keyedOptions.Players[0], Player(1, [card], []), keyedOptions.Players[2]] };
        check(!AiCampaignVisibility.PrivateWindowsAreDisclosed(keyedOptions with { Decision = null })
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(keyedOptions with { Decision = new("unrelated", new(),
                    new OptionsPayload(new([new(0, "Other", face with { Name = "Other" })], new(1, 1)))) })
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(keyedOptions with { Decision = new("entity-without-faces", new(),
                    new EntitySelectionPayload(new("Choose", true), new("Cancel", true), [])) })
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(OptionFace(face with { VisualId = "extra-identity" }))
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(OptionFace(face with { Selectable = true }))
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(OptionFace(face with { Highlighted = true }))
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(OptionFace(face with { Text = "Undisclosed rules" }))
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(keyedOptions, domain: DecisionActionDomain.None with {
                    Sources = [new(keyedOptions.Id, keyedOptions.Decision!.Id, "unrelated-key", "unrelated-source", [])] }),
            "Anonymous opponent-hand choices require the current exact readable face and exclude physical identity, selection flags and actionable source domains");
        var ownOrdering = keyedOptions with { Players = [Player(0, [], [face with { VisualId = "owned-look" }]), Player(1, [], []), Player(2, [], [])] };
        check(AiCampaignVisibility.PrivateWindowsAreDisclosed(ownOrdering)
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(keyedOptions with {
                    Players = [keyedOptions.Players[0], keyedOptions.Players[1], Player(2, [face], [])] })
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(ownOrdering with {
                    Players = [ownOrdering.Players[0], Player(1, [face], []), ownOrdering.Players[2]] }),
            "Current own-library disclosure preserves its scoped identities while one shared face budget rejects extra copies across every hidden zone");
        var top = face with { VisualId = "known-top" };
        var look = revealed with { Decision = null, Players = [Player(0, [], [top], top), Player(1, [], []), Player(2, [], [])] };
        check(AiCampaignVisibility.PrivateWindowsAreDisclosed(look)
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(look, new(DecisionIntent.Search))
                && !AiCampaignVisibility.PrivateWindowsAreDisclosed(look with {
                    Players = [Player(0, [], [top, face], top), look.Players[1], look.Players[2]] }),
            "An explicit top disclosure authorizes exactly its single occurrence and no remainder of the library");
        var offeredSearch = look with { Decision = new("offered-search", new(),
            new ConfirmationPayload(new("Search library", true), new("Don't search", true), new(0, "Battlefield", ""))) };
        var cancelSearch = look with { Decision = new("cancel-search", new(Message: "Cancel Search? Up to 1 more card(s) can be selected."),
            new ConfirmationPayload(new("Yes", true), new("No", true))) };
        bool SearchConfirmationAccepts(GameSnapshot confirmation, Card visible, Card? disclosed = null, int owner = 0) => AiCampaignVisibility.PrivateWindowsAreDisclosed(
            confirmation with { Players = owner == 0
                ? [Player(0, [], [visible], disclosed ?? top), Player(1, [], []), Player(2, [], [])]
                : [Player(0, [], []), Player(1, [], [visible], disclosed ?? top), Player(2, [], [])] }, new(DecisionIntent.Search));
        foreach (var confirmation in new[] { offeredSearch, cancelSearch })
            check(SearchConfirmationAccepts(confirmation, top)
                    && !SearchConfirmationAccepts(confirmation, top with { VisualId = "another-occurrence" })
                    && !SearchConfirmationAccepts(confirmation, top with { Text = "Undisclosed rules" })
                    && !SearchConfirmationAccepts(confirmation, top with { Selectable = true })
                    && !SearchConfirmationAccepts(confirmation, top with { Highlighted = true })
                    && !SearchConfirmationAccepts(confirmation, top, top with { FaceDown = true })
                    && !SearchConfirmationAccepts(confirmation, top, owner: 1)
                    && !AiCampaignVisibility.PrivateWindowsAreDisclosed(confirmation with {
                        Players = [Player(0, [], [top, face], top), look.Players[1], look.Players[2]] }, new(DecisionIntent.Search))
                    && !AiCampaignVisibility.PrivateWindowsAreDisclosed(confirmation, new(DecisionIntent.Search),
                        DecisionActionDomain.None with { PoolManaColors = ["G"] })
                    && !AiCampaignVisibility.PrivateWindowsAreDisclosed(confirmation, new(DecisionIntent.Search),
                        DecisionActionDomain.None with { Coverage = ActionDomainCoverage.Complete })
                    && !AiCampaignVisibility.PrivateWindowsAreDisclosed(confirmation, new(DecisionIntent.Search),
                        DecisionActionDomain.None with { Sources = [new(confirmation.Id, confirmation.Decision!.Id, "top-key", top.VisualId, [])] })
                    && !AiCampaignVisibility.PrivateWindowsAreDisclosed(confirmation, new(DecisionIntent.Search),
                        DecisionActionDomain.None with { Actions = [new("top-action", ActionEffectKind.Land, [], [], ActionAffordability.Payable)] })
                    && !AiCampaignVisibility.PrivateWindowsAreDisclosed(confirmation with {
                        Decision = new("entered-search", new(), new OptionsPayload(new([new(0, top.Name, top)], new(1, 1)))) }, new(DecisionIntent.Search)),
                "Search confirmation " + confirmation.Decision!.Id + " preserves only an independently disclosed read-only own top; entered searches, extra/deep cards, foreign owners, changed faces and action authority remain rejected");
        var prior = new AiDecisionReplayCase(1, "previous-policy-request", "test-policy", revealed,
            DecisionActionDomain.None, new(), new([], []), 1);
        var rejected = revealed with { Revision = 11, Decision = revealed.Decision! with { Id = "rejected-observation" } };
        var raw = new AutomatedSeatObservation(0, rejected,
            DecisionActionDomain.None with { Version = 17, Sources = [new(rejected.Id, rejected.Decision!.Id, "current-key", "stale-occurrence", [])] }, new());
        var manifest = AiCampaignDiagnostics.DescribeFailure(new InvalidOperationException("original validation failure"),
            "host-step", 7, [raw], prior, true, ["secondary diagnostic I/O failure"]);
        check(manifest.GetProperty("authority").GetString() == "none"
                && manifest.GetProperty("rawObservation").GetProperty("scopes")[0].GetProperty("decisionId").GetString() == "rejected-observation"
                && manifest.GetProperty("rawObservation").GetProperty("scopes")[0].GetProperty("offerVersion").GetInt64() == 17
                && manifest.GetProperty("lastPolicyRequest").GetProperty("decisionId").GetString() == "disclosure"
                && manifest.GetProperty("lastPolicyRequest").GetProperty("role").GetString()!.Contains("not the rejected-observation")
                && manifest.GetProperty("exception").GetString()!.Contains("original validation failure")
                && manifest.GetProperty("secondaryDiagnosticErrors")[0].GetString() == "secondary diagnostic I/O failure",
            "Failure evidence distinguishes a raw rejected observation from the preceding policy request without granting authority or replacing the original error");
    }

    internal static async Task<AiCampaignResult> Match(ForgeEngine engine, string directory, int index,
        ImmutableArray<string> decks, AiCampaignLimits limits, ImmutableArray<AiCampaignDeckBinding> bindings,
        MatchSetupSpecification? specification)
    {
        Directory.CreateDirectory(directory);
        string? configurationId = specification == null ? null : "cooperative-campaign-" + index + ".v1";
        string? configurationHash = specification == null ? null : AiCampaignQualification.DefinitionHash(configurationId!, specification, bindings,
            new { policy = new CasualCommanderPolicy().Descriptor.Id, policySeed = limits.PolicySeed + index });
        File.WriteAllText(Path.Combine(directory, "match-config.json"), JsonSerializer.Serialize(new {
            formatVersion = 2, audience = "host-private", match = index, configurationId, configurationHash, specification, decksInSeatOrder = bindings,
            policySeed = limits.PolicySeed + index, limits.Turns, limits.MatchTime, limits.Profile, limits.Goal, engineRandomnessControlled = false
        }, new JsonSerializerOptions { WriteIndented = true }));
        using var evidence = new AiCampaignDiagnostics(directory);
        var provider = new AiCampaignProvider(engine, evidence, limits.Goal == AiCampaignGoal.NaturalOutcome
            ? engine.ReplayPriorAutomatedCommandForCheckAsync : null);
        await using var host = new AiTableHost(provider, _ => evidence.Record(new CasualCommanderPolicy()),
            limits.PolicySeed + index, new(TimeSpan.FromSeconds(10), 4096));
        await using var trace = new StreamWriter(new GZipStream(File.Create(Path.Combine(directory, "public.jsonl.gz")), CompressionLevel.Fastest));
        var elapsed = Stopwatch.StartNew();
        GameSnapshot? state = null;
        int steps = 0, comparisons = 0;
        string stop = "not-started", lastFacts = "", stage = "start-simulation";
        string? failure = null;
        Exception? primaryFailure = null;
        var developed = new HashSet<int>();
        AiCampaignOutcomeProof? outcome = null;
        ConfiguredSimulationStart? configured = null;
        AiCampaignQualificationTracker? qualification = null;
        AiCampaignStepWait? stepWait = null;
        try {
            if (specification != null) {
                var setup = new ConfiguredSimulationSetup(specification, decks);
                configured = await engine.StartConfiguredSimulationAsync(setup);
                ConfiguredSimulationFacts.ValidateReceipt(configured, setup);
                ConfiguredSimulationFacts.ValidateState(configured, configured.State);
                state = configured.State;
                provider.BindConfigured(configured);
                qualification = new(bindings, configured, configurationId!, configurationHash!);
                evidence.BindQualification(qualification);
                File.WriteAllText(Path.Combine(directory, "configured-start.json"), JsonSerializer.Serialize(configured, new JsonSerializerOptions { WriteIndented = true }));
            } else state = await engine.StartSimulationAsync(decks);
            stepWait = new AiCampaignStepWait(state.Id);
            while (true) {
                if (configured != null) ConfiguredSimulationFacts.ValidateState(configured, state);
                stage = "host-step";
                await host.StepAsync();
                stage = "observe-public";
                state = await engine.ObserveSimulationAsync() ?? throw new InvalidDataException("The campaign lost its public observation.");
                if (configured != null) ConfiguredSimulationFacts.ValidateState(configured, state);
                steps++;
                stage = "validate-public-and-private-observations";
                if (host.LastFault != null) throw new InvalidOperationException("Host fault: " + JsonSerializer.Serialize(host.LastFault));
                if (state.Status == "error") throw new InvalidOperationException(state.Error ?? "Rules engine failure.");
                if (state.ViewerId != -1 || state.Decision != null
                    || state.Players.Any(player => !player.Zone("Hand").Cards.IsEmpty || !player.Zone("Library").Cards.IsEmpty)
                    || CardViews.InZones(state).Any(item => item.Card.Key.Length > 0))
                    throw new InvalidDataException("Public spectator disclosed private decision/card authority.");
                evidence.ObservePublic(state);
                foreach (var player in state.Players)
                    if (player.Zone("Battlefield").Cards.Any(card => card.Type.Contains("Land", StringComparison.Ordinal))) developed.Add(player.Id);
                foreach (var bot in provider.Last) {
                    if (bot.State.ViewerId != bot.SeatId || !AiCampaignVisibility.PrivateWindowsAreDisclosed(bot.State, bot.Semantics, bot.Domain))
                        throw new InvalidDataException("Automated seat disclosed another private hand or library order.");
                    if (state.BoardRevision == bot.State.BoardRevision && state.Id == bot.State.Id) {
                        if (!AiWholeSeatEngineCheck.ComparePublicProjection(state, bot.State, directory))
                            throw new InvalidDataException("Same-revision public projections diverged.");
                        comparisons++;
                    }
                }
                string facts = AiWholeSeatEngineCheck.ReplayFacts(state);
                stage = "record-public-checkpoint";
                if (facts != lastFacts) {
                    lastFacts = facts;
                    await trace.WriteLineAsync(JsonSerializer.Serialize(new { step = steps, elapsedMilliseconds = elapsed.Elapsed.TotalMilliseconds, state }));
                }
                stage = "check-continuation";
                if (state.Status == "finished") { stop = "natural-outcome"; break; }
                if (state.Turn >= limits.Turns) { stop = "turn-budget"; break; }
                if (elapsed.Elapsed >= limits.MatchTime) {
                    if (limits.Goal == AiCampaignGoal.RequestedTurns && state.Turn < 8)
                        throw new TimeoutException("The campaign did not reach two multiplayer rounds within its time budget.");
                    stop = "time-budget"; break;
                }
                await stepWait.WaitAsync(state);
            }
        } catch (Exception error) { stop = "mechanical-failure"; failure = error.ToString(); primaryFailure = error; }
        finally {
            // Prove the observed end before the only lifecycle intervention.
            // A later StopSimulation result can never become a natural finish.
            outcome = AiCampaignOutcomeProof.Capture(state, stop, host.LastFault, developed, provider.Last);
            var outcomeCaptureError = evidence.PreserveOutcome(outcome, state);
            if (outcomeCaptureError != null && primaryFailure == null) {
                stage = "capture-public-outcome"; stop = "mechanical-failure";
                primaryFailure = outcomeCaptureError; failure = outcomeCaptureError.ToString();
            }
            var captureError = evidence.PreserveObservations(provider.Last);
            if (captureError != null && primaryFailure == null) {
                stage = "capture-private-observations"; stop = "mechanical-failure";
                primaryFailure = captureError; failure = captureError.ToString();
            }
            if (primaryFailure != null) evidence.PreserveFailure(primaryFailure, stage, steps, provider.Last);
            if (state != null) {
                try { await engine.StopSimulationAsync(state.Id); }
                catch (Exception error) {
                    stop = "mechanical-failure";
                    failure = (failure == null ? "" : failure + "\n") + "Simulation teardown: " + error;
                    if (primaryFailure == null) evidence.PreserveFailure(error, "stop-simulation", steps, provider.Last);
                }
            }
        }
        var result = new AiCampaignResult(index, stop, failure, state?.Turn ?? 0, steps, developed.Count,
            evidence.Accepted, evidence.Commands.GetValueOrDefault(nameof(UseOfferedAction)), comparisons, elapsed.Elapsed.TotalMilliseconds, evidence.Summary(),
            AiCampaignContinuation.Assess(stop, limits.Turns, state?.Turn ?? 0, outcome?.VerifiedNaturalOutcome == true, limits.Goal)) {
                Profile = limits.Profile, Goal = limits.Goal, Outcome = outcome, ConfigurationId = configurationId,
                ConfigurationSha256 = configurationHash, Setup = configured?.Setup, Participants = configured?.Participants ?? [],
                DeckQualification = qualification?.Summary(stop, outcome?.VerifiedNaturalOutcome == true, failure) ?? [],
                Scheduling = stepWait?.Evidence };
        File.WriteAllText(Path.Combine(directory, "result.json"), JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
        return result;
    }
}
