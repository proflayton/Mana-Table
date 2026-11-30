package forge.api;

import com.google.gson.Gson;
import org.testng.annotations.Test;
import java.util.*;
import static forge.api.RulesScenario.*;
import static org.testng.Assert.*;

/** The reported X=28 journey, with actual casts, tokens, triggers and priority. */
public class SpringleafTributeBatchTest {
    private static final Gson JSON = new Gson();

    @Test(groups = "canonical-interaction", timeOut = 180000)
    public void oneFiniteGrantPerSeatResolvesAllTwentyEightTributeTriggers() throws Exception {
        var battlefield = new ArrayList<>(List.of("Tribute to the World Tree"));
        battlefield.addAll(Collections.nCopies(30, "Forest"));
        try (var game = new RulesScenario("springleaf-tribute-28", Map.of(0, battlefield),
                "Springleaf Parade", "Rhys the Redeemed")) {
            var main = ready(game, input -> input.seat() == 0 && priority(input)
                    && text(input.state(), "phaseKey").equals("MAIN1"));
            var source = zone(viewer(main.state()), "Hand").getAsJsonArray("cards").asList().stream()
                    .map(value -> value.getAsJsonObject()).filter(card -> text(card, "name").equals("Springleaf Parade")).findFirst().orElseThrow();
            var catalog = JSON.toJsonTree(game.session(0).sourceActions(request(main, Map.of("key", text(source, "key"))))).getAsJsonObject();
            var cast = catalog.getAsJsonArray("actions").get(0).getAsJsonObject();
            assertTrue(game.answer(main, Map.of("action", "useSourceAction", "key", text(source, "key"), "actionId", text(cast, "id"))));
            var number = ready(game, input -> input.seat() == 0 && text(input.prompt(), "kind").equals("number"));
            assertTrue(game.answer(number, Map.of("action", "number", "value", 28)));
            var payment = ready(game, input -> input.seat() == 0 && text(input.prompt(), "inputType").startsWith("InputPayMana"));
            assertTrue(game.answer(payment, Map.of("action", "ok")));

            var seats = new HashSet<Integer>();
            Set<String> members = null;
            for (int seat = 0; seat < 4; seat++) {
                var input = ready(game, next -> priority(next) && next.state().getAsJsonArray("stack").size() == 28);
                assertTrue(seats.add(input.seat()));
                var stack = input.state().getAsJsonArray("stack").asList().stream().map(value -> value.getAsJsonObject()).toList();
                assertTrue(stack.stream().allMatch(item -> text(item, "name").equals("Tribute to the World Tree")));
                assertTrue(stack.stream().allMatch(item -> item.has("repetition") && !item.get("repetition").isJsonNull()),
                        "Every Tribute branch occurrence exposes its complete structural repetition program");
                assertEquals(stack.stream().map(item -> text(item.getAsJsonObject("repetition"), "groupKey")).distinct().count(), 1L);
                var ids = stack.stream().map(item -> text(item, "executionId")).toList();
                if (members == null) members = new HashSet<>(ids); else assertEquals(new HashSet<>(ids), members);
                assertTrue(game.answer(input, Map.of("action", "grantFiniteStackYield", "grantId", "tribute-seat-" + input.seat(),
                        "executionIds", ids, "stackActionVersion", input.state().get("stackActionVersion").getAsLong(),
                        "resolutionChoiceVersion", input.state().get("resolutionChoiceVersion").getAsLong())));
            }
            // No more driver priority answers: all actual handoffs are owned by
            // the four independent finite grants, never a synthetic rules batch.
            long deadline = System.nanoTime() + 30_000_000_000L;
            while (System.nanoTime() < deadline && java.util.stream.IntStream.range(0, 4).anyMatch(seat ->
                    !text(game.state(seat).getAsJsonObject("finiteStackYield"), "status").equals("Completed"))) Thread.sleep(5);
            for (int seat = 0; seat < 4; seat++) {
                var state = game.state(seat);
                var grant = state.getAsJsonObject("finiteStackYield");
                assertEquals(text(grant, "status"), "Completed", grant.toString());
                assertEquals(grant.get("automaticPasses").getAsInt(), 28);
                assertTrue(grant.getAsJsonArray("remainingExecutionIds").isEmpty());
            }
            var settled = game.state(0);
            var tokens = zone(viewer(settled), "Battlefield").getAsJsonArray("cards").asList().stream().map(value -> value.getAsJsonObject())
                    .filter(card -> text(card, "name").contains("Shapeshifter")).toList();
            assertEquals(tokens.size(), 28);
            assertTrue(tokens.stream().allMatch(card -> card.getAsJsonObject("counters").get("+1/+1").getAsInt() == 2),
                    "All28 distinct rules effects put their two actual counters on their own 1/1 token");
            assertTrue(settled.getAsJsonArray("stack").isEmpty());
            assertEquals(text(settled, "phaseKey"), "MAIN1", "Completing this queue must not pass the rest of the turn");
        }
    }

    private static boolean priority(Input input) { return text(input.prompt(), "inputType").equals("InputPassPriority"); }
    private static Input ready(RulesScenario game, java.util.function.Predicate<Input> stop) throws Exception {
        while (true) {
            var input = game.until(next -> stop.test(next) || next.prompt().has("ordered") && next.prompt().get("ordered").getAsBoolean());
            if (stop.test(input)) return input;
            assertTrue(game.answer(input, Map.of("choices", java.util.stream.IntStream.range(0,
                    input.prompt().getAsJsonArray("choices").size()).boxed().toList())));
        }
    }
}
