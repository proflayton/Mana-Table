package forge.api;

import com.google.gson.Gson;
import org.testng.annotations.Test;
import org.testng.annotations.DataProvider;

import java.nio.file.Files;
import java.util.List;
import java.util.Map;

import static forge.api.RulesScenario.*;
import static org.testng.Assert.*;

/** Actual rules prompts from the reported land-sacrifice/recursion deck. */
public class GitrogDeckAuditTest {
    private static final Gson JSON = new Gson();

    @DataProvider(name = "landPayments")
    public Object[][] landPayments() { return new Object[][] {{1, false}, {3, false}, {3, true}}; }

    @Test(dataProvider = "landPayments", groups = "canonical-interaction", timeOut = 90000)
    public void upkeepLandPaymentRetainsItsCostOwner(int lands, boolean decline) throws Exception {
        var permanents = new java.util.ArrayList<>(java.util.Collections.nCopies(lands, "Forest"));
        permanents.add("The Gitrog Monster");
        try (var game = RulesScenario.automated("gitrog-upkeep-cost-" + lands + "-" + decline, Map.of(0,
                permanents), "Progenitus", "Rhys the Redeemed")) {
            var choice = game.until(input -> text(input.state(), "phaseKey").equals("UPKEEP")
                    && text(input.prompt(), "inputType").equals("InputSelectCardsFromList"));
            var observation = JSON.toJsonTree(game.session(choice.seat()).automatedObservation()).getAsJsonObject();
            Files.writeString(game.evidence.resolve("upkeep-observation.json"), JSON.toJson(observation));
            var semantics = observation.getAsJsonObject("semantics");
            assertTrue(semantics.get("selectionIsCost").getAsBoolean(),
                    "Sacrificing a land pays the upkeep cost; it is not the parent effect sacrificing Gitrog");
            assertEquals(text(semantics, "intent"), "Sacrifice");
            assertEquals(semantics.get("amount").getAsInt(), 1);
            assertTrue(semantics.has("costPayment"), "The current resolving cost retains its payer and remaining bill");
            int hand = count(viewer(choice.state()), "Hand");
            if (decline) assertTrue(game.answer(choice, Map.of("action", "cancel")));
            else {
                var land = zone(viewer(choice.state()), "Battlefield").getAsJsonArray("cards").asList().stream()
                        .map(value -> value.getAsJsonObject()).filter(card -> text(card, "name").equals("Forest")
                                && card.get("selectable").getAsBoolean()).findFirst().orElseThrow();
                assertTrue(game.answer(choice, Map.of("action", "card", "key", text(land, "key"))));
            }
            var main = game.until(input -> input.seat() == choice.seat() && text(input.state(), "phaseKey").equals("MAIN1")
                    && text(input.prompt(), "inputType").equals("InputPassPriority"));
            var field = zone(viewer(main.state()), "Battlefield").getAsJsonArray("cards").asList().stream()
                    .map(value -> value.getAsJsonObject()).toList();
            assertEquals(field.stream().anyMatch(card -> text(card, "name").equals("The Gitrog Monster")), !decline);
            assertEquals(field.stream().filter(card -> text(card, "name").equals("Forest")).count(), (long)(decline ? lands : lands - 1));
            assertEquals(count(viewer(main.state()), "Hand"), hand + (decline ? 1 : 2),
                    "Paying a land produces the real Gitrog draw as well as the normal draw step");
            assertNull(HeadlessPlatform.query(game.table, () -> game.table.game.costPaymentStack.peek()),
                    "Completion or cancellation retires the resolving cost owner");
        }
    }

    @Test(groups = "canonical-interaction", timeOut = 90000)
    public void upkeepWithoutALegalLandSacrificesGitrogAndContinues() throws Exception {
        try (var game = RulesScenario.automated("gitrog-upkeep-no-land", Map.of(0,
                List.of("The Gitrog Monster")), "Progenitus", "Rhys the Redeemed")) {
            var main = game.until(input -> input.seat() == 0 && text(input.state(), "phaseKey").equals("MAIN1")
                    && text(input.prompt(), "inputType").equals("InputPassPriority"));
            assertEquals(count(viewer(main.state()), "Battlefield"), 0);
            assertEquals(text(zone(viewer(main.state()), "Graveyard").getAsJsonArray("cards").get(0).getAsJsonObject(), "name"), "The Gitrog Monster");
            assertNull(HeadlessPlatform.query(game.table, () -> game.table.game.costPaymentStack.peek()));
        }
    }

