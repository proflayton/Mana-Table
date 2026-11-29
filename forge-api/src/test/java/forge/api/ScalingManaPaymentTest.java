package forge.api;

import com.google.common.eventbus.Subscribe;
import forge.StaticData;
import forge.ai.ComputerUtilMana;
import forge.card.MagicColor;
import forge.deck.Deck;
import forge.game.ability.AbilityFactory;
import forge.game.card.Card;
import forge.game.card.CardCollection;
import forge.game.card.CounterEnumType;
import forge.game.event.GameEventCardTapped;
import forge.game.mana.ManaCostBeingPaid;
import forge.game.mana.ManaSourceFacts;
import forge.game.player.Player;
import forge.game.spellability.SpellAbility;
import forge.game.zone.ZoneType;
import forge.gamemodes.match.input.InputPayMana;
import forge.player.PlayerControllerHuman;
import forge.util.MyRandom;
import org.testng.annotations.DataProvider;
import org.testng.annotations.Test;

import java.nio.file.Files;
import java.nio.file.Path;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicReference;
import java.util.concurrent.atomic.AtomicInteger;

import static org.testng.Assert.*;

/** Real producers and the human payment input, rather than a sort-only policy fixture. */
public class ScalingManaPaymentTest {
    @DataProvider public Object[][] filterPayments() {
        return new Object[][] {
            {"prairie-gw", "G W", List.of("Sungrass Prairie", "Forest"), 2, 0},
            {"prairie-generic", "2", List.of("Sungrass Prairie", "Forest"), 2, 0},
            {"prairie-mixed", "1 G W", List.of("Sungrass Prairie", "Forest", "Plains"), 3, 0},
            {"prairie-double-white", "W W", List.of("Sungrass Prairie", "Forest", "Plains"), 3, 1},
            {"prairie-double-green", "G G", List.of("Sungrass Prairie", "Forest", "Plains"), 3, 1},
            {"prairie-chain", "G W W", List.of("Sungrass Prairie", "Sungrass Prairie", "Forest"), 3, 0},
            {"prairie-chain-green", "G G W", List.of("Sungrass Prairie", "Sungrass Prairie", "Forest"), 3, 0},
            {"prairie-chain-colorless-seed", "G W W", List.of("Sungrass Prairie", "Sungrass Prairie", "Sol Ring"), 3, 1},
            {"prairie-chain-keeps-colorless", "C G W W", List.of("Sungrass Prairie", "Sungrass Prairie", "Forest", "Wastes"), 4, 0},
            {"prairie-large-board", "G W W", java.util.stream.Stream.concat(List.of("Sungrass Prairie", "Sungrass Prairie").stream(),
                java.util.Collections.nCopies(24, "Forest").stream()).toList(), 3, 0},
            {"mixed-filter-chain", "U W W", List.of("Sungrass Prairie", "Skycloud Expanse", "Forest"), 3, 0},
            {"three-filter-chain", "R G W W", List.of("Sungrass Prairie", "Sungrass Prairie", "Mossfire Valley", "Forest"), 4, 0},
            {"signet-chain", "G W W", List.of("Selesnya Signet", "Selesnya Signet", "Forest"), 3, 0},
            {"prairie-colorless-seed", "G W", List.of("Sungrass Prairie", "Sol Ring"), 2, 1},
            {"prairie-colored-reserve", "2 G", List.of("Sungrass Prairie", "Forest", "Wastes"), 3, 0}
        };
    }

    @Test(timeOut = 30000)
    public void unseededFilterCycleIsNotFreeMana() throws Exception {
        try (var fixture = new Fixture()) {
            var first = fixture.add("Sungrass Prairie", ZoneType.Battlefield);
            var second = fixture.add("Selesnya Signet", ZoneType.Battlefield);
            var payment = fixture.payment("G W");
            fixture.inState(() -> {
                assertNull(payment.preview(), "Two filters without seed mana cannot bootstrap one another");
                assertFalse(first.isTapped()); assertFalse(second.isTapped());
                assertEquals(fixture.actor().getManaPool().totalMana(), 0);
                return null;
            });
        }
    }

