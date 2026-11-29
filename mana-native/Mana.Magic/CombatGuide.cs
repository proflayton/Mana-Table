using Mana.Contracts;
using System.Collections.Immutable;

namespace Mana.Magic;

// Presentation of the engine's legal pairs; no combat rules are computed here.
public static class CombatGuide
{
    // Sum the current public occurrences, not a cohort's representative face.
    // This is attack strength, not a forecast of damage after blocks/effects.
    public static ImmutableArray<PlayerAttackTotal> PlayerAttackTotals(GameSnapshot state)
    {
        if (state.Combat is not { } combat) return [];
        var cards = CardViews.InZones(state).Where(item => item.Card.CombatId.Length > 0)
            .GroupBy(item => item.Card.CombatId).ToDictionary(group => group.Key, group => group.First().Card, StringComparer.Ordinal);
        return combat.Attackers.Where(attack => attack.HasDefender && attack.Defender?.Kind != "card")
            .GroupBy(attack => attack.Defender?.PlayerId ?? attack.DefendingPlayerId)
            .Select(group => {
                long power = 0; int unknown = 0;
                foreach (var attack in group) {
                    if (cards.GetValueOrDefault(attack.CardId)?.Power is { } current) power += Math.Max(0, (long)current);
                    else unknown++;
                }
                return new PlayerAttackTotal(group.Key, group.Count(), power, unknown);
            }).ToImmutableArray();
    }
    public static Card? Find(GameSnapshot state, string id) => state.Players.SelectMany(p => p.Zones).SelectMany(z => z.Cards).FirstOrDefault(c => c.CombatId == id);
    public static bool CanSelect(GameSnapshot state, Card card) => !string.IsNullOrEmpty(card.Key) && (state.Decision?.Payload switch {
        AttackPayload => state.Combat?.AttackOptions.Any(a => a.CardId == card.CombatId && a.Defenders.Length > 0) == true,
        BlockPayload => state.Combat?.Attackers.Any(a => a.EligibleBlockerIds.Contains(card.CombatId)) == true,
        _ => false
    });
    public static bool CanConfirm(GameSnapshot state) => DecisionCommands.Confirm(state) != null;
    public static DecisionCommand? Remove(GameSnapshot state, string source, string? attackerId = null)
    {
        var d = state.Decision; var card = Find(state, source);
        if (d == null || card == null || !CanSelect(state, card)) return null;
        if (d.Payload is AttackPayload && state.Combat?.Attackers.FirstOrDefault(a => a.CardId == source) is { } attack) {
            if (!attack.HasDefender) return null;
            if (attack.Defender is { Kind: "card" } defender) {
                var target = Find(state, defender.Id);
                return target != null && LegalTargets.CanAttackCard(state, source, defender.Id)
                    ? new ToggleAttackPermanent(state.Id, d.Id, card.Key, target.Key) : null;
            }
            return LegalTargets.CanAttack(state, source, attack.DefendingPlayerId)
                ? new ToggleAttackPlayer(state.Id, d.Id, card.Key, attack.DefendingPlayerId) : null;
        }
        if (d.Payload is BlockPayload && state.Combat?.Attackers.FirstOrDefault(a => a.BlockerIds.Contains(source) && (attackerId == null || a.CardId == attackerId)) is { } blocked) {
            var attacker = Find(state, blocked.CardId);
            return attacker != null && LegalTargets.CanBlock(state, source, blocked.CardId)
                ? new ToggleBlock(state.Id, d.Id, attacker.Key, card.Key) : null;
        }
        return null;
    }
}

public sealed record PlayerAttackTotal(int PlayerId, int Attackers, long KnownPower, int UnknownPower)
{
    public string Power => UnknownPower == Attackers ? "?" : KnownPower + (UnknownPower > 0 ? "+" : "");
    public string Caption => Power + " power \u00b7 " + Attackers + (Attackers == 1 ? " attacker" : " attackers");
}