    @Test(groups = "canonical-interaction", timeOut = 90000)
    public void icetillRecursionMillsDrawsAndStopsAtTheRealLandLimit() throws Exception {
        try (var game = RulesScenario.automated("gitrog-icetill-recursion", Map.of(0,
                List.of("The Gitrog Monster", "Icetill Explorer", "Elven Chorus", "Forest", "Forest", "Forest")),
                "Forest", "Rhys the Redeemed")) {
            var upkeep = game.until(input -> input.seat() == 0 && text(input.prompt(), "inputType").equals("InputSelectCardsFromList"));
            var land = zone(viewer(upkeep.state()), "Battlefield").getAsJsonArray("cards").asList().stream()
                    .map(value -> value.getAsJsonObject()).filter(card -> text(card, "name").equals("Forest")).findFirst().orElseThrow();
            assertTrue(game.answer(upkeep, Map.of("action", "card", "key", text(land, "key"))));
            var main = game.until(input -> input.seat() == 0 && text(input.state(), "phaseKey").equals("MAIN1")
                    && text(input.prompt(), "inputType").equals("InputPassPriority"));
            for (int play = 1; play <= 3; play++) {
                int hand = count(viewer(main.state()), "Hand"), library = count(viewer(main.state()), "Library");
                String oldTop = text(zone(viewer(main.state()), "Library").getAsJsonObject("topCard"), "visualId");
                var graveLand = zone(viewer(main.state()), "Graveyard").getAsJsonArray("cards").get(0).getAsJsonObject();
                var catalog = JSON.toJsonTree(game.session(0).sourceActions(request(main, Map.of("key", text(graveLand, "key"))))).getAsJsonObject();
                Files.writeString(game.evidence.resolve("recursion-catalog-" + play + ".json"), JSON.toJson(Map.of("catalog", catalog, "state", main.state())));
                var action = catalog.getAsJsonArray("actions").asList().stream().map(value -> value.getAsJsonObject())
                        .filter(value -> text(value, "kind").equals("play")).findFirst().orElseThrow();
                assertTrue(game.answer(main, Map.of("action", "useSourceAction", "key", text(graveLand, "key"), "actionId", text(action, "id"))));
                int expectedPlay = play;
                main = game.until(input -> input.seat() == 0 && text(input.prompt(), "inputType").equals("InputPassPriority")
                        && input.state().getAsJsonArray("stack").isEmpty()
                        && viewer(input.state()).get("landPlaysUsed").getAsInt() == expectedPlay
                        && count(viewer(input.state()), "Hand") == hand + 1);
                assertEquals(count(viewer(main.state()), "Library"), library - 2, "One real mill and one Gitrog draw per land play");
                assertEquals(count(viewer(main.state()), "Graveyard"), 1, "The replayed land leaves; the newly milled land replaces it");
                assertNotEquals(text(zone(viewer(main.state()), "Library").getAsJsonObject("topCard"), "visualId"), oldTop,
                        "Chorus tracks the new occurrence even when every card has the same name");
                assertTrue(zone(player(game.state(1), 0), "Library").get("topCard").isJsonNull(), "Another seat cannot see the private library top");
            }
            var lastLand = zone(viewer(main.state()), "Graveyard").getAsJsonArray("cards").get(0).getAsJsonObject();
            var exhausted = JSON.toJsonTree(game.session(0).sourceActions(request(main, Map.of("key", text(lastLand, "key"))))).getAsJsonObject();
            assertTrue(exhausted.getAsJsonArray("actions").isEmpty(), "Recursion cannot invent a fourth land play");
        }
    }