    @Test(timeOut = 30000)
    public void floatedSeedCanFundTheSameFilterChain() throws Exception {
        try (var fixture = new Fixture()) {
            var first = fixture.add("Sungrass Prairie", ZoneType.Battlefield);
            var second = fixture.add("Sungrass Prairie", ZoneType.Battlefield);
            var forest = fixture.add("Forest", ZoneType.Battlefield);
            fixture.floatSource(forest);
            var payment = fixture.payment("G W W");
            fixture.inState(() -> { assertNotNull(payment.preview()); assertEquals(fixture.actor().getManaPool().totalMana(), 1); return null; });
            fixture.auto(payment);
            fixture.inState(() -> {
                assertTrue(payment.getRemainingManaCost().isPaid());
                assertTrue(first.isTapped() && second.isTapped()); assertEquals(fixture.actor().getManaPool().totalMana(), 0);
                return null;
            });
        }
    }

    @Test(timeOut = 30000)
    public void explicitPoolAllocationsValidateTheWholeBillBeforeSpending() throws Exception {
        try (var fixture = new Fixture()) {
            fixture.floatSource(fixture.add("Forest", ZoneType.Battlefield));
            var payment = fixture.payment("2");
            fixture.inState(() -> {
                var ability = payment.ability();
                var part = ability.getPayCosts().getCostMana();
                var unit = fixture.actor().getManaPool().iterator().next();
                assertFalse(part.payAsDecided(fixture.actor(), forge.game.cost.PaymentDecision.mana(List.of(unit)), ability, false),
                    "A partial allocation cannot drain the pool and then discover a shortfall");
                assertFalse(part.payAsDecided(fixture.actor(), forge.game.cost.PaymentDecision.mana(List.of(unit, unit)), ability, false),
                    "One floating unit cannot pay twice");
                assertEquals(fixture.actor().getManaPool().totalMana(), 1);
                assertTrue(ability.getPayingMana().isEmpty());
                return null;
            });
        }
    }

    @Test(dataProvider = "filterPayments", timeOut = 30000)
    public void filterPreviewAndActualHumanAutoAgree(String name, String bill, List<String> names, int tapped, int floating) throws Exception {
        try (var fixture = new Fixture()) {
            var sources = names.stream().map(card -> fixture.add(card, ZoneType.Battlefield)).toList();
            var payment = fixture.payment(bill);
            fixture.inState(() -> {
                assertNotNull(payment.preview(), "Legal filter payment must be offered: " + name);
                assertTrue(sources.stream().noneMatch(Card::isTapped), "Preview must not tap seed mana or filters");
                assertEquals(fixture.actor().getManaPool().totalMana(), 0, "Preview must not alter the pool");
                return null;
            });
            fixture.auto(payment);
            fixture.inState(() -> {
                assertTrue(payment.getRemainingManaCost().isPaid(), "Auto must execute the advertised filter payment: " + name);
                assertEquals(sources.stream().filter(Card::isTapped).count(), (long)tapped, name);
                assertEquals(fixture.actor().getManaPool().totalMana(), floating, name);
                return null;
            });
        }
    }

    @Test(timeOut = 30000)
    public void sharedSourceFactsNeverEvaluateRandomAmountsOrMutateTheResource() throws Exception {
        try (var fixture = new Fixture()) {
            var elevator = fixture.elevator(32);
            fixture.inState(() -> {
                var scaled = elevator.getManaAbilities().stream().filter(ability -> ability.getManaPart().isAnyMana()).findFirst().orElseThrow();
                var random = AbilityFactory.getAbility("AB$ Mana | Cost$ T | Produced$ Any | Amount$ X", elevator);
                random.setActivatingPlayer(fixture.actor()); random.setSVar("X", "Count$Random.1.40");
                var fixed = AbilityFactory.getAbility("AB$ Mana | Cost$ T | Produced$ R R | Amount$ 2 | Each$ 99", elevator);
                fixed.setActivatingPlayer(fixture.actor());
                boolean undoable = scaled.isUndoable();
                var rngCalls = new AtomicInteger();
                Runnable previous = MyRandom.exchangeUseObserver(rngCalls::incrementAndGet);
                try {
                    assertNull(ManaSourceFacts.currentAmount(random), "Unknown amounts are not executed to guess a ranking");
                    assertNull(ManaSourceFacts.comparableTapOutput(random));
                    assertEquals(ManaSourceFacts.currentAmount(scaled), Integer.valueOf(32));
                    assertEquals(ManaSourceFacts.comparableTapOutput(scaled), Integer.valueOf(32));
                    assertEquals(ManaSourceFacts.comparableTapOutput(fixed), Integer.valueOf(4),
                            "Each applies to Combo in the resolver, not to fixed output");
                    elevator.setCounters(CounterEnumType.CHARGE, 33);
                    assertEquals(ManaSourceFacts.currentAmount(scaled), Integer.valueOf(33), "A later read uses current counters");
                    elevator.setCounters(CounterEnumType.CHARGE, 32);
                } finally { MyRandom.exchangeUseObserver(previous); }
                assertEquals(rngCalls.get(), 0, "Quantity reads do not advance game randomness");
                assertEquals(scaled.isUndoable(), undoable, "A read cannot change the ability's execution properties");
                assertEquals(elevator.getCounters(CounterEnumType.CHARGE), 32);
                assertFalse(elevator.isTapped()); assertEquals(fixture.events.taps(elevator), 0);
                assertEquals(fixture.actor().getManaPool().totalMana(), 0);
                return null;
            });
        }
    }

