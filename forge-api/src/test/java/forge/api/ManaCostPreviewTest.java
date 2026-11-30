package forge.api;

import com.google.gson.Gson;
import com.google.gson.JsonObject;
import org.testng.annotations.Test;
import org.testng.annotations.DataProvider;
import forge.game.zone.ZoneType;
import java.util.ArrayList;

import java.util.List;
import java.util.Map;

import static forge.api.RulesScenario.*;
import static org.testng.Assert.*;

/** A source read must show the same adjusted bill that an actual cast opens. */
public class ManaCostPreviewTest {
    private static final Gson JSON = new Gson();

    @DataProvider public Object[][] adjustments() {
        return new Object[][] {
                {List.of(), 7}, {List.of("Grizzly Bears"), 5}, {List.of("Terra Stomper"), 0},
                {List.of("Colossal Dreadmaw", "Sphere of Resistance"), 2},
                {List.of("Terra Stomper", "Trinisphere"), 1},
                {List.of("Colossal Dreadmaw", "Foundry Inspector", "Foundry Inspector"), 0}
        };
    }

    @Test(dataProvider = "adjustments", timeOut = 90000)
    public void currentCostAppliesIncreasesThenReductionsThenMinimums(List<String> permanents, int generic) throws Exception {
        var battlefield = new ArrayList<>(permanents);
        battlefield.addAll(java.util.Collections.nCopies(10, "Forest"));
        try (var game = new RulesScenario("henge-adjustment-" + generic + "-" + permanents.hashCode(),
                Map.of(0, battlefield), "The Great Henge", "Rhys the Redeemed")) {
            var input = main(game);
            var catalog = query(game, input, "Hand", "The Great Henge");
            var preview = preview(catalog);
            var mana = preview.getAsJsonArray("costs").get(0).getAsJsonObject();
            assertEquals(text(preview, "manaCostKnowledge"), "Known");
            assertEquals(mana.get("amount").getAsInt(), generic);
            assertEquals(mana.getAsJsonArray("manaSymbols"), JSON.toJsonTree(List.of("{G}", "{G}")),
                    "A generic reduction cannot remove either green requirement");
            assertTrue(game.answer(input, command(catalog)));
            var payment = game.until(next -> next.seat() == 0 && text(next.prompt(), "inputType").startsWith("InputPayMana"));
            var bill = payment.prompt().getAsJsonArray("unpaidManaParts").asList().stream().map(value -> value.getAsJsonObject()).toList();
            assertEquals(bill.stream().filter(part -> text(part, "symbol").equals("{G}")).mapToInt(part -> part.get("count").getAsInt()).sum(), 2);
            assertEquals(bill.stream().filter(part -> text(part, "symbol").matches("\\{[0-9]+}")).mapToInt(part ->
                    Integer.parseInt(text(part, "symbol").replaceAll("[{}]", "")) * part.get("count").getAsInt()).sum(), generic);
        }
    }

    @Test(timeOut = 90000)
    public void aNewBoardReadRecomputesTheDiscountAndRepeatedReadsPreserveTheLiveInput() throws Exception {
        try (var game = new RulesScenario("henge-cost-change", Map.of(0,
                List.of("Colossal Dreadmaw", "Grizzly Bears", "Forest")), "The Great Henge", "Rhys the Redeemed")) {
            var input = main(game);
            HeadlessPlatform.query(game.table, () -> null);
            var before = game.state(0);
            var first = query(game, input, "Hand", "The Great Henge");
            for (int read = 0; read < 5; read++) assertEquals(query(game, input, "Hand", "The Great Henge"), first);
            assertEquals(game.state(0), before);
            HeadlessPlatform.query(game.table, () -> {
                var actor = game.table.game.getRegisteredPlayers().get(0);
                var creature = actor.getCardsIn(ZoneType.Battlefield).stream().filter(card -> card.getName().equals("Colossal Dreadmaw")).findFirst().orElseThrow();
                // Controlled transition through the same zone operation used by
                // destroy effects; no invented discount or direct power edit.
                game.table.game.getAction().moveToGraveyard(creature, null);
                game.table.publish();
                return null;
            });
            var after = game.state(0);
            var next = query(game, new Input(0, after, after.getAsJsonObject("prompt")), "Hand", "The Great Henge");
            assertEquals(preview(next).getAsJsonArray("costs").get(0).getAsJsonObject().get("amount").getAsInt(), 5,
                    "Losing the six-power creature immediately leaves only the two-power reduction");
        }
    }