    @Test(groups = "canonical-interaction", timeOut = 90000)
    public void removingOneSimultaneousGrantKeepsTheOther() throws Exception {
        try (var game = RulesScenario.automated("gitrog-land-grant-removal", Map.of(0,
                List.of("The Gitrog Monster", "Icetill Explorer", "Altar of Dementia", "Forest", "Forest", "Forest")),
                "Forest", "Rhys the Redeemed")) {
            var upkeep = game.until(input -> input.seat() == 0 && text(input.prompt(), "inputType").equals("InputSelectCardsFromList"));
            assertTrue(game.answer(upkeep, Map.of("action", "card", "key", text(card(upkeep, "Forest"), "key"))));
            var main = game.until(input -> input.seat() == 0 && text(input.state(), "phaseKey").equals("MAIN1")
                    && text(input.prompt(), "inputType").equals("InputPassPriority"));
            assertEquals(viewer(main.state()).get("landPlayLimit").getAsInt(), 3);
            activate(game, main, "Altar of Dementia");
            boolean sacrificed = false;
            for (int step = 0; step < 4; step++) {
                var input = game.until(next -> next.seat() == 0 && (text(next.prompt(), "inputType").equals("InputSelectTargets")
                        || text(next.prompt(), "inputType").equals("InputSelectCardsFromList")
                        || text(next.prompt(), "inputType").equals("InputPassPriority")));
                String type = text(input.prompt(), "inputType");
                if (type.equals("InputSelectTargets")) assertTrue(game.answer(input, Map.of("action", "player", "playerId", 1)));
                else if (type.equals("InputSelectCardsFromList")) {
                    assertTrue(game.answer(input, Map.of("action", "card", "key", text(card(input, "Icetill Explorer"), "key"))));
                    sacrificed = true;
                } else {
                    assertTrue(sacrificed);
                    assertEquals(viewer(input.state()).get("landPlayLimit").getAsInt(), 2,
                            "Removing Icetill retires its grant, while Gitrog's same-timestamp grant remains");
                    assertNotNull(card(input, "The Gitrog Monster"));
                    return;
                }
            }
            fail("The actual sacrifice activation did not reach priority");
        }
    }

    @Test(groups = "canonical-interaction", timeOut = 90000)
    public void simultaneousUnlimitedGrantsRetireIndependently() throws Exception {
        try (var game = RulesScenario.automated("gitrog-unlimited-grant-removal", Map.of(0,
                List.of("Fastbond", "Fastbond", "Seal of Primordium", "Seal of Primordium")), "Forest", "Rhys the Redeemed")) {
            var main = game.until(input -> input.seat() == 0 && text(input.state(), "phaseKey").equals("MAIN1")
                    && text(input.prompt(), "inputType").equals("InputPassPriority"));
            for (int removed = 1; removed <= 2; removed++) {
                assertTrue(HeadlessPlatform.query(game.table, () -> game.table.game.getPlayer(0).getMaxLandPlaysInfinite()));
                activate(game, main, "Seal of Primordium");
                var target = game.until(input -> input.seat() == 0 && text(input.prompt(), "inputType").equals("InputSelectTargets"));
                assertTrue(game.answer(target, Map.of("action", "card", "key", text(card(target, "Fastbond"), "key"))));
                int remaining = 2 - removed;
                main = game.until(input -> input.seat() == 0 && text(input.prompt(), "inputType").equals("InputPassPriority")
                        && input.state().getAsJsonArray("stack").isEmpty()
                        && zone(viewer(input.state()), "Battlefield").getAsJsonArray("cards").asList().stream()
                        .filter(value -> text(value.getAsJsonObject(), "name").equals("Fastbond")).count() == remaining);
                assertEquals(HeadlessPlatform.query(game.table, () -> game.table.game.getPlayer(0).getMaxLandPlaysInfinite()), remaining > 0);
            }
        }
    }

    private static com.google.gson.JsonObject card(Input input, String name) {
        return zone(viewer(input.state()), "Battlefield").getAsJsonArray("cards").asList().stream()
                .map(value -> value.getAsJsonObject()).filter(value -> text(value, "name").equals(name)).findFirst().orElseThrow();
    }

    private static void activate(RulesScenario game, Input input, String name) {
        var source = card(input, name);
        var catalog = JSON.toJsonTree(game.session(input.seat()).sourceActions(request(input, Map.of("key", text(source, "key"))))).getAsJsonObject();
        var action = catalog.getAsJsonArray("actions").asList().stream().map(value -> value.getAsJsonObject())
                .filter(value -> text(value, "kind").equals("activate")).findFirst().orElseThrow();
        assertTrue(game.answer(input, Map.of("action", "useSourceAction", "key", text(source, "key"), "actionId", text(action, "id"))));
    }
}