    @DataProvider public Object[][] elevatorBills() {
        return new Object[][] {
                {32, "3", 32, -1},
                {32, "8", 32, -1},
                {19, "3", 3, (int) MagicColor.COLORLESS},
                {20, "3", 20, -1},
                {32, "2 U", 32, (int) MagicColor.BLUE},
                {32, "2 C", 3, (int) MagicColor.COLORLESS}
        };
    }

    @Test(dataProvider = "elevatorBills", timeOut = 30000)
    public void ordinaryAutoUsesTheUnlockedYieldButPreservesExplicitColorlessRequirements(
            int counters, String bill, int expectedProduced, int expectedColor) throws Exception {
        try (var fixture = new Fixture()) {
            var elevator = fixture.elevator(counters);
            var payment = fixture.payment(bill);
            fixture.preview(payment, elevator);
            fixture.auto(payment);
            fixture.assertPaid(payment, elevator, counters, expectedProduced, expectedColor);
            assertEquals(fixture.events.receipts.stream().filter(receipt -> receipt.kind().equals("produced")).findFirst().orElseThrow().origin(), "auto");
        }
    }

    @Test(timeOut = 30000)
    public void aSingleColorBurstPaysItsColorAndGenericWhileAnotherSourcePaysTheOtherColor() throws Exception {
        try (var fixture = new Fixture()) {
            var elevator = fixture.elevator(32);
            var swamp = fixture.add("Swamp", ZoneType.Battlefield);
            var payment = fixture.payment("5 U B");
            fixture.preview(payment, elevator);
            fixture.auto(payment);
            fixture.inState(() -> {
                assertTrue(payment.getRemainingManaCost().isPaid());
                assertTrue(elevator.isTapped()); assertTrue(swamp.isTapped());
                assertEquals(fixture.actor().getManaPool().totalMana(), 26);
                assertEquals(fixture.actor().getManaPool().getAmountOfColor(MagicColor.BLUE), 26,
                        "The burst is one chosen color, not invented mixed-color output");
                assertEquals(elevator.getCounters(CounterEnumType.CHARGE), 32);
                assertEquals(fixture.events.taps(elevator), 1); assertEquals(fixture.events.taps(swamp), 1);
                return null;
            });
        }
    }

    @Test(timeOut = 30000)
    public void anotherCounterProducerDoesNotDependOnElevatorNamesOrTheVariableBeingCalledX() throws Exception {
        try (var fixture = new Fixture()) {
            var cornucopia = fixture.add("Astral Cornucopia", ZoneType.Battlefield);
            fixture.inState(() -> {
                cornucopia.setCounters(CounterEnumType.CHARGE, 12);
                // A controlled granted alternative exposes the same physical
                // source conflict on a real, different counter-based producer.
                cornucopia.addSpellAbility(AbilityFactory.getAbility(
                        "AB$ Mana | Cost$ T | Produced$ C | Amount$ 1", cornucopia));
                return null;
            });
            var payment = fixture.payment("1");
            fixture.preview(payment, cornucopia);
            fixture.auto(payment);
            fixture.assertPaid(payment, cornucopia, 12, 12, -1);
        }
    }

    @Test(timeOut = 30000)
    public void moreOutputDoesNotMakeSacrificingTheProducerAnEquivalentTapCost() throws Exception {
        try (var fixture = new Fixture()) {
            var elevator = fixture.elevator(32);
            fixture.inState(() -> {
                elevator.addSpellAbility(AbilityFactory.getAbility(
                        "AB$ Mana | Cost$ T Sac<1/CARDNAME> | Produced$ Any | Amount$ 64", elevator));
                return null;
            });
            var payment = fixture.payment("3");
            fixture.preview(payment, elevator);
            fixture.auto(payment);
            fixture.assertPaid(payment, elevator, 32, 32, -1);
            assertTrue(elevator.isInZone(ZoneType.Battlefield),
                    "A higher yield cannot silently opt into a different destructive commitment");
        }
    }

