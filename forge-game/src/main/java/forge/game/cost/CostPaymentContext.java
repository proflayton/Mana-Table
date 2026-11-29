package forge.game.cost;

import forge.game.player.Player;
import forge.game.spellability.SpellAbility;

import java.util.List;

/** Read-only owner of a current cost, including payments made during resolution. */
public interface CostPaymentContext {
    Player getPayer();
    SpellAbility getAbility();
    List<CostPart> getUnpaidCostParts();
}
