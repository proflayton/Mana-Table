package forge.ai;

import forge.card.MagicColor;
import forge.card.mana.ManaAtom;
import forge.card.mana.ManaCostShard;
import forge.game.ability.ApiType;
import forge.game.card.Card;
import forge.game.cost.*;
import forge.game.mana.*;
import forge.game.player.Player;
import forge.game.spellability.SpellAbility;
import forge.game.zone.ZoneType;
import java.util.*;

/** Bounded forward funding for stable, fixed-output tap filters. No live preview mutation. */
final class FilterManaPayment {
    private static final byte[] COLORS = {MagicColor.WHITE, MagicColor.BLUE, MagicColor.BLACK, MagicColor.RED, MagicColor.GREEN, ManaAtom.COLORLESS};
    private static final ManaCostShard[] SHARDS = {ManaCostShard.WHITE, ManaCostShard.BLUE, ManaCostShard.BLACK, ManaCostShard.RED, ManaCostShard.GREEN, ManaCostShard.COLORLESS};
    private record Route(int source, SpellAbility ability, int activation, int[] output) { }
    private record Step(Route route, int[] spend) { }
    private record Node(long used, int[] pool, List<Step> steps) { }
    record Plan(List<Step> steps, int[] pool) {
        List<SpellAbility> abilities() { return steps.stream().map(step -> step.route.ability).toList(); }
    }

    static Plan find(ManaCostBeingPaid bill, SpellAbility paidFor, Player player) {
        // Restricted mana, conversion, dynamic output and
        // other resource costs keep the legacy path; this is a closed witness.
        if (paidFor.isManaAbility() || paidFor.isOffering() || paidFor.isEmerge()
                || paidFor.getHostCard().hasConverge() || paidFor.hasParam("AIManaPref") || paidFor.getHostCard().hasSVar("AIManaPref")
                || bill.getConvertedManaCost() > 32) return null;
        for (int i = 0; i < COLORS.length; i++) if (player.getManaPool().getPossibleColorUses(COLORS[i]) != COLORS[i]) return null;
        for (var shard : bill.getDistinctShards()) if (shard != ManaCostShard.GENERIC && !Arrays.asList(SHARDS).contains(shard)) return null;
        var battlefield = player.getCardsIn(ZoneType.Battlefield);
        if (battlefield.stream().filter(card -> !card.isTapped() && card.getManaAbilities().stream().anyMatch(ability ->
                ability.getPayCosts() != null && ability.getPayCosts().getTotalMana().isPureGeneric()
                    && ability.getPayCosts().getTotalMana().getGenericCost() > 0)).limit(2).count() < 2) return null;
        var initialPool = new int[6];
        for (Mana mana : player.getManaPool()) {
            var part = mana.getManaAbility();
            int lane = lane(mana.getColor());
            if (lane < 0 || mana.isRestricted() || !paidFor.allowsPayingWithShard(mana.getSourceCard(), mana.getColor())
                    || part != null && (part.getTriggersWhenSpent() || part.isCannotCounterPaidWith() || part.isCombatMana() || part.isPersistentMana())) return null;
            initialPool[lane]++;
        }
        var routes = new ArrayList<Route>();
        int sources = 0, filters = 0;
        for (Card card : battlefield) {
            if (card.isTapped()) continue;
            int index = sources;
            boolean found = false, filter = false;
            for (var ability : card.getManaAbilities()) {
                // Query copies keep preview-only activators off the live source.
                SpellAbility inspected = ability.copyForQuery(player);
                if (inspected.getApi() != ApiType.Mana || !ManaSourceFacts.simpleTapSourceIsStable(inspected, true)
                        || !inspected.canPlay(true) || inspected.getMapParams().keySet().stream().anyMatch(key -> key.startsWith("Condition")
                            || key.startsWith("Unless") || Set.of("Optional", "Chooser").contains(key))) continue;
                String produced = inspected.getManaPart().getOrigProduced();
                if (!produced.matches("[WUBRGC]( [WUBRGC])*")) continue;
                int amount;
                try { amount = Integer.parseInt(inspected.getParamOrDefault("Amount", "1")); } catch (NumberFormatException dynamic) { continue; }
                if (amount < 1 || amount > 8) continue;
                int activation = inspected.getPayCosts().getTotalMana().getGenericCost();
                if (activation > 4) continue;
                var output = new int[6]; boolean allowed = true;
                for (String color : produced.split(" ")) {
                    int lane = lane((byte) ManaAtom.fromName(color));
                    if (lane < 0 || !paidFor.allowsPayingWithShard(card, COLORS[lane])) { allowed = false; break; }
                    output[lane] += amount;
                }
                if (!allowed || Arrays.stream(output).sum() > 16 || Arrays.stream(output).sum() <= activation) continue;
                routes.add(new Route(index, ability, activation, output)); found = true; filter |= activation > 0;
            }
            if (found) { sources++; if (filter) filters++; }
        }
        if (filters < 2 || sources > 48) return null;
        // Equivalent fixed tap sources have no different costs, side effects
        // or spending permissions inside this boundary. Expand one available
        // representative per route so many basic lands do not exhaust search.
        var profiles = new HashMap<Integer, String>();
        for (int source = 0; source < sources; source++) {
            final int selected = source;
            profiles.put(source, routes.stream().filter(route -> route.source == selected)
                .map(route -> route.activation + ":" + Arrays.toString(route.output)).sorted().toList().toString());
        }
        // Prefer ordinary production at equal depth. A shorter ordinary route
        // deliberately declines this witness and retains existing preferences.
        routes.sort(Comparator.comparingInt(Route::activation));
        var queue = new ArrayDeque<Node>(); queue.add(new Node(0, initialPool, List.of()));
        var seen = new HashSet<String>(); int work = 8192;
        while (!queue.isEmpty() && work-- > 0) {
            var node = queue.remove();
            if (covers(node.pool, bill)) return node.steps.stream().filter(step -> step.route.activation > 0).count() < 2 ? null : new Plan(node.steps, node.pool);
            var triedRoutes = new HashSet<String>();
            for (var route : routes) {
                if ((node.used & (1L << route.source)) != 0 || Arrays.stream(node.pool).sum() < route.activation) continue;
                if (!triedRoutes.add(profiles.get(route.source) + ":" + route.activation + ":" + Arrays.toString(route.output))) continue;
                var spends = new ArrayList<int[]>();
                allocations(node.pool, route.activation, 0, new int[6], spends);
                for (var spend : spends) {
                    if (--work <= 0) return null;
                    var next = node.pool.clone();
                    for (int i = 0; i < 6; i++) next[i] += route.output[i] - spend[i];
                    long used = node.used | (1L << route.source);
                    if (!seen.add(used + ":" + Arrays.toString(next))) continue;
                    var steps = new ArrayList<>(node.steps); steps.add(new Step(route, spend));
                    queue.add(new Node(used, next, List.copyOf(steps)));
                }
            }
        }
        return null;
    }