    @Test(timeOut = 30000)
    public void sourceScopedOptionalAutoUsesTheSameBetterSmallBillRoute() throws Exception {
        try (var fixture = new Fixture()) {
            var elevator = fixture.elevator(32);
            var payment = fixture.payment("3");
            fixture.inState(() -> {
                var witness = OptionalManaPayment.witness(payment);
                assertNotNull(witness, "The exact current optional bill has a complete funding witness");
                payment.arm();
                assertTrue(witness.apply(payment));
                return null;
            });
            fixture.await(payment);
            fixture.assertPaid(payment, elevator, 32, 32, -1);
        }
    }

    @Test(timeOut = 30000)
    public void anExplicitManualThreeColorlessChoiceRemainsThePlayersChoice() throws Exception {
        try (var fixture = new Fixture()) {
            var elevator = fixture.elevator(32);
            var payment = fixture.payment("3");
            fixture.inState(() -> {
                var colorless = elevator.getManaAbilities().stream()
                        .filter(ability -> ability.getManaPart().getOrigProduced().equals("C"))
                        .findFirst().orElseThrow();
                colorless.setActivatingPlayer(fixture.actor());
                payment.arm();
                assertTrue(payment.selectAbility(colorless, Map.of()));
                return null;
            });
            fixture.await(payment);
            fixture.assertPaid(payment, elevator, 32, 3, (int) MagicColor.COLORLESS);
            assertEquals(fixture.events.receipts.stream().filter(receipt -> receipt.kind().equals("produced")).findFirst().orElseThrow().origin(), "manual");
        }
    }

    public static final class TapEvents {
        private final Map<Integer, Integer> counts = new HashMap<>();
        final java.util.List<forge.game.event.ManaPaymentReceipt> receipts = new java.util.ArrayList<>();
        @Subscribe public void receipt(forge.game.event.ManaPaymentReceipt receipt) { receipts.add(receipt); }
        @Subscribe public void event(GameEventCardTapped event) {
            if (event.tapped()) counts.merge(event.card().getId(), 1, Integer::sum);
        }
        int taps(Card card) { return counts.getOrDefault(card.getId(), 0); }
    }

    private static final class Fixture implements AutoCloseable {
        final MatchTable table;
        final PlayerControllerHuman controller;
        final TapEvents events = new TapEvents();