    @DataProvider public Object[][] unresolved() { return new Object[][] {{"Sprout Swarm"}, {"Hungering Hydra"}, {"Everflowing Chalice"}}; }
    @Test(dataProvider = "unresolved", timeOut = 90000)
    public void aChoiceDependentCostRemainsUnknownAndReadingDoesNotChoose(String name) throws Exception {
        try (var game = new RulesScenario("unresolved-cost-" + name.replace(" ", ""),
                Map.of(0, List.of("Forest", "Forest", "Forest")), name, "Rhys the Redeemed")) {
            var input = main(game);
            HeadlessPlatform.query(game.table, () -> null);
            var before = game.state(0);
            var catalog = query(game, input, "Hand", name);
            var preview = preview(catalog);
            assertTrue(preview == null || text(preview, "manaCostKnowledge").equals("Unknown"),
                    "An omitted zero-base preview also leaves its optional payment unknown");
            assertEquals(game.state(0), before);
        }
    }

    private static JsonObject preview(JsonObject catalog) {
        return catalog.getAsJsonArray("actions").get(0).getAsJsonObject().getAsJsonObject("costPreview");
    }

    @Test(timeOut = 90000)
    public void aCommandZonePreviewIncludesThePriorCastTaxExactlyOnce() throws Exception {
        try (var game = new RulesScenario("commander-current-cost", Map.of(0, List.of("Forest", "Forest", "Forest")))) {
            main(game);
            HeadlessPlatform.query(game.table, () -> {
                var actor = game.table.game.getRegisteredPlayers().get(0);
                // Author one previous cast with the engine's commander ledger;
                // the following current cast uses the ordinary production input.
                actor.incCommanderCast(actor.getCommanders().get(0));
                game.table.publish();
                return null;
            });
            var state = game.state(0);
            var input = new Input(0, state, state.getAsJsonObject("prompt"));
            var catalog = query(game, input, "Command", "Rhys the Redeemed");
            var preview = preview(catalog);
            assertEquals(text(preview, "manaCostKnowledge"), "Known");
            assertEquals(preview.getAsJsonArray("costs").get(0).getAsJsonObject().get("amount").getAsInt(), 2);
            assertTrue(game.answer(input, command(catalog)));
            var payment = game.until(next -> next.seat() == 0 && text(next.prompt(), "inputType").startsWith("InputPayMana"));
            assertTrue(payment.prompt().getAsJsonArray("unpaidManaParts").asList().stream().anyMatch(value ->
                    text(value.getAsJsonObject(), "symbol").equals("{2}")), "The actual cast applies the same two-mana tax");
        }
    }

    @Test(timeOut = 90000)
    public void greatHengePreviewIncludesCurrentPowerReductionWithoutCommittingTheCast() throws Exception {
        try (var game = new RulesScenario("henge-cost-preview", Map.of(0,
                List.of("Colossal Dreadmaw", "Forest", "Forest", "Forest", "Forest")),
                "The Great Henge", "Rhys the Redeemed")) {
            var input = main(game);
            var before = game.state(0);
            var catalog = query(game, input, "Hand", "The Great Henge");
            var preview = catalog.getAsJsonArray("actions").get(0).getAsJsonObject().getAsJsonObject("costPreview");
            assertEquals(preview.getAsJsonArray("costs").get(0).getAsJsonObject().get("amount").getAsInt(), 1,
                    "Six power reduces {7}{G}{G} to {1}{G}{G} before casting");
            assertEquals(text(preview, "manaCostKnowledge"), "Known");
            assertEquals(game.state(0), before, "Reading the adjusted cost cannot change the published game");
            assertTrue(game.answer(input, command(catalog)));
            var payment = game.until(next -> next.seat() == 0 && text(next.prompt(), "inputType").startsWith("InputPayMana"));
            var parts = payment.prompt().getAsJsonArray("unpaidManaParts");
            assertTrue(parts.asList().stream().anyMatch(part -> text(part.getAsJsonObject(), "symbol").equals("{1}")),
                    "The real payment asks for the same one generic mana");
            assertTrue(parts.asList().stream().anyMatch(part -> text(part.getAsJsonObject(), "symbol").equals("{G}")
                    && part.getAsJsonObject().get("count").getAsInt() == 2));
        }
    }

    private static Input main(RulesScenario game) throws Exception {
        return game.until(input -> input.seat() == 0 && text(input.prompt(), "inputType").equals("InputPassPriority")
                && text(input.state(), "phaseKey").equals("MAIN1"));
    }
    private static JsonObject query(RulesScenario game, Input input, String zoneName, String name) {
        var source = zone(viewer(input.state()), zoneName).getAsJsonArray("cards").asList().stream()
                .map(value -> value.getAsJsonObject()).filter(value -> text(value, "name").equals(name)).findFirst().orElseThrow();
        return JSON.toJsonTree(game.session(0).sourceActions(request(input, Map.of("key", text(source, "key"))))).getAsJsonObject();
    }
    private static Map<String, ?> command(JsonObject catalog) {
        return Map.of("action", "useSourceAction", "key", text(catalog, "sourceCardKey"),
                "actionId", text(catalog.getAsJsonArray("actions").get(0).getAsJsonObject(), "id"));
    }
}
