using System.Collections.Immutable;
using System.Text.Json;
using Mana.Forge;

namespace Mana.Table;

internal static partial class AiReleaseGoldens
{
    // Controlled upkeep proofs and optional private full-list sampling share the
    // ordinary policy host. A cutoff is retained as inconclusive, never a win.
    internal static async Task RunGitrogStandaloneAsync(ForgePaths paths, string productionJar, string? deckFile)
    {
        Directory.CreateDirectory(paths.Profile);
        var runtime = AiReleaseEvaluation.VerifyRuntime(paths, productionJar);
        await using var engine = new ForgeEngine(paths);
        await engine.InitializeAsync(); await engine.EnableAutomatedSeatsAsync();
        var results = new List<AiGoldenResult>();
        string actor = await Save("AI Gitrog upkeep opponent", "Deck\n99 Forest\nCommander\n1 Rhys the Redeemed");
        foreach (var scenario in Scenarios.Where(item => item.Id.StartsWith("gitrog-", StringComparison.Ordinal))) {
            string deck = await Save("AI gate " + scenario.Id, "Deck\n99 Forest\nCommander\n1 Rhys the Redeemed");
            var result = await Run(engine, Path.Combine(paths.Profile, scenario.Id), scenario, [deck, actor, actor, actor]);
            results.Add(result);
            File.WriteAllText(Path.Combine(paths.Profile, "gitrog-upkeep-results.json"), JsonSerializer.Serialize(new {
                runtime, results, naturalGameCompletionCredit = false, strategyQualificationCredit = false
            }, new JsonSerializerOptions { WriteIndented = true }));
            if (!result.Passed) throw new InvalidOperationException(result.Detail);
        }
        if (deckFile != null) {
            string focal = await Save("Private deck audit", await File.ReadAllTextAsync(deckFile));
            var opponents = new List<string>();
            foreach (var deck in AiCampaignDecks.All.Take(3)) opponents.Add(await Save("Audit opponent " + deck.Id, deck.List));
            var limits = AiCampaignLimits.Release with { Matches = 1, MatchTime = TimeSpan.FromMinutes(3) };
            var sample = await AiEngineCampaign.Match(engine, Path.Combine(paths.Profile, "full-list"), 0,
                [focal, .. opponents], limits, [], null);
            File.WriteAllText(Path.Combine(paths.Profile, "gitrog-full-list-result.json"), JsonSerializer.Serialize(sample,
                new JsonSerializerOptions { WriteIndented = true }));
            if (sample.MechanicalFailure != null) throw new InvalidOperationException(sample.MechanicalFailure);
        }

        async Task<string> Save(string name, string list) {
            var imported = await engine.ImportAsync(name, list);
            var deck = await engine.OpenDeckAsync(imported.Id);
            if (deck.StructureValid != true || deck.Problem.Length > 0 || !deck.Issues.IsEmpty)
                throw new InvalidDataException("Audit deck rejected: " + name + " " + JsonSerializer.Serialize(deck.Issues));
            var saved = await engine.SaveDeckAsync(deck.Id, deck.Revision);
            if (saved.SaveError.Length > 0) throw new InvalidDataException(saved.SaveError);
            return "deck:" + saved.Id + ":" + saved.LibraryToken;
        }
    }
}
