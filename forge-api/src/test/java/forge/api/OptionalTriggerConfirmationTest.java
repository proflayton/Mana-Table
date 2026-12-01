package forge.api;

import com.google.gson.GsonBuilder;
import com.google.gson.JsonObject;
import forge.game.card.CounterEnumType;
import forge.game.zone.ZoneType;
import org.testng.annotations.Test;

import java.nio.file.Files;
import java.util.List;
import java.util.Map;

import static forge.api.RulesScenario.*;
import static org.testng.Assert.*;

public class OptionalTriggerConfirmationTest {
    private static final com.google.gson.Gson JSON = new GsonBuilder().serializeNulls().create();

    @Test(timeOut = 120000)
    public void graftCarriesItsActualOptionalTriggerPurposeAndDecliningPreservesTheCounter() throws Exception {
        for (boolean accept : new boolean[] { false, true }) {
            int landSeat = accept ? 0 : 1;
            try (var game = RulesScenario.automated("optional-graft-" + accept,
                    Map.of(landSeat, List.of("Llanowar Reborn")), "Memnite", "Rhys the Redeemed", true)) {
                RulesScenario.Input main;
                while (true) {
                    main = game.until(input -> text(input.state(), "phaseKey").equals("PREGAME")
                            && input.prompt().has("ordered") && input.prompt().get("ordered").getAsBoolean()
                            || input.seat() == 0 && text(input.prompt(), "inputType").equals("InputPassPriority")
                            && text(input.state(), "phaseKey").equals("MAIN1")
                            && input.state().get("activePlayerId").equals(input.state().get("viewerId")));
                    if (!text(main.state(), "phaseKey").equals("PREGAME")) break;
                    assertTrue(game.answer(main, Map.of("choices", main.prompt().getAsJsonArray("choices").asList().stream()
                            .map(value -> value.getAsJsonObject().get("index").getAsInt()).toList())));
                }
                var source = zone(viewer(main.state()), "Hand").getAsJsonArray("cards").get(0).getAsJsonObject();
                var ordinary = observation(game, 0);
                assertFalse(ordinary.getAsJsonObject("semantics").has("optionalTrigger"));
                var catalog = JSON.toJsonTree(game.session(0).sourceActions(request(main,
                        Map.of("key", text(source, "key"))))).getAsJsonObject();
                var cast = catalog.getAsJsonArray("actions").asList().stream().map(value -> value.getAsJsonObject())
                        .filter(value -> text(value, "kind").equals("cast")).findFirst().orElseThrow();
                assertTrue(game.answer(main, Map.of("action", "useSourceAction", "key", text(source, "key"),
                        "actionId", text(cast, "id"))));
                var confirmation = game.until(input -> input.seat() == landSeat
                        && text(input.prompt(), "inputType").equals("InputConfirm"));
                var offered = observation(game, landSeat);
                var semantics = offered.getAsJsonObject("semantics");
                assertTrue(semantics.get("optionalTrigger").getAsBoolean());
                assertFalse(semantics.get("selectionIsCost").getAsBoolean());
                assertEquals(text(semantics, "intent"), "Unknown", "Counter transfer valuation remains unmodeled");
                Files.writeString(game.evidence.resolve("optional-trigger-observation.json"), JSON.toJson(offered));
                assertTrue(game.answer(confirmation, Map.of("action", accept ? "ok" : "cancel")));
                var resolved = game.until(input -> text(input.prompt(), "inputType").equals("InputPassPriority")
                        && input.state().getAsJsonArray("stack").isEmpty()
                        && contains(input.state(), "Memnite"));
                var creature = face(resolved.state(), "Memnite");
                assertEquals(creature.get("power").getAsInt(), accept ? 2 : 1,
                        "Declining a graft gift preserves the opposing creature's printed power");
                int remaining = HeadlessPlatform.query(game.table, () -> game.table.game.getPlayers().get(landSeat)
                        .getCardsIn(ZoneType.Battlefield).stream().filter(card -> card.getName().equals("Llanowar Reborn"))
                        .findFirst().orElseThrow().getCounters(CounterEnumType.P1P1));
                assertEquals(remaining, accept ? 0 : 1, "Declining preserves the graft source's counter");
            }
        }
    }

    private static JsonObject observation(RulesScenario game, int seat) {
        return HeadlessPlatform.query(game.table, () -> JSON.toJsonTree(game.session(seat).automatedObservation()).getAsJsonObject());
    }

    private static boolean contains(JsonObject state, String name) {
        return state.getAsJsonArray("players").asList().stream().map(value -> value.getAsJsonObject())
                .flatMap(player -> zone(player, "Battlefield").getAsJsonArray("cards").asList().stream())
                .anyMatch(value -> text(value.getAsJsonObject(), "name").equals(name));
    }

    private static JsonObject face(JsonObject state, String name) {
        return state.getAsJsonArray("players").asList().stream().map(value -> value.getAsJsonObject())
                .flatMap(player -> zone(player, "Battlefield").getAsJsonArray("cards").asList().stream())
                .map(value -> value.getAsJsonObject()).filter(card -> text(card, "name").equals(name)).findFirst().orElseThrow();
    }
}