    static boolean execute(Plan plan, ManaCostBeingPaid bill, SpellAbility paidFor, Player player, boolean effect) {
        for (var step : plan.steps) {
            var ability = step.route.ability; ability.setActivatingPlayer(player);
            if (!ability.canPlay()) return false;
            var decision = new AiCostDecision(player, ability, effect, true) {
                @Override public PaymentDecision visit(CostPartMana part) {
                    if (!part.getManaCostFor(ability).isPureGeneric() || part.getManaCostFor(ability).getGenericCost() != step.route.activation) return null;
                    var needed = step.spend.clone(); var chosen = new ArrayList<Mana>();
                    for (Mana mana : player.getManaPool()) {
                        int lane = lane(mana.getColor());
                        if (lane >= 0 && needed[lane] > 0 && mana.meetsManaRestrictions(ability)
                                && ability.allowsPayingWithShard(mana.getSourceCard(), mana.getColor())) { chosen.add(mana); needed[lane]--; }
                    }
                    return Arrays.stream(needed).sum() == 0 ? PaymentDecision.mana(chosen) : null;
                }
            };
            if (!new CostPayment(ability.getPayCosts(), ability).payComputerCosts(decision)) return false;
            player.getGame().getStack().addAndUnfreeze(ability);
        }
        return player.getManaPool().payManaCostFromPool(bill, paidFor, false, paidFor.getPayingMana());
    }

    static void previewPaid(Plan plan, ManaCostBeingPaid bill, Player player) {
        for (int i = 0; i < 6; i++) for (int n = 0; n < plan.pool[i]; n++) bill.ai_payMana(MagicColor.toShortString(COLORS[i]), player.getManaPool());
    }
    private static int lane(byte color) { for (int i = 0; i < 6; i++) if (COLORS[i] == color) return i; return -1; }
    private static boolean covers(int[] pool, ManaCostBeingPaid bill) {
        int remaining = 0;
        for (int i = 0; i < 6; i++) { int extra = pool[i] - bill.getUnpaidShards(SHARDS[i]); if (extra < 0) return false; remaining += extra; }
        return remaining >= bill.getGenericManaAmount();
    }
    private static void allocations(int[] pool, int amount, int lane, int[] spend, List<int[]> result) {
        if (lane == 6) { if (amount == 0) result.add(spend.clone()); return; }
        for (int n = 0; n <= Math.min(pool[lane], amount); n++) { spend[lane] = n; allocations(pool, amount - n, lane + 1, spend, result); }
    }
    private FilterManaPayment() { }
}
