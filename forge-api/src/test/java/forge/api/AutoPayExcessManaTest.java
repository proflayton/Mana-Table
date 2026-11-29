package forge.api;

import com.google.gson.Gson;
import com.google.gson.JsonObject;
import org.testng.annotations.DataProvider;
import org.testng.annotations.Test;

import java.util.List;
import java.util.Map;

import static forge.api.RulesScenario.*;
import static org.testng.Assert.*;

/** Real Auto payment, including the reduced Loyal Unicorn bill reported in a
 * Lathiel game. Nominal source previews are not evidence of actual payment. */
public class AutoPayExcessManaTest {
    private static final Gson JSON = new Gson();

    @Test(groups = "canonical-interaction", timeOut = 90000)
    public void reducedLoyalUnicornLeavesSolRingAvailableInsteadOfFloatingOne() throws Exception {
        try (var game = new RulesScenario("auto-pay-lathiel-loyal-unicorn",
                Map.of(0, List.of("Radagast of Rhosgobel", "Sol Ring", "Ash Barrens", "Plains", "Plains", "Plains")),
                "Loyal Unicorn", "Lathiel, the Bounteous Dawn")) {
            var payment = begin(game, "Loyal Unicorn");
            var parts = payment.prompt().getAsJsonArray("unpaidManaParts").asList().stream().map(value -> value.getAsJsonObject()).toList();
            assertEquals(parts.size(), 2);
            assertTrue(parts.stream().anyMatch(part -> text(part, "symbol").equals("{1}") && part.get("count").getAsInt() == 1));
            assertTrue(parts.stream().anyMatch(part -> text(part, "symbol").equals("{W}") && part.get("count").getAsInt() == 1));
            var paid = pay(game, payment, "Loyal Unicorn");
            assertFalse(card(paid, "Battlefield", "Sol Ring").get("tapped").getAsBoolean(),
                    "Auto must leave Sol Ring available when a safe one-mana land covers the final generic unit");
            assertEquals(pool(paid), 0, "The reported payment can finish without unnecessary floating mana");
            assertEquals(tapped(paid), 2, "Avoiding excess must not activate extra sources");
        }
    }

    @DataProvider public Object[][] ordinaryPayments() {
        return new Object[][] {
                {"one-colorless-land", "Shadowspear", List.of("Sol Ring", "Wastes"), false, 0, 1},
                {"one-colored-land", "Shadowspear", List.of("Sol Ring", "Plains", "Plains"), false, 0, 1},
                {"two-generic", "Mind Stone", List.of("Sol Ring", "Plains", "Plains"), true, 0, 1},
                {"necessary-bundle", "Shadowspear", List.of("Sol Ring"), true, 1, 1},
                {"true-colorless", "Matter Reshaper", List.of("Sol Ring", "Plains", "Plains"), true, 0, 2},
                {"keep-held-color", "Explore", List.of("Sol Ring", "Forest", "Forest"), true, 1, 2},
                {"avoid-tap-damage", "Shadowspear", List.of("Sol Ring", "Plains", "Manabarbs"), true, 1, 1},
                {"do-not-sacrifice", "Shadowspear", List.of("Sol Ring", "Lotus Petal"), true, 1, 1}
        };
    }

    @Test(groups = "canonical-interaction", timeOut = 90000)
    public void twoPrairiesAndASeedLandCastTheActualThreeManaSpell() throws Exception {
        try (var game = new RulesScenario("auto-pay-prairie-chain-cast",
                Map.of(0, List.of("Sungrass Prairie", "Sungrass Prairie", "Forest")),
                "Mirri, Weatherlight Duelist", "Lathiel, the Bounteous Dawn")) {
            var payment = begin(game, "Mirri, Weatherlight Duelist");
            var paid = pay(game, payment, "Mirri, Weatherlight Duelist");
            assertEquals(tapped(paid), 3, "Both actual filters and their seed land pay the spell");
            assertEquals(pool(paid), 0);
        }
    }

    @Test(dataProvider = "ordinaryPayments", groups = "canonical-interaction", timeOut = 90000)
    public void exactPaymentKeepsBundledManaColorlessAndOtherCostsCorrect(String name, String spell, List<String> sources,
            boolean ringTapped, int floating, int sourceTaps) throws Exception {
        try (var game = new RulesScenario("auto-pay-excess-" + name, Map.of(0, sources), spell, "Lathiel, the Bounteous Dawn")) {
            var payment = begin(game, spell);
            int life = viewer(payment.state()).get("life").getAsInt();
            var paid = pay(game, payment, spell);
            assertEquals(card(paid, "Battlefield", "Sol Ring").get("tapped").getAsBoolean(), ringTapped);
            assertEquals(pool(paid), floating);
            assertEquals(tapped(paid), sourceTaps);
            assertEquals(viewer(paid).get("life").getAsInt(), life, "Saving one floating mana must not choose a damaging land");
            if (sources.contains("Lotus Petal")) assertNotNull(card(paid, "Battlefield", "Lotus Petal"),
                    "Saving one floating mana must not consume a disposable source");
        }
    }

    private static Input begin(RulesScenario game, String spell) throws Exception {
        var main = game.until(next -> next.seat() == 0 && priority(next) && text(next.state(), "phaseKey").equals("MAIN1"));
        var hand = card(main.state(), "Hand", spell);
        var catalog = JSON.toJsonTree(game.session(0).sourceActions(request(main, Map.of("key", text(hand, "key"))))).getAsJsonObject();
        var cast = catalog.getAsJsonArray("actions").asList().stream().map(value -> value.getAsJsonObject())
                .filter(action -> text(action, "kind").equals("cast")).findFirst().orElseThrow();
        assertTrue(game.answer(main, Map.of("action", "useSourceAction", "key", text(catalog, "sourceCardKey"), "actionId", text(cast, "id"))));
        return game.until(next -> next.seat() == 0 && text(next.prompt(), "inputType").startsWith("InputPayMana"));
    }

    private static JsonObject pay(RulesScenario game, Input payment, String spell) throws Exception {
        assertTrue(payment.prompt().get("okEnabled").getAsBoolean());
        assertTrue(game.answer(payment, Map.of("action", "ok")));
        return game.until(next -> next.seat() == 0 && priority(next) && stacked(next.state(), spell)).state();
    }
    private static boolean priority(Input input) { return text(input.prompt(), "inputType").equals("InputPassPriority"); }
    private static JsonObject card(JsonObject state, String zoneName, String name) {
        return zone(viewer(state), zoneName).getAsJsonArray("cards").asList().stream().map(value -> value.getAsJsonObject())
                .filter(card -> text(card, "name").equals(name)).findFirst().orElseThrow();
    }
    private static boolean stacked(JsonObject state, String name) {
        return state.getAsJsonArray("stack").asList().stream().map(value -> value.getAsJsonObject())
                .anyMatch(item -> text(item, "name").equals(name));
    }
    private static int pool(JsonObject state) {
        return viewer(state).getAsJsonObject("mana").entrySet().stream().mapToInt(entry -> entry.getValue().getAsInt()).sum();
    }
    private static long tapped(JsonObject state) {
        return zone(viewer(state), "Battlefield").getAsJsonArray("cards").asList().stream()
                .map(value -> value.getAsJsonObject()).filter(card -> card.get("tapped").getAsBoolean()).count();
    }
}