        Fixture() throws Exception {
            var resources = Path.of("../forge-gui/res");
            if (StaticData.instance() == null) EngineResources.load(resources);
            table = new MatchTable("Constructed", List.of(MatchTable.human(new Deck(), "Constructed", "Payer"),
                    MatchTable.human(new Deck(), "Constructed", "Other")), resources, Files.createTempDirectory("scaling-mana"));
            HeadlessPlatform.activate(table);
            controller = (PlayerControllerHuman) actor().getController();
            table.game.subscribeToEvents(events);
        }
        Player actor() { return table.game.getRegisteredPlayers().get(0); }
        <T> T inState(java.util.concurrent.Callable<T> action) { return HeadlessPlatform.query(table, action); }
        Card add(String name, ZoneType zone) {
            return inState(() -> {
                var card = Card.fromPaperCard(StaticData.instance().getCommonCards().getCard(name), actor());
                actor().getZone(zone).add(card); card.setSickness(false); return card;
            });
        }
        void floatSource(Card source) {
            inState(() -> {
                var ability = source.getManaAbilities().get(0); ability.setActivatingPlayer(actor());
                assertTrue(new forge.game.cost.CostPayment(ability.getPayCosts(), ability)
                    .payComputerCosts(new forge.ai.AiCostDecision(actor(), ability, false, true)));
                table.game.getStack().addAndUnfreeze(ability);
                return null;
            });
        }
        Card elevator(int counters) {
            var source = add("The Eternity Elevator", ZoneType.Battlefield);
            return inState(() -> {
                source.setCounters(CounterEnumType.CHARGE, counters);
                table.game.getAction().checkStaticAbilities(false);
                source.setSickness(false);
                for (var ability : source.getManaAbilities()) ability.setActivatingPlayer(actor());
                assertEquals(source.getManaAbilities().stream().anyMatch(ability -> ability.getManaPart().isAnyMana()), counters >= 20,
                        "The actual station static grants its second mana ability only after the threshold");
                return source;
            });
        }
        Probe payment(String cost) {
            var host = add("Spellbook", ZoneType.Hand);
            return inState(() -> {
                var ability = AbilityFactory.getAbility("AB$ Draw | Cost$ " + cost + " | NumCards$ 1", host);
                ability.setActivatingPlayer(actor());
                return new Probe(controller, ability, actor());
            });
        }
        void preview(Probe payment, Card source) {
            inState(() -> {
                var sources = payment.preview();
                assertNotNull(sources, "Auto preview must recognize the same legal funding that execution will use");
                assertTrue(sources.contains(source));
                assertFalse(source.isTapped(), "Preview cannot tap the real resource");
                assertEquals(actor().getManaPool().totalMana(), 0, "Preview cannot leave floating mana");
                assertEquals(events.taps(source), 0, "Preview cannot emit a tap event");
                return null;
            });
        }
        void auto(Probe payment) throws Exception {
            inState(() -> { payment.arm(); payment.selectButtonOK(); return null; });
            await(payment);
        }
        void await(Probe payment) throws Exception {
            assertTrue(payment.completed.await(5, TimeUnit.SECONDS), "The ordinary current payment gesture must finish its rules task");
            if (payment.failure.get() != null) throw new AssertionError("Payment task failed", payment.failure.get());
            inState(() -> { assertSame(actor().getController(), controller, "Auto restores the human controller"); return null; });
        }
        void assertPaid(Probe payment, Card source, int counters, int produced, int expectedColor) {
            inState(() -> {
                assertTrue(payment.getRemainingManaCost().isPaid(), "The actual input bill must be paid");
                int spent = payment.getOriginalManaCost().getConvertedManaCost();
                assertEquals(actor().getManaPool().totalMana(), produced - spent,
                        "One tap must leave the larger route's unused mana instead of discarding that route");
                if (expectedColor >= 0)
                    assertEquals(actor().getManaPool().getAmountOfColor((byte) expectedColor), produced - spent);
                else assertEquals(actor().getManaPool().getAmountOfColor(MagicColor.COLORLESS), 0,
                        "Any one color is colored mana, not invented colorless mana");
                assertTrue(source.isTapped());
                assertEquals(source.getCounters(CounterEnumType.CHARGE), counters, "Producing mana does not spend charge counters");
                assertEquals(events.taps(source), 1, "The source is tapped exactly once");
                assertEquals(payment.doneCalls, 1, "The current payment completes exactly once");
                var production = events.receipts.stream().filter(receipt -> receipt.kind().equals("produced")
                        && receipt.source() != null && receipt.source().getId() == source.getId()).findFirst().orElseThrow();
                assertEquals(production.produced().values().stream().mapToInt(Integer::intValue).sum(), produced,
                        "The receipt copies actual production, including the selected alternate mode");
                assertEquals(production.sourceCounters().get(CounterEnumType.CHARGE.getName()), Integer.valueOf(counters));
                assertEquals(events.receipts.stream().filter(receipt -> receipt.kind().equals("spent"))
                        .mapToInt(receipt -> receipt.spent().values().stream().mapToInt(Integer::intValue).sum()).sum(), spent);
                var terminal = events.receipts.stream().filter(receipt -> receipt.kind().equals("completed")).findFirst().orElseThrow();
                assertTrue(terminal.billAfter().isEmpty());
                assertEquals(terminal.poolAfter().values().stream().mapToInt(Integer::intValue).sum(), produced - spent);
                return null;
            });
        }
        @Override public void close() {
            table.game.unsubscribeFromEvents(events); table.close();
        }
    }

    private static final class Probe extends InputPayMana {
        final CountDownLatch completed = new CountDownLatch(1);
        final AtomicReference<Throwable> failure = new AtomicReference<>();
        boolean armed;
        int doneCalls;
        Probe(PlayerControllerHuman controller, SpellAbility ability, Player player) {
            super(controller, ability, player, false);
            manaCost = new ManaCostBeingPaid(ability.getPayCosts().getCostMana().getMana());
            captureOriginalManaCost();
        }
        void arm() { armed = true; }
        SpellAbility ability() { return saPaidFor; }
        CardCollection preview() {
            var result = new AtomicReference<CardCollection>();
            runAsAi(() -> result.set(ComputerUtilMana.getManaSourcesToPayCost(
                    getRemainingManaCost(), saPaidFor, player, effect)));
            return result.get();
        }
        @Override protected void onStateChanged() {
            try { super.onStateChanged(); }
            catch (RuntimeException | Error error) { failure.set(error); throw error; }
            finally { if (armed) completed.countDown(); }
        }
        @Override protected void done() { doneCalls++; }
        @Override protected String getMessage() { return ""; }
    }
}
