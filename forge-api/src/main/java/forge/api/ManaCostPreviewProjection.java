package forge.api;

import forge.game.card.CardView;
import forge.game.cost.CostAdjustment;
import forge.game.player.Player;
import forge.game.spellability.SpellAbility;

import java.util.Map;
import java.util.function.Function;

/** Closed read-only mana facts for an already authorized source action. */
final class ManaCostPreviewProjection {
    static Map<String, Object> describe(SpellAbility ability, Player viewer, Function<CardView, String> identity) {
        if (!ActionSemantics.hasManaCost(ability)) return null;
        var adjusted = CostAdjustment.preview(ability);
        return Map.of("costs", adjusted.orElse(ability.getPayCosts()).getCostParts().stream().map(ActionSemantics::cost).toList(),
                "manaCostKnowledge", adjusted.isPresent() ? "Known" : "Unknown",
                "funding", NumericDecisionProjection.funding(ability, viewer, identity));
    }

    private ManaCostPreviewProjection() { }
}
