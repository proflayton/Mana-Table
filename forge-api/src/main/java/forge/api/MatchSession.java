package forge.api;

import com.google.gson.JsonObject;
import com.google.common.eventbus.Subscribe;
import forge.StaticData;
import forge.card.MagicColor;
import forge.card.CardStateName;
import forge.card.mana.ManaAtom;
import forge.deck.Deck;
import forge.game.*;
import forge.game.ability.ApiType;
import forge.game.event.GameEventTurnPhase;
import forge.game.event.GameEvent;
import forge.game.event.GameEventManaPool;
import forge.game.event.GameEventCardTapped;
import forge.game.event.GameEventCardPhased;
import forge.game.event.GameEventCardAttachment;
import forge.game.event.GameEventCardChangeZone;
import forge.game.event.GameEventCardDrawn;
import forge.game.event.GameEventPlayerCounters;
import forge.game.event.GameEventSpeedChanged;
import forge.game.event.GameEventDayTimeChanged;
import forge.game.event.GameEventCardStatsChanged;
import forge.game.event.GameEventPlayerStatsChanged;
import forge.game.event.GameEventSnapshotRestored;
import forge.game.card.CardView;
import forge.game.card.Card;
import forge.game.card.CounterType;
import forge.game.combat.BlockRemovalRepair;
import forge.game.combat.CombatInputState;
import forge.game.mana.ManaCostBeingPaid;
import forge.game.player.*;
import forge.game.spellability.SpellAbilityView;
import forge.game.spellability.SpellAbility;
import forge.game.spellability.StackItemView;
import forge.game.zone.ZoneType;
import forge.gamemodes.match.input.*;
import forge.gui.control.PlaybackSpeed;
import forge.gui.interfaces.IGuiGame;
import forge.item.PaperCard;
import forge.player.PlayerControllerHuman;
import forge.player.HumanCostDecision;
import forge.player.PlayerZoneUpdates;
import forge.util.FSerializableFunction;

import java.lang.reflect.InvocationHandler;
import java.lang.reflect.Proxy;
import java.nio.file.Path;
import java.util.*;
import java.util.concurrent.*;
import java.util.concurrent.atomic.AtomicLong;
import java.util.function.BooleanSupplier;

/** One seat in an authoritative match, independent of its connection. Mutable engine objects never leave this adapter. */
public final class MatchSession implements ManaTableSession, MatchEndpoint {
    private static final forge.util.ITriggerEvent CARD_CLICK = new forge.util.ITriggerEvent() {
        public int getButton() { return 1; }
        public int getX() { return 0; }
        public int getY() { return 0; }
    };
    private final String id;
    private final MatchTable table;
    private final Game game;
    private final String format;
    private final PlayerControllerHuman human;
    private final PlayerView viewer;
    private final MatchActivity activity;
    private final MatchExecutions executions;
    private final MatchHistory history;
    private final QuietYieldBaseline quietYield = new QuietYieldBaseline();
    private final PlayAccessProjection playAccess = new PlayAccessProjection();
    private final CombatCardIds combatIds;
    private final IGuiGame gui;
    private final Object gate;
    private final Set<CardView> selectable = new HashSet<>();
    private final Set<CardView> actionable = new HashSet<>();
    private final Set<GameEntityView> highlighted = new HashSet<>();
    private final List<String> notices = new ArrayList<>();
    private volatile Map<String, Object> latest;
    private volatile Pending pending;
    private boolean inputActionQueued;
    private final AtomicLong sourceActionVersion = new AtomicLong();
    private record PriorityResponseAttempt(InputPassPriority input, long sequence, long sourceVersion, long activity) { }
    private PriorityResponseAttempt priorityResponseAttempt;
    private final SourceReadFailureCapture sourceReadFailure = new SourceReadFailureCapture();
    private long publishedSourceActionVersion = -1;
    private Pending decisionRefreshQueued;
    private Object progressWaitEpisode;
    private long progressWaitGeneration;

    /** Public wait ownership only. Options, action keys and decision IDs stay
     * in their private audience; a wait generation never authorizes a reply. */
    Map<String, Object> progressWait() {
        Pending owner = pending;
        Input input = human.getInputQueue().getInput();
        Object episode = null;
        boolean waiting = false;
        if (!closed && error == null && !conceded && !viewer.getHasLost()) {
            if (owner != null && !owner.kind.equals("input") && !owner.response.isDone()) { episode = owner; waiting = true; }
            else if (input instanceof InputBase base && !(input instanceof InputLockUI)
                    && base.isAwaitingInput() && input == human.getInputProxy().getInput()) {
                episode = input; waiting = !inputActionQueued && inputOwnerCurrent(input);
            }
        }
        if (episode != progressWaitEpisode) { progressWaitEpisode = episode; progressWaitGeneration++; }
        if (episode == null || !waiting) return null;
        boolean published = owner != null && (episode == owner || owner.input == input)
                && owner.publishedDecision != null && latest.get("prompt") != null
                && sourceActionVersion.get() == publishedSourceActionVersion;
        return map("playerId", viewer.getId(), "generation", progressWaitGeneration, "published", published);
    }
    private final Map<Input, String> inputEpisodes = new WeakHashMap<>();
    private Input inspectionInput;
    private long inspectionSourceVersion = -1;
    private MatchPresence.Context inspectionContext;
    private Set<MatchPresence.Subject> inspectionSubjects = Set.of();
    private long inspectionSubjectsBoardRevision = -1;
    private Set<MatchChoices.Reference> choiceReferences = Set.of();
    private MatchChoices.Domain choiceDomain;
    private Input choicePublishedInput, choiceContextInput;
    private MatchChoices.Context choiceContext;
    private final Map<Object, Boolean> resolutionEpisodes = new WeakHashMap<>();
    private final Map<Object, DeclineLineage> declineEpisodes = new WeakHashMap<>();
    private record DeclineLineage(String id, String previousId) { }
    private long resolutionChoiceVersion;
    private String lastDeclineOfferId = "";
    private final FiniteStackYield finiteStackYield = new FiniteStackYield();
    private final PriorityContinuation priorityContinuation = new PriorityContinuation();
    private final PriorityObservation priorityObservation = new PriorityObservation();
    private record ObservationPublication(long board, long activity, long executions, long readSignature) { }
    private ObservationPublication stagedObservation;
    private final CombatChoiceScope combatChoices = new CombatChoiceScope();
    private Input combatRefreshQueued;
    private volatile boolean closed;
    private volatile String error;
    private long revision;
    private String message = "Preparing the match…", ok = "Continue", cancel = "Cancel";
    private boolean okEnabled, cancelEnabled;
    private Input displayedInput;
    private CardView promptSource;
    private boolean conceded;
    private boolean concessionTimedOut;
    private Pending concedingInput;
    private final CompletableFuture<Void> concessionCompletion = new CompletableFuture<>();
    private final List<java.util.function.Consumer<PlaytestFrame>> playtestObservers = new ArrayList<>();

    public record PlaytestFrame(String gameId, String status, String result, Map<String, Integer> observations) { }

    void observePlaytest(java.util.function.Consumer<PlaytestFrame> observer) {
        synchronized (gate) { playtestObservers.add(observer); observer.accept(playtestFrame()); }
    }

    private PlaytestFrame playtestFrame() {
        String status = error != null ? "error" : conceded ? "conceded" : game.isGameOver() ? "completed" : closed ? "interrupted" : "running";
        String result = error != null ? error : gameResult();
        if (result == null && conceded) result = "Conceded";
        return new PlaytestFrame(id, status, result, activity.observations());
    }

    private String gameResult() {
        return gameResult(MatchOutcomeProjection.of(table, error));
    }

    private String gameResult(MatchOutcomeProjection.Outcome outcome) {
        if (error != null) return null;
        if (outcome != null) return MatchOutcomeProjection.forViewer(outcome, viewer.getId());
        // Stopping a solo table after its human lost does not complete the AI
        // contest. Preserve that real individual loss for display/playtests,
        // without granting a win or publishing a global completion receipt.
        return game.isGameOver() && game.getOutcome() != null
                && game.getOutcome().getWinCondition() == GameEndReason.AllHumansLost
                && viewer.getHasLost() ? "Defeat" : null;
    }

    private void notifyPlaytest() {
        notifyPlaytest(() -> true);
    }

    private void notifyPlaytest(BooleanSupplier current) {
        if (current.getAsBoolean() && !playtestObservers.isEmpty()) {
            var frame = playtestFrame();
            for (var observer : playtestObservers) {
                if (!current.getAsBoolean()) return;
                observer.accept(frame);
            }
        }
    }

    /** Normal publication effects belong to the completed table, not a seat. */
    void completePublication(BooleanSupplier current) {
        notifyPlaytest(current);
        if (current.getAsBoolean() && !table.reconcilingProgress) queuePriorityContinuation();
    }

    /** The table calls this for every audience only after the entire immutable
     * cohort is current. A projected but aborted seat never certifies delivery. */
    void commitPublication(long boardRevision) {
        var staged = stagedObservation;
        if (staged == null || staged.board() != boardRevision || !Objects.equals(latest.get("boardRevision"), boardRevision))
            throw new IllegalStateException("Observation delivery requires the actual completed audience cohort");
        if (!priorityObservation.initialized() && !MatchTable.isAutomated(human.getPlayer())) {
            activity.beginDelivery(); executions.beginDelivery();
        }
        priorityObservation.published(staged.board(), staged.activity(), staged.executions(), staged.readSignature());
        stagedObservation = null;
    }

    /** One completed source query owns its copied domain and extra portraits. */
    private record SourceQueryValues(long version, Map<String, Object> domain, List<Map<String, Object>> additionalSources) {
        @SuppressWarnings("unchecked")
        SourceQueryValues {
            var facts = PublishedDecisionFacts.freeze(map("domain", domain, "additionalSources", additionalSources));
            domain = (Map<String, Object>) facts.get("domain");
            additionalSources = (List<Map<String, Object>>) facts.get("additionalSources");
        }
    }

    private record PriorityAvailabilityLease(InputPassPriority input, long inputSequence, long sourceVersion) { }

    /** Handles are one publication's response domain. A builder can retain
     * stable identities without exposing its unfinished selectable cards. */
    private static final class DecisionHandles {
        final Map<String, CardView> cards = new LinkedHashMap<>();
        final Map<Integer, String> cardKeys = new HashMap<>();
        final Set<String> blockPairs = new HashSet<>();
        final Set<String> attackPairs = new HashSet<>();
        int nextCardKey;
        DecisionHandles() { }
        DecisionHandles(DecisionHandles previous) {
            cardKeys.putAll(previous.cardKeys); nextCardKey = previous.nextCardKey;
        }
    }

    private record ViewOwner(long board, Pending prompt, long sourceVersion,
                             Map<String, Object> previousView, long reservedRevision,
                             DecisionHandles handles, int handleFrontier) { }
    record ViewPreparation(PreparedView view, boolean ownershipSuperseded) { }
    /** A whole-table capture may own these values only while its exact prior
     * view, input and rules source generation are still current. */
    final class PreparedView {
        private final ViewOwner owner;
        private final DecisionHandles handles;
        private final Map<String, Object> promptFacts, view;
        private final CurrentDecisionProjection.Capture decision;
        private final Set<MatchPresence.Subject> subjects;
        private final Set<MatchChoices.Reference> references;
        private final MatchChoices.Domain choice;
        private final ObservationPublication observation;
        PreparedView(ViewOwner owner, DecisionHandles handles, Map<String, Object> promptFacts,
                CurrentDecisionProjection.Capture decision, Set<MatchPresence.Subject> subjects,
                Set<MatchChoices.Reference> references, MatchChoices.Domain choice,
                ObservationPublication observation, Map<String, Object> view) {
            this.owner = owner; this.handles = handles; this.promptFacts = promptFacts; this.decision = decision;
            this.subjects = subjects; this.references = references; this.choice = choice;
            this.observation = observation; this.view = view;
        }
        boolean current() { return viewPublicationCurrent(owner); }
        boolean ownershipSuperseded() { return viewOwnershipSuperseded(owner); }
        void commit() { commitPreparedView(this); }
    }

    private static final class Pending {
        final String id = UUID.randomUUID().toString();
        final String kind;
        final Input input;
        DecisionHandles handles = new DecisionHandles();
        final Map<String, CardView> additionalCards = new LinkedHashMap<>();
        final Map<String, SourceActions.Catalog> sourceActions = new HashMap<>();
        final Set<String> poolManaColors = new HashSet<>();
        final List<java.util.function.Consumer<Map<String, Object>>> contextProjections = new ArrayList<>();
        List<?> offeredChoices;
        forge.game.player.LibraryAcquisitionOffer libraryAcquisitionOffer;
        boolean orderedChoices;
        SpellAbility announcedAbility;
        String executionId;
        Input colorPaymentOwner;
        InputSelectHandSizeDiscard.Offer handReductionOffer;
        CurrentDecisionProjection.Capture publishedDecision;
        String announcedSymbol = "";
        SourceQueryValues sourceQuery;
        long combatSequence = -1;
        final Set<Integer> players = new HashSet<>();
        final CompletableFuture<JsonObject> response = new CompletableFuture<>();
        Map<String, Object> prompt;
        int size, min, max;
        int amount;
        boolean atLeastOne, numeric, maySkip;
        boolean continuationQueued;
        List<Integer> limits = List.of();
        java.util.function.Consumer<List<Integer>> validateOrder;
        int defenderIndex = -1;
        List<Integer> lethal = List.of();
        Pending(String kind, Input input) { this.kind = kind; this.input = input; }
    }

    static MatchSession solo(Deck deck, String format, List<String> opponents, Path resources, Path profile) {
        return solo(deck, format, opponents, resources, profile, false);
    }
    static MatchSession solo(Deck deck, String format, List<String> opponents, Path resources, Path profile, boolean automated) {
        validateOpponents(format, opponents);
        boolean commander = format.equals("Commander");
        var assigned = new ArrayList<OpponentDeck>();
        for (String opponent : opponents) {
            var preset = commander && opponent.startsWith("preset:") ? DeckPresets.find(opponent.substring(7)) : null;
            String name = preset != null ? preset.name() : opponent.equals("red") ? "Cinder" : "Verdant";
            assigned.add(new OpponentDeck(aiDeck(opponent, format), name));
        }
        return soloDecks(deck, format, assigned, resources, profile, automated);
    }
    record OpponentDeck(Deck deck, String name) { }
    static MatchSession soloDecks(Deck deck, String format, List<OpponentDeck> opponents, Path resources, Path profile, boolean automated) {
        if (opponents.isEmpty() || opponents.size() >= (format.equals("Commander") ? 6 : 2))
            throw new IllegalArgumentException("Choose a valid number of opponents for this format");
        var seats = new ArrayList<RegisteredPlayer>();
        seats.add(MatchTable.human(deck, format, "You"));
        for (var opponent : opponents) {
            String name = opponent.name() + " · AI" + (opponents.size() > 1 ? " " + seats.size() : "");
            seats.add(automated ? MatchTable.automated(opponent.deck(), format, name) : MatchTable.ai(opponent.deck(), format, name));
        }
        var table = new MatchTable(format, seats, resources, profile, MatchTable.CompletionPolicy.STOP_AFTER_LAST_HUMAN);
        table.start();
        return table.seat(0);
    }

    MatchSession(MatchTable table, PlayerControllerHuman human) {
        this.table = table; this.id = table.id; this.gate = table.gate;
        this.game = table.game; this.format = table.format; this.human = human;
        viewer = human.getPlayer().getView();
        activity = new MatchActivity(viewer, table.identities, this::currentCardView, this::currentCardOccurrence);
        executions = new MatchExecutions(game.getExecutions(), viewer, activity);
        history = new MatchHistory(id, viewer, game, activity);
        activity.history(history::activity);
        executions.history(history::execution);
        activity.executionFilter(executions::reference);
        activity.finiteAncestry(executions::finiteDescendant);
        combatIds = new CombatCardIds(viewer, activity, table.identities);
        game.subscribeToEvents(executions);
        game.subscribeToEvents(activity);
        game.subscribeToEvents(history);
        game.subscribeToEvents(combatIds);
        game.subscribeToEvents(this);
        gui = (IGuiGame) Proxy.newProxyInstance(IGuiGame.class.getClassLoader(), new Class<?>[]{IGuiGame.class}, (proxy, method, args) -> {
            table.enter(this);
            if (method.getName().equals("setInputState")) {
                Input current = human.getInputProxy().getInput();
                long sequence = (long) args[2];
                if (sequence != human.getInputProxy().getInputSequence() || current != human.getInputQueue().getInput()) return null;
                if (viewer.equals(args[0]) && Boolean.TRUE.equals(args[3])) combatChoices.bind(current, viewer.getId(), sequence);
                else combatChoices.clear();
                return null;
            }
            if (method.getName().equals("setCombatChoices")) {
                Input current = human.getInputProxy().getInput(); long sequence = (long) args[1];
                var choices = (CombatInputState) args[2];
                if (choices != null && viewer.equals(args[0]) && sequence == human.getInputProxy().getInputSequence()
                        && current == human.getInputQueue().getInput()
                        && (current instanceof InputAttack && choices.attacking() || current instanceof InputBlock && !choices.attacking()))
                    combatChoices.publish(current, viewer.getId(), sequence, sourceActionVersion.get(), choices);
                return null;
            }
            if (method.getName().equals("chooseColor")) return chooseColor((String) args[0], (CardView) args[1], (List<MagicColor.Color>) args[2]);
            if (method.getName().equals("getIntegerForAnnouncement")) return announcedNumber((String) args[0],
                    (SpellAbilityView) args[1], (String) args[2], (int) args[3], (int) args[4]);
            if (method.getName().equals("chooseCounterTypeForPayment")) return chooseCounterTypeForPayment((String) args[0],
                    (CardView) args[1], (int) args[2], (List<CounterType>) args[3],
                    (Map<CounterType, Integer>) args[4]);
            if (method.isDefault()) return InvocationHandler.invokeDefault(proxy, method, args);
            return invokeGui(method.getName(), args == null ? new Object[0] : args);
        });
        human.setGui(gui);
        for (var player : game.getPlayers()) player.updateOpponentsForView();
        latest = freezePublishedView(map("id", id, "revision", 0L, "boardRevision", 0L,
                "partyId", table.partyId(), "encounterId", table.encounterId(),
                "status", "starting", "message", message, "format", format, "viewerId", viewer.getId(),
                "playerCount", game.getPlayers().size(), "players", List.of(), "stack", List.of(),
                "turn", 0, "phase", "Pregame", "phaseKey", "PREGAME", "activePlayerId", null,
                "priorityPlayerId", null, "decisionOwnerId", null, "actionClass", "starting",
                "prompt", null, "combat", null, "result", null, "outcome", null, "error", null, "activity", List.of(), "notices", List.of(),
                "stackInterruptionVersion", table.stackInterruption.version(), "undo", undoProjection(null)));
    }

    void detach() { game.unsubscribeFromEvents(activity); game.unsubscribeFromEvents(executions); game.unsubscribeFromEvents(history); game.unsubscribeFromEvents(combatIds); game.unsubscribeFromEvents(this); }

    @Override public Map<String, Object> history(JsonObject query) { return history.read(query); }
    Map<String, Object> automatedHistory(JsonObject query) {
        synchronized (gate) {
            if (table.retired()) throw new IllegalArgumentException("The automated history owner has retired");
            return history.read(query);
        }
    }
    void clearDecision() { pending = null; }
    void cancelDecision() {
        combatChoices.clear();
        finiteStackYield.revoke("connection-ended");
        priorityContinuation.revoke("connection-ended");
        closed = true;
        synchronizeExternalPriorityAvailability();
        inspectionInput = null; inspectionContext = null; choiceContextInput = null; choiceContext = null;
        if (latest.get("publicInspection") != null || latest.get("publicChoice") != null) {
            var retired = new LinkedHashMap<>(latest); retired.put("revision", ++revision);
            retired.put("publicInspection", null); retired.put("publicChoice", null); latest = freezePublishedView(retired);
        }
        notifyPlaytest();
        if (pending != null) pending.response.completeExceptionally(new CancellationException("Match closed"));
        pending = null;
        if (concedingInput != null) concedingInput.response.completeExceptionally(new CancellationException("Match closed"));
        concedingInput = null;
        concessionCompletion.complete(null);
    }
    void releaseInput() { human.getInputQueue().onGameOver(true); }
    boolean eliminated() { return viewer.getHasLost(); }
    int playerId() { return viewer.getId(); }
    void closeTable() { table.close(); }
    List<MatchSession> automatedSeats() { return table.automatedSeats(); }
    MatchSession automatedSeat(int playerId) { return table.automatedSeat(playerId); }
    void automationFault() { table.fail(new IllegalStateException("An automated player could not complete its decision. The game has stopped; see the host diagnostics.")); }
    boolean libraryInspectionActive() { return pending != null && "librarySearch".equals(pending.prompt.get("context")); }

    @Override
    public IGuiGame gui() { return gui; }
    public Map<String, Object> state() {
        return state(false);
    }

    public Map<String, Object> state(boolean privateActionFaces) {
        synchronized (gate) {
            // The board, activity and executions share one committed publication.
            // Event subscribers collect the next frame without changing a read.
            var projected = privateActionFaces ? latest : legacyProjection(latest);
            if (!table.tempo.enabled()) return projected;
            var timed = new LinkedHashMap<>(projected);
            timed.put("tempo", table.tempo.view(!finished()));
            return Collections.unmodifiableMap(timed);
        }
    }

    private static Map<String, Object> legacyProjection(Map<String, Object> snapshot) {
        if (!(snapshot.get("actionSources") instanceof List<?> sources) || sources.isEmpty()) return snapshot;
        var legacy = new LinkedHashMap<>(snapshot);
        legacy.put("actionSources", sources.stream().filter(source -> !(source instanceof Map<?, ?> row)
                || !Objects.equals(row.get("zone"), "Battlefield")).toList());
        return Collections.unmodifiableMap(legacy);
    }
    public boolean finished() { return closed || error != null || game.isGameOver(); }

    static void validateOpponents(String format, List<String> opponents) {
        int maximum = format.equals("Commander") ? 5 : 1;
        if (opponents.isEmpty() || opponents.size() > maximum) throw new IllegalArgumentException(
                format.equals("Commander") ? "Choose 1–5 AI opponents for a 2–6 player Commander table" : "Constructed supports one AI opponent");
        var allowed = opponents(format).stream().map(opponent -> opponent.get("id")).toList();
        for (String opponent : opponents) if (!allowed.contains(opponent)) throw new IllegalArgumentException("Unknown opponent: " + opponent);
    }

    @Subscribe
    public void onPhase(GameEventTurnPhase event) {
        table.stopIfNoHumans();
    }

    // Any rules mutation, including a hidden one, revokes the previous action
    // capability without disclosing which fact changed.
    @Subscribe public void onSourceActionEvent(GameEvent event) {
        sourceActionVersion.incrementAndGet();
    }

    @Subscribe
    public void onQuietYieldEvent(GameEvent event) {
        // These public mutations need not create history entries and may be
        // reversed before another snapshot. Never inspect a hidden card here.
        boolean changed = event instanceof GameEventPlayerCounters
                || event instanceof GameEventSpeedChanged || event instanceof GameEventDayTimeChanged
                || event instanceof GameEventSnapshotRestored;
        if (event instanceof GameEventCardDrawn e && !viewer.equals(e.player())
                && e.origin() == GameEventCardChangeZone.Origin.TURN_BASED_DRAW)
            quietYield.observeTurnBasedDraw(e.player().getId());
        if (event instanceof GameEventManaPool e) quietYield.observeMana(e.player().getId(), publicMana(e.player()));
        else if (event instanceof GameEventCardTapped e) changed = publicQuietCard(e.card());
        else if (event instanceof GameEventCardPhased e) changed = publicQuietCard(e.card());
        else if (event instanceof GameEventCardAttachment e) changed = publicQuietCard(e.equipment());
        else if (event instanceof GameEventCardStatsChanged e) {
            for (var card : e.cards()) if (publicQuietCard(card)) quietYield.observeCard(cardState(card, null));
        } else if (event instanceof GameEventPlayerStatsChanged e) {
            for (var player : e.players()) {
                var actual = game.getRegisteredPlayers().stream().filter(p -> p.getId() == player.getId()).findFirst().orElse(null);
                quietYield.observePlayer(player.getId(), map("life", player.getLife(),
                        "maxHandSize", player.hasUnlimitedHandSize() ? null : player.getMaxHandSize(),
                        "landPlaysUsed", player.getNumLandThisTurn(), "landPlayLimit", player.hasUnlimitedLandPlay() ? null : player.getMaxLandPlay(),
                        "counters", publicCounters(player), "states", actual == null ? List.of() : PublicPlayerStates.of(actual)));
            }
        }
        if (changed) quietYield.invalidate();
    }

    private boolean publicQuietCard(CardView card) {
        return card != null && card.getZone() != null && card.canBeShownTo(viewer)
                && (card.getZone() != ZoneType.Hand || viewer.equals(card.getController()))
                && (!card.isFaceDown() || card.getZone() == ZoneType.Battlefield);
    }

    public static List<Map<String, String>> opponents(String format) {
        if (format.equals("Commander")) {
            var opponents = new ArrayList<Map<String, String>>();
            for (var preset : DeckPresets.list()) opponents.add(Map.of("id", "preset:" + preset.id(), "name", preset.name(),
                    "description", preset.commanders().get(0).name() + " · " + preset.theme() + " · Commander · 100 cards"));
            opponents.add(Map.of("id", "green", "name", "Goreclaw · Verdant", "description", "Goreclaw, Terror of Qal Sisma · Green ramp and big creatures · Commander · 100 cards"));
            opponents.add(Map.of("id", "red", "name", "Torbran · Cinder", "description", "Torbran, Thane of Red Fell · Red creatures and damage · Commander · 100 cards"));
            return List.copyOf(opponents);
        }
        return List.of(Map.of("id", "green", "name", "Verdant", "description", "Green creatures, mana ramp, and combat tricks · Constructed · 60 cards"),
                Map.of("id", "red", "name", "Cinder", "description", "Red creatures and direct damage · Constructed · 60 cards"));
    }

    /** Both solo games and hosted AI seats use these engine-owned, format-compatible choices. */
    static Deck aiDeck(String opponent, String format) {
        validateOpponents(format, List.of(opponent));
        boolean commander = format.equals("Commander");
        var preset = commander && opponent.startsWith("preset:") ? DeckPresets.find(opponent.substring(7)) : null;
        return preset != null ? DeckPresets.create(preset.id()) : commander ? CommanderOpponents.create(opponent) : opponentDeck(opponent);
    }

    private static Deck opponentDeck(String key) {
        String[] lines = switch (key) {
            case "green" -> new String[]{"24 Forest", "4 Llanowar Elves", "4 Elvish Mystic", "4 Grizzly Bears", "4 Elvish Visionary", "4 Centaur Courser", "4 Giant Growth", "4 Colossal Dreadmaw", "4 Rumbling Baloth", "4 Sentinel Spider"};
            case "red" -> new String[]{"24 Mountain", "4 Monastery Swiftspear", "4 Ghitu Lavarunner", "4 Shock", "4 Lightning Bolt", "4 Lightning Strike", "4 Goblin Arsonist", "4 Borderland Marauder", "4 Viashino Pyromancer", "4 Chandra's Pyrohelix"};
            default -> throw new IllegalArgumentException("Unknown opponent");
        };
        Deck deck = new Deck(key);
        for (String line : lines) {
            int split = line.indexOf(' ');
            PaperCard card = StaticData.instance().getCommonCards().getCard(line.substring(split + 1));
            if (card == null) throw new IllegalStateException("Missing opponent card: " + line);
            deck.getMain().add(card, Integer.parseInt(line.substring(0, split)));
        }
        return deck;
    }

    /** Called only after an input-display runnable completes, while the game awaits that input. */
    @Override
    public void publishInput() {
        game.getAction().withState(this::publishInputInState);
    }
    boolean republishWaitingInput() {
        synchronized (gate) {
            if (closed || error != null || conceded || viewer.getHasLost() || inputActionQueued) return false;
            if (pending != null && !pending.kind.equals("input") && !pending.response.isDone()) {
                if (pending.publishedDecision != null && latest.get("prompt") != null
                        && sourceActionVersion.get() == publishedSourceActionVersion) return false;
                table.publishCurrentDecision();
                return true;
            }
            Input current = human.getInputQueue().getInput();
            if (current == null || current != displayedInput || !inputOwnerCurrent(current)
                    || pending != null && !pending.kind.equals("input")) return false;
            if (pending != null && pending.input == current && pending.publishedDecision != null
                    && latest.get("prompt") != null && sourceActionVersion.get() == publishedSourceActionVersion) return false;
            publishInputInState(true);
            return true;
        }
    }

    @Override public Map<String, Object> reconcileProgress(JsonObject request) {
        return HeadlessPlatform.query(table, () -> {
            requireSession(request);
            try { return table.reconcileProgress(); }
            catch (RuntimeException failure) {
                // Recovery can inspect every seat. Private capture failures
                // belong in host diagnostics, never another player's reply.
                throw new IllegalStateException("The game could not restore its current decision. See host diagnostics.", failure);
            }
        });
    }
    private void publishInputInState() {
        publishInputInState(false);
    }
    private void publishInputInState(boolean requireFullPublication) {
        synchronized (gate) {
            if (closed || error != null || conceded && !viewer.getHasLost()) return;
            if (game.isGameOver()) { releaseInput(); return; }
            if (inputActionQueued) return;
            if (pending != null && !pending.kind.equals("input")) return;
            Input current = human.getInputQueue().getInput();
            if (current == null || current != displayedInput || current != human.getInputProxy().getInput() || game.isGameOver()) return;
            // The exact displayed InputQueue/InputProxy owner is waiting.
            // Commit delayed views before even testing view-owned loss facts.
            game.getTracker().flushForCommittedObservation();
            if (current != human.getInputQueue().getInput() || current != human.getInputProxy().getInput()) return;
            if (viewer.getHasLost()) {
                // A loss while resolving a spell can leave priority pointing at
                // the departed controller. Hiding that input strands its latch,
                // so the phase loop never reaches its normal departure cleanup.
                // The game is waiting at this exact input: copy the loss before
                // releasing it, and let surviving human seats keep playing.
                pending = null;
                table.finishIfNoHumans();
                table.publishCurrentDecision();
                if (game.isGameOver()) table.releaseInputs();
                else if (current instanceof InputSynchronized departed) departed.stop();
                else releaseInput();
                return;
            }
            if (current instanceof InputPayMana payment && !payment.isPaymentActive()) {
                // A selected mana source or Auto payment runs on a queued rules
                // task. Its input stays on the controller stack while locked,
                // but cannot accept another choice until that task finishes.
                // Unrelated GUI callbacks must not reopen its consumed scope.
                Pending consumed = pending;
                if (pending != null && pending.input == current) pending = null;
                if (latest.get("prompt") != null) markBusy(consumed);
                return;
            }
            if (isSelectionInput(current) && !selectionInputActive(current)) {
                Pending consumed = pending;
                if (pending != null && pending.input == current) pending = null;
                if (latest.get("prompt") != null) markBusy(consumed);
                return;
            }
            // Unrelated GUI callbacks may refresh every seat. An unanswered
            // controller input keeps its scope and card handles through refreshes.
            Pending next = pending != null && pending.input == current ? pending : new Pending("input", current);
            if (current instanceof InputAttack || current instanceof InputBlock) {
                next.combatSequence = human.getInputProxy().getInputSequence();
                if (currentCombatChoices(next) == null) {
                    pending = null; markBusy(next); queueCombatRefresh(current); return;
                }
            }
            next.contextProjections.clear();
            // Cleanup's discard input (among others) is an anonymous subclass.
            // Preserve its actual input kind instead of publishing an empty name.
            Class<?> inputClass = current.getClass();
            while (inputClass.getSimpleName().isEmpty()) inputClass = inputClass.getSuperclass();
            if (!isSelectionInput(current)) {
                next.players.clear();
            }
            next.prompt = map("id", next.id, "kind", "input", "inputType", inputClass.getSimpleName(),
                    "message", message, "ok", ok, "cancel", cancel, "okEnabled", okEnabled, "cancelEnabled", cancelEnabled,
                    "canAttackAll", current instanceof InputAttack, "playerChoices", List.of(),
                    "canAutoPass", canAutoPass(current));
            if (current instanceof InputPassPriority) next.prompt.put("responseAvailability", responseAvailability(current).name());
            next.handReductionOffer = current instanceof InputSelectHandSizeDiscard discard ? discard.getHandReductionOffer() : null;
            if (next.handReductionOffer != null) next.prompt.put("kind", "choice");
            projectPriorityAlternative(next.prompt, current);
            if (current instanceof InputConfirmMulligan mulligan && mulligan.getOpeningHandOffer() != null) {
                var offer = mulligan.getOpeningHandOffer();
                next.prompt.put("openingHand", map("handSize", offer.handSize(), "nextHandSize", offer.nextHandSize(),
                        "cardsToReturn", offer.cardsToReturn(), "freeMulligan", offer.freeMulligan()));
            }
            if (current instanceof InputLondonMulligan mulligan) {
                next.prompt.put("min", mulligan.getCardsToReturn());
                next.prompt.put("max", mulligan.getCardsToReturn());
            }
            CardView inputSource = current instanceof InputPayMana payment && payment.getPaidForAbility() != null
                    && payment.getPaidForAbility().getHostCard() != null ? payment.getPaidForAbility().getHostCard().getView() : promptSource;
            describeSource(next, inputSource, card -> cardState(card, null), false, true, true);
            pending = next;
            // Every skipped publication is only a priority hop. Real rules
            // events, phases and choices still commit their full cohort.
            if (!requireFullPublication && current instanceof InputPassPriority && table.canElidePriorityPublication()
                    && automaticPriorityReady(next)) {
                queuePriorityContinuation();
                if (next.continuationQueued) return;
            }
            publish(next);
        }
    }

    private boolean canAutoPass(Input input) {
        // The controller refreshes this conservative action scan before publishing
        // priority. It includes planned payments and unresolved manual routes in
        // playable zones. Timeouts remain conservative; mana abilities alone do not count.
        // Land plays and castable commanders count as actions too. A main phase
        // with no remaining play is eligible; the client applies saved phase stops.
        // Never infer this permission from card highlighting in the renderer.
        return responseAvailability(input) == InputPassPriority.ResponseAvailability.Absent;
    }

    private InputPassPriority.ResponseAvailability responseAvailability(Input input) {
        return input instanceof InputPassPriority priority && okEnabled && game.getView().getTurn() > 0
                ? priority.getResponseAvailability() : InputPassPriority.ResponseAvailability.Unknown;
    }

    private Map<String, Object> pendingEffect(SpellAbility ability) {
        return PendingEffects.project(ability, viewer, table.identities, card -> {
            if (!publicQuietCard(card)) return null;
            var context = cardState(card, null);
            // This explains a captured mutation; it is never a new action or
            // selection handle, even when the same permanent is actionable.
            context.put("key", "");
            context.put("selectable", false);
            context.put("highlighted", false);
            return context;
        });
    }

    private Map<String, Object> librarySearch(LibrarySearchOffer offer, SpellAbility ability) {
        if (offer == null) return null;
        CardView source = ability == null ? null : ability.getHostCard().getView();
        boolean publicSource = source != null && source.canBeShownTo(viewer) && !source.isFaceDown();
        return map("libraryOwnerId", offer.libraryOwnerId(), "destination", offer.destination().name(),
                "cardName", publicSource ? offer.cardName() : "");
    }

    private boolean canQuietYield(Input input) {
        var view = game.getView();
        return input instanceof InputPassPriority priority && priority.isPriorityActive() && okEnabled
                && !closed && error == null && !viewer.getHasLost() && !game.isGameOver()
                && human.getInputQueue().getInput() == input && human.getInputProxy().getInput() == input
                && view.getTurn() > 0 && view.getPlayerTurn() != null
                && view.getStack().isEmpty() && game.getStack().isEmpty();
    }

    private boolean permitsQuietYield(Pending prompt, String token) {
        return canQuietYield(prompt.input) && quietYield.permits(token, activity.quietSequence());
    }

    private boolean permitsStackPass(Pending prompt, long version) {
        return prompt.input instanceof InputPassPriority priority && priority.isPriorityActive() && okEnabled
                && !closed && error == null && !viewer.getHasLost() && !game.isGameOver()
                && human.getInputQueue().getInput() == prompt.input && human.getInputProxy().getInput() == prompt.input
                && !game.getStack().isEmpty() && table.stackInterruption.version() == version;
    }

    private List<FiniteStackWitness.Member> liveStackWitness() {
        var ids = new HashSet<String>();
        var members = new ArrayList<FiniteStackWitness.Member>();
        for (var instance : game.getStack()) {
            var ability = instance.getSpellAbility();
            var reference = executions.reference(ability.getExecutionId());
            if (reference == null || !ids.add(reference.id())) return null;
            var member = FiniteStackWitness.capture(ability, reference.id(), human.getPlayer(), this::semanticCardId);
            if (member == null) return null;
            members.add(member);
        }
        return List.copyOf(members);
    }

    private void refreshFiniteStackYield() {
        refreshFiniteStackYield(pending == null ? null : pending.prompt);
    }

    @SuppressWarnings("unchecked")
    private void refreshFiniteStackYield(Map<String, Object> projectedPrompt) {
        if (activity.finiteOverflow() || executions.finiteOverflow()) finiteStackYield.revoke("history-overflow");
        if (!finiteStackYield.active()) return;
        Map<String, Object> optional = projectedPrompt != null && projectedPrompt.get("optionalDecline") instanceof Map<?, ?> offer
                ? (Map<String, Object>) offer : null;
        var phase = game.getPhaseHandler().getPhase();
        finiteStackYield.update(table.stackInterruption.actionVersion(), resolutionChoiceVersion, game.getPhaseHandler().getTurn(),
                phase == null ? "" : phase.name(), closed || error != null || viewer.getHasLost() || game.isGameOver(),
                liveStackWitness(), executions.frame(), requiredChoiceEpisode(), optional);
    }

    private boolean automaticPriorityReady(Pending current) {
        refreshFiniteStackYield();
        refreshPriorityContinuation(current);
        if (!priorityObserversReady()) {
            priorityContinuation.hold(priorityObservationReason());
            return false;
        }
        return current != null && current.input instanceof InputPassPriority && sourceInputCurrent(current)
                && okEnabled && (finiteStackYield.active()
                    || priorityContinuation.accepted() && priorityContinuation.frame().status() == PriorityContinuation.Status.ACTIVE);
    }

    /** One dispatcher owns finite and standing consent. Its lease is captured
     * from the actual completed controller input, not an invented UI capture. */
    private void queuePriorityContinuation() {
        Pending current = pending;
        if (current == null || current.continuationQueued || !automaticPriorityReady(current)) return;
        String finiteGrant = finiteStackYield.active() ? finiteStackYield.id() : null;
        var standing = finiteGrant == null ? priorityContinuation.instruction() : null;
        InputPassPriority input = (InputPassPriority) current.input;
        long inputSequence = human.getInputProxy().getInputSequence(), sourceVersion = sourceActionVersion.get();
        current.continuationQueued = true;
        HeadlessPlatform.later(() -> game.getAction().withState(() -> { synchronized (gate) {
            current.continuationQueued = false;
            if (pending != current || !sourceInputCurrent(current)
                    || human.getInputProxy().getInputSequence() != inputSequence || sourceActionVersion.get() != sourceVersion
                    || !automaticPriorityReady(current)
                    || finiteGrant != null && (!finiteStackYield.active() || !finiteGrant.equals(finiteStackYield.id()))
                    || standing != null && !priorityContinuation.current(standing)) return;
            table.invalidateUndo("automatic-priority-pass");
            pending = null; inputActionQueued = true; markBusy(current);
            try {
                // Revalidate after metadata/observer callbacks and immediately
                // before invoking the engine's real priority transition.
                refreshFiniteStackYield(); refreshPriorityContinuation(current);
                boolean consent = finiteGrant != null ? finiteStackYield.active() && finiteGrant.equals(finiteStackYield.id())
                        : priorityContinuation.current(standing) && priorityContinuation.frame().status() == PriorityContinuation.Status.ACTIVE;
                if (consent && priorityObserversReady() && inputOwnerCurrent(input)
                        && human.getInputProxy().getInputSequence() == inputSequence && sourceActionVersion.get() == sourceVersion) {
                    input.passPriority();
                    if (!input.isPriorityActive()) {
                        if (finiteGrant != null) finiteStackYield.passed(); else priorityContinuation.passed();
                        refreshContinuationProjection();
                    }
                }
            } finally {
                inputActionQueued = false;
                if (inputOwnerCurrent(input)) { pending = current; publishInputInState(); }
            }
        } }));
    }

    private void refreshPriorityContinuation(Pending current) {
        synchronizeExternalPriorityAvailability();
        if (!priorityContinuation.accepted()) return;
        if (closed || error != null || conceded || viewer.getHasLost() || game.isGameOver()) {
            priorityContinuation.revoke("match-ended"); synchronizeExternalPriorityAvailability(); return;
        }
        var instruction = priorityContinuation.instruction();
        if (instruction.mode() == PriorityContinuation.Mode.QUIET
                && !quietYield.permits(instruction.quietYieldToken(), activity.quietSequence())) {
            priorityContinuation.revoke("public-action"); return;
        }
        if (current == null || !(current.input instanceof InputPassPriority) || !inputOwnerCurrent(current.input) || !okEnabled) {
            priorityContinuation.hold("required-choice"); return;
        }
        var phase = game.getPhaseHandler().getPhase();
        if (game.getPhaseHandler().getPlayerTurn() == human.getPlayer() && phase != null
                && instruction.phaseStops().contains(phase.name())) { priorityContinuation.hold("phase-stop"); return; }
        if (instruction.mode() == PriorityContinuation.Mode.QUIET) {
            if (!canQuietYield(current.input)) { priorityContinuation.revoke("public-action"); return; }
        } else {
            var availability = responseAvailability(current.input);
            if (availability != InputPassPriority.ResponseAvailability.Absent) {
                priorityContinuation.hold(availability == InputPassPriority.ResponseAvailability.Available ? "response-available" : "response-unknown"); return;
            }
        }
        priorityContinuation.ready();
    }

    private void synchronizeExternalPriorityAvailability() {
        if (human.isExternallyAutomated()) human.setExternalPriorityAvailabilityRequested(priorityContinuation.accepted()
                && priorityContinuation.instruction().mode() == PriorityContinuation.Mode.NO_RESPONSE
                && !closed && error == null && !conceded && !human.getPlayer().hasLost() && !game.isGameOver());
    }

    /** Explicit derived-fact demand is separate from both delivered reading
     * credit and consent to advance the rules input. Snapshot reads never scan. */
    AutomatedPriorityResponsesPrepared preparePriorityResponses(JsonObject request) {
        String gameId = responsePreparationId(request, "sessionId"), decisionId = responsePreparationId(request, "promptId");
        if (!"preparePriorityResponses".equals(responsePreparationId(request, "action"))
                || !request.keySet().stream().allMatch(Set.of("sessionId", "seatId", "action", "promptId", "expectedTask")::contains)
                || request.has("expectedTask") && !"priority".equals(responsePreparationId(request, "expectedTask")))
            throw new IllegalArgumentException("Response preparation requires only its current priority scope");
        return game.getAction().readState(() -> { synchronized (gate) {
            if (!human.isExternallyAutomated()) throw new IllegalArgumentException("Only an owned automated seat prepares responses");
            if (error != null) throw new IllegalStateException(error);
            if (!id.equals(gameId) || closed || conceded || human.getPlayer().hasLost() || game.isGameOver())
                throw new AutomatedPriorityControlRetired();
            Pending current = pending;
            if (current == null || !current.id.equals(decisionId) || !(current.input instanceof InputPassPriority input)
                    || !sourceInputCurrent(current) || !okEnabled || !decisionCaptureCurrent(current, current.publishedDecision)
                    || priorityContinuation.accepted() || finiteStackYield.active()) throw new AutomatedPriorityControlRetired();
            if (!priorityObservation.registered() || priorityObserverOverflowed())
                throw new IllegalArgumentException("Observe this table before preparing priority responses");
            long sequence = human.getInputProxy().getInputSequence(), sourceVersion = sourceActionVersion.get(), activityVersion = activity.sequence();
            var attempt = new PriorityResponseAttempt(input, sequence, sourceVersion, activityVersion);
            if (responseAvailability(input) == InputPassPriority.ResponseAvailability.Unknown && !attempt.equals(priorityResponseAttempt)) {
                priorityResponseAttempt = attempt;
                try { human.prepareExternalPriorityAvailability(input); }
                finally {
                    // A callback-capable scan must not make its own post-scan
                    // generation look like permission for an unbounded retry.
                    priorityResponseAttempt = new PriorityResponseAttempt(input, sequence, sourceActionVersion.get(), activity.sequence());
                }
                if (error != null) throw new IllegalStateException(error);
                if (pending != current || !sourceInputCurrent(current) || priorityContinuation.accepted() || finiteStackYield.active()
                        || human.getInputProxy().getInputSequence() != sequence
                        || sourceActionVersion.get() != sourceVersion || activity.sequence() != activityVersion
                        || !decisionCaptureCurrent(current, current.publishedDecision)) throw new AutomatedPriorityControlRetired();
                publishInputInState(true);
            }
            if (error != null) throw new IllegalStateException(error);
            if (pending != current || !sourceInputCurrent(current) || priorityContinuation.accepted() || finiteStackYield.active()
                    || human.getInputProxy().getInputSequence() != sequence
                    || sourceActionVersion.get() != sourceVersion || activity.sequence() != activityVersion
                    || !decisionCaptureCurrent(current, current.publishedDecision)
                    || !(latest.get("prompt") instanceof Map<?, ?> prompt) || !decisionId.equals(prompt.get("id")))
                throw new AutomatedPriorityControlRetired();
            return new AutomatedPriorityResponsesPrepared(1, "prepared", id, viewer.getId(), decisionId,
                    ((Number)latest.get("boardRevision")).longValue(), activity.sequence(), responseAvailability(input).name());
        } });
    }

    private static String responsePreparationId(JsonObject request, String key) {
        var value = request.get(key);
        if (value == null || !value.isJsonPrimitive() || !value.getAsJsonPrimitive().isString())
            throw new IllegalArgumentException("Response preparation requires an exact " + key);
        String text = value.getAsString();
        if (text.isBlank() || text.length() > 256 || text.chars().anyMatch(Character::isISOControl))
            throw new IllegalArgumentException("Response preparation requires an exact " + key);
        return text;
    }

    /** Bots have no native presentation owner. Their explicit continuation
     * must consume their own accepted-frame credit as well as human credit. */
    private boolean priorityObserversReady() {
        return table.priorityObserversReady() && (!automatedNoResponseAccepted()
                || priorityObserverRegistered() && priorityObserverHasCredit()
                    && priorityObservation.hasReadSignature(table.stackInterruption.version()));
    }
    private String priorityObservationReason() {
        if (automatedNoResponseAccepted()) {
            if (priorityObserverOverflowed()) return "observation-overflow";
            if (!priorityObserverRegistered()) return "awaiting-observation-registration";
            if (!priorityObserverHasCredit()) return "awaiting-observation";
            if (!priorityObservation.hasReadSignature(table.stackInterruption.version())) return "awaiting-observation";
        }
        return table.priorityObservationReason();
    }
    private boolean automatedNoResponseAccepted() {
        return human.isExternallyAutomated() && priorityContinuation.accepted()
                && priorityContinuation.instruction().mode() == PriorityContinuation.Mode.NO_RESPONSE;
    }

    boolean priorityObserverRegistered() { return priorityObservation.registered(); }
    boolean priorityObserverHasCredit() { return priorityObservation.hasCredit(activity.sequence()) && !priorityObserverOverflowed(); }
    boolean priorityObserverOverflowed() { return activity.deliveryOverflow() || executions.deliveryOverflow(); }
    boolean activeHuman() { return !viewer.getHasLost() && !closed && error == null; }
    void continuePriority() { queuePriorityContinuation(); refreshContinuationProjection(); }

    private void refreshContinuationProjection() {
        refreshPriorityContinuation(pending);
        if (!priorityObserversReady()) priorityContinuation.hold(priorityObservationReason());
        var standing = priorityContinuation.frame();
        var finite = finiteStackYield.frame(table.stackInterruption.actionVersion(), resolutionChoiceVersion);
        var observation = priorityObservation.frame(priorityObserverOverflowed());
        if (Objects.equals(latest.get("priorityContinuation"), standing)
                && Objects.equals(latest.get("finiteStackYield"), finite)
                && Objects.equals(latest.get("priorityObservation"), observation)) return;
        var next = new LinkedHashMap<>(latest);
        next.put("revision", ++revision);
        next.put("priorityContinuation", standing);
        next.put("finiteStackYield", finite);
        next.put("priorityObservation", observation);
        latest = freezePublishedView(next);
    }

    void revokeFiniteYieldForConnection() {
        game.getAction().withState(() -> { synchronized (gate) {
            inspectionInput = null; inspectionContext = null; choiceContextInput = null; choiceContext = null;
            table.presence.disconnected(viewer.getId());
            finiteStackYield.revoke("connection-ended");
            priorityContinuation.disconnected(); priorityObservation.disconnected(); activity.retireDelivery(); executions.retireDelivery();
            synchronizeExternalPriorityAvailability();
            if (!closed && error == null) table.publish();
        } });
    }

    MatchPresence.Context publicInspectionContext(long boardRevision) {
        Pending current = pending;
        if (current == null || !(current.input instanceof InputPassPriority) || !sourceInputCurrent(current)
                || inspectionSubjectsBoardRevision != boardRevision || !inspectionBoardCurrent(boardRevision)
                || publishedSourceActionVersion != sourceActionVersion.get()) {
            inspectionInput = null; inspectionContext = null; return null;
        }
        if (inspectionContext == null || inspectionInput != current.input || inspectionContext.boardRevision() != boardRevision
                || inspectionSourceVersion != sourceActionVersion.get()) {
            inspectionInput = current.input; inspectionSourceVersion = sourceActionVersion.get();
            inspectionContext = new MatchPresence.Context(UUID.randomUUID().toString(), boardRevision, viewer.getId());
        }
        return inspectionContext;
    }

    private boolean inspectionBoardCurrent(long boardRevision) {
        return latest.get("boardRevision") instanceof Number published && published.longValue() == boardRevision;
    }
    Set<MatchPresence.Subject> publicInspectionSubjects(long boardRevision) {
        return !closed && !conceded && error == null && inspectionSubjectsBoardRevision == boardRevision && inspectionBoardCurrent(boardRevision)
                && publishedSourceActionVersion == sourceActionVersion.get() ? inspectionSubjects : Set.of();
    }

    MatchChoices.Domain publicChoiceDomain(long boardRevision) {
        Pending current = pending;
        return current != null && current.input == choicePublishedInput && decisionOwnerCurrent(current)
                && inspectionSubjectsBoardRevision == boardRevision && inspectionBoardCurrent(boardRevision)
                && publishedSourceActionVersion == sourceActionVersion.get() ? choiceDomain : null;
    }

    MatchChoices.Context publicChoiceContext(long boardRevision) {
        var domain = publicChoiceDomain(boardRevision);
        if (domain == null) { choiceContextInput = null; choiceContext = null; return null; }
        if (choiceContext == null || choiceContextInput != pending.input || choiceContext.boardRevision() != boardRevision
                || choiceContext.kind() != domain.kind() || !Objects.equals(choiceContext.source(), domain.source())) {
            choiceContextInput = pending.input;
            choiceContext = new MatchChoices.Context(UUID.randomUUID().toString(), boardRevision, viewer.getId(), domain.kind(), domain.source());
        }
        return choiceContext;
    }

    Set<MatchChoices.Reference> publicChoiceReferences(long boardRevision, MatchChoices.Context context) {
        return inspectionSubjectsBoardRevision == boardRevision && inspectionBoardCurrent(boardRevision)
                && choiceForAudience(latest, context) != null ? choiceReferences : Set.of();
    }

    private MatchPresence.Context inspectionForAudience(Map<String, Object> frame, MatchPresence.Context context) {
        return context == null || closed || conceded || error != null
                || inspectionSubjectsBoardRevision != context.boardRevision()
                || publishedSourceActionVersion != sourceActionVersion.get() ? null : MatchPresence.projectContext(frame, context);
    }

    /** Every published map copy revalidates presentation capabilities against
     * that audience's actual status, role, prompt and committed source cohort. */
    private Map<String, Object> freezePublishedView(Map<String, Object> frame) {
        if (frame.get("publicInspection") instanceof MatchPresence.Context context)
            frame.put("publicInspection", inspectionForAudience(frame, context));
        if (frame.get("publicChoice") instanceof MatchChoices.Context context)
            frame.put("publicChoice", choiceForAudience(frame, context));
        return Collections.unmodifiableMap(frame);
    }

    private MatchChoices.Context choiceForAudience(Map<String, Object> frame, MatchChoices.Context context) {
        return context == null || closed || conceded || error != null
                || inspectionSubjectsBoardRevision != context.boardRevision()
                || publishedSourceActionVersion != sourceActionVersion.get() ? null : MatchChoices.projectContext(frame, context, choiceReferences);
    }

    @Override public Map<String, Object> presence(JsonObject request) {
        return table.exchangePresence(this, viewer.getId(), request);
    }

    @Override
    public Map<String, Object> sourceActions(JsonObject request) {
        // Never hold the table gate while waiting for its input owner.
        var discoveryStarted = new java.util.concurrent.atomic.AtomicBoolean();
        try { return HeadlessPlatform.query(table, () -> {
            synchronized (gate) {
                requireSession(request);
                long observedRevision = revision;
                Long expectedRevision = null;
                if (request.has("expectedRevision")) {
                    var expected = request.get("expectedRevision");
                    try {
                        if (!expected.isJsonPrimitive() || !expected.getAsJsonPrimitive().isNumber())
                            throw new IllegalArgumentException("The table changed. Read the current card again.");
                        expectedRevision = expected.getAsBigDecimal().longValueExact();
                        if (expectedRevision < 0 || expectedRevision > observedRevision)
                            throw new IllegalArgumentException("The table changed. Read the current card again.");
                    } catch (ArithmeticException | NumberFormatException invalid) {
                        throw new IllegalArgumentException("The table changed. Read the current card again.");
                    }
                }
                Pending current = pending;
                if (current == null || !current.id.equals(string(request, "promptId")))
                    throw new IllegalArgumentException("That choice has changed. Use the current prompt.");
                if (!sourceInputCurrent(current)) throw new IllegalArgumentException("Source actions are not available in this decision");
                var captured = current.publishedDecision;
                if (!decisionCaptureCurrent(current, captured))
                    throw new IllegalArgumentException("The source actions changed. Read the current card again.");
                String key = string(request, "key");
                CardView view = current.handles.cards.containsKey(key) ? current.handles.cards.get(key) : current.additionalCards.get(key);
                Card source = sourceCard(view);
                if (source == null) throw new IllegalArgumentException("Card is not visible in this prompt");
                // An old number alone is not supersession evidence. The
                // session, current input/capture and source disclosure must
                // still validate before any discovery or preview can begin.
                if (expectedRevision != null && expectedRevision < observedRevision) throw SourceReadException.superseded();
                discoveryStarted.set(true);
                long version = sourceActionVersion.get();
                var observedCatalog = current.sourceActions.get(key);
                var catalog = observedCatalog;
                if (view.isFaceDown() && !view.canFaceDownBeShownTo(viewer) || catalog == null || !catalog.matches(source, version)) {
                    catalog = view.isFaceDown() && !view.canFaceDownBeShownTo(viewer) ? SourceActions.empty(source, key, version)
                            : SourceActions.describe(current.input, source, key, version, this::actionHostVisible);
                    if (!sourceInputCurrent(current) || sourceActionVersion.get() != version)
                        throw SourceReadException.changed(SourceReadException.Stage.DISCOVERY);
                }
                var result = sourceCatalogState(current, catalog, true);
                if (revision != observedRevision) throw SourceReadException.changed(SourceReadException.Stage.PREVIEW);
                // Preview/funding queries can yield after the catalog itself
                // was checked. The complete reply must retain that same owner.
                Card currentSource = sourceCard(current.handles.cards.containsKey(key) ? current.handles.cards.get(key) : current.additionalCards.get(key));
                if (pending != current || !sourceInputCurrent(current) || sourceActionVersion.get() != version
                        || !decisionCaptureCurrent(current, captured)
                        || current.sourceActions.get(key) != observedCatalog || !catalog.matches(currentSource, version))
                    throw SourceReadException.changed(SourceReadException.Stage.PREVIEW);
                var frozen = PublishedDecisionFacts.freeze(result);
                current.sourceActions.put(key, catalog);
                return frozen;
            }
        });
        } catch (SourceReadException classified) {
            throw classified;
        } catch (RuntimeException | Error unexpected) {
            try {
                if (discoveryStarted.get() || !(unexpected instanceof IllegalArgumentException)) sourceReadFailure.capture(unexpected);
            } catch (Throwable diagnosticFailure) { /* Diagnostic work must not replace the original failure. */ }
            // Fatal Errors keep their existing propagation. Only serializable
            // runtime query failures acquire the fixed-text protocol wrapper.
            if (discoveryStarted.get() && unexpected instanceof RuntimeException) throw SourceReadException.failed(unexpected);
            throw unexpected;
        } finally {
            // A nested rules caller may still hold an outer owner scope. Keep
            // its first private diagnostic pending until a safe completion.
            try {
                if (GameAction.currentGame() == null && !Thread.holdsLock(gate)) sourceReadFailure.emit(System.err);
            } catch (Throwable diagnosticFailure) { /* Keep the original read outcome even if diagnostic admission fails. */ }
        }
    }

    private Map<String, Object> sourceCatalogState(Pending current, SourceActions.Catalog catalog, boolean includeQueryPreview) {
        var actions = catalog.actions().stream().filter(action -> actionHostVisible(action.host())).map(action -> {
            var description = map("id", action.id(), "kind", action.kind(), "text", action.text());
            // Exact output selection is a current capability of this already
            // authorized route. Owned policy offers and ordinary source reads
            // must agree; optional funding previews have a separate cost.
            var quickMana = action.ability().getActivatingPlayer() == human.getPlayer()
                    ? ManaProductionProjection.quickMana(action.ability()) : null;
            if (quickMana != null) description.put("quickMana", quickMana);
            if (includeQueryPreview) {
                var costPreview = ManaCostPreviewProjection.describe(action.ability(), human.getPlayer(), this::semanticCardId);
                if (costPreview != null) description.put("costPreview", costPreview);
            }
            if (action.host() != catalog.source()) {
                var preview = cardState(action.host().getView(), null);
                preview.put("selectable", false); preview.put("highlighted", false);
                description.put("card", preview); description.put("zone", action.zone().name());
            }
            return description;
        }).toList();
        var result = map("gameId", id, "decisionId", current.id, "sourceCardKey", catalog.key(),
                "sourceCardId", catalog.source().isFaceDown()
                        ? combatIds.id(catalog.source().getView()) : activity.visualId(catalog.source().getView()), "actions", actions);
        if (includeQueryPreview) result.put("revision", revision);
        return result;
    }

    // Only the process owner calls this. Network seats cannot enumerate bot
    // observations or acquire another seat's catalogs and input choices.
    Map<String, Object> automatedObservation() {
        if (!human.isExternallyAutomated()) throw new IllegalArgumentException("This is not an automated seat");
        var observation = decisionObservationValues(false);
        var result = new LinkedHashMap<>(observation);
        result.put("seatId", viewer.getId());
        return Collections.unmodifiableMap(result);
    }

    /** This endpoint is already bound to one seat; callers cannot choose an audience. */
    @Override
    public Map<String, Object> decisionObservation() {
        return decisionObservation(false);
    }

    public Map<String, Object> decisionObservation(boolean privateActionFaces) {
        return PublishedDecisionFacts.freezeWire(decisionObservationValues(privateActionFaces));
    }

    private Map<String, Object> decisionObservationValues(boolean privateActionFaces) {
        return game.getAction().readState(() -> {
            synchronized (gate) {
                Pending current = pending;
                // A controller can finish its input before the queued display
                // callback publishes its successor. Revoke that old authority;
                // never pair a stale priority prompt with a non-action domain.
                if (current != null && current.kind.equals("input")
                        && (sourceActionVersion.get() != publishedSourceActionVersion
                            || human.getInputQueue().getInput() != current.input || human.getInputProxy().getInput() != current.input
                            || (current.input instanceof InputPassPriority || current.input instanceof InputPayMana) && !sourceInputCurrent(current)
                            || isSelectionInput(current.input) && !selectionInputCurrent(current))) {
                    if (latest.get("prompt") != null && !finished()) {
                        markBusy(current);
                    }
                    queueDecisionRefresh(current);
                    current = null;
                }
                Pending observedOwner = pending;
                long version = sourceActionVersion.get();
                var captured = currentDecisionCapture(current);
                var observedQuery = current == null ? null : current.sourceQuery;
                SourceQueryValues sourceValues = null;
                Map<String, CardView> additionalCards = null;
                Map<String, SourceActions.Catalog> catalogs = null;
                Map<String, SourceActions.Catalog> observedCatalogs = null;
                var additionalSources = new ArrayList<Map<String, Object>>();
                boolean discovered = false;
                Map<String, Object> domain = Map.of("version", version, "coverage", "NotApplicable", "sources", List.of(), "actions", List.of());
                if (current != null && sourceInputCurrent(current)) {
                    if (observedQuery != null && observedQuery.version() == version) {
                        sourceValues = observedQuery;
                        domain = sourceValues.domain();
                    }
                    else {
                        var discovery = SourceActions.discover(current.input, human.getPlayer(), this::actionHostVisible);
                        boolean complete = discovery.complete();
                        var sources = new ArrayList<Object>();
                        var semantics = new ArrayList<Object>();
                        var sourceCards = new LinkedHashMap<String, CardView>();
                        additionalCards = sourceCards;
                        catalogs = new LinkedHashMap<>();
                        observedCatalogs = new LinkedHashMap<>();
                        for (Card source : discovery.sources()) {
                            String key = current.handles.cardKeys.get(source.getId());
                            if (source.getZone().getZoneType() == ZoneType.Stack || source.getZone().getZoneType() == ZoneType.Sideboard) {
                                key = cardKey(source.getView(), current);
                                var face = cardState(source.getView(), null);
                                face.put("key", key);
                                face.put("selectable", false); face.put("highlighted", false);
                                sourceCards.put(key, source.getView());
                                additionalSources.add(map("decisionId", current.id,
                                        "zone", source.getZone().getZoneType().name(), "playerId", source.getController().getId(),
                                        "card", face));
                            } else if (key == null || !current.handles.cards.containsKey(key)) { complete = false; continue; }
                            var catalog = current.sourceActions.get(key);
                            observedCatalogs.put(key, catalog);
                            if (catalog == null || !catalog.matches(source, version)) {
                                catalog = SourceActions.describe(current.input, source, key, version, this::actionHostVisible);
                            }
                            catalogs.put(key, catalog);
                            sources.add(sourceCatalogState(current, catalog, false));
                            for (var action : catalog.actions()) semantics.add(ActionSemantics.describe(action, current.input,
                                    human.getPlayer(), card -> semanticCardId(card, sourceCards)));
                        }
                        domain = map("version", version, "coverage", complete ? "Complete" : "Unsupported",
                                "sources", complete ? sources : List.of(), "actions", complete ? semantics : List.of());
                        if (current.input instanceof InputPayMana)
                            domain.put("poolManaColors", captured.poolManaColors());
                        discovered = true;
                    }
                }
                var snapshot = state(privateActionFaces);
                long observedRevision = revision;
                var semantics = automatedSemantics(current, captured);
                boolean catalogsChanged = false;
                if (observedCatalogs != null) for (var entry : observedCatalogs.entrySet())
                    if (current.sourceActions.get(entry.getKey()) != entry.getValue()) { catalogsChanged = true; break; }
                // Also fence cached catalogs and the decision metadata read.
                // A reentrant callback can replace ownership while a rules
                // query temporarily yields the state boundary. No part of
                // that mixed read, including newly allocated offers, is usable.
                if (pending != observedOwner || sourceActionVersion.get() != version || revision != observedRevision || catalogsChanged
                        || current != null && current.sourceQuery != observedQuery
                        || captured != null && (current.publishedDecision != captured || !decisionOwnerCurrent(current))
                        || current != null && current.kind.equals("input")
                            && (inputActionQueued || human.getInputQueue().getInput() != current.input
                                || human.getInputProxy().getInput() != current.input
                                || (current.input instanceof InputPassPriority || current.input instanceof InputPayMana)
                                    && !sourceInputCurrent(current)
                                || isSelectionInput(current.input) && !selectionInputCurrent(current))) {
                    // Nothing discovered by this read has been installed. Only
                    // retire the observed facts if their actual owner was lost;
                    // nested queries/publications keep their newer handles.
                    if (current != null && current.sourceQuery == observedQuery && current.publishedDecision == captured
                            && (sourceActionVersion.get() != version || !decisionOwnerCurrent(current))) {
                        current.sourceQuery = null;
                        if (captured != null) {
                            current.poolManaColors.clear(); current.publishedDecision = null;
                        }
                        queueDecisionRefresh(current);
                    }
                    throw new StaleObservationException();
                }
                if (discovered) {
                    sourceValues = new SourceQueryValues(version, domain, additionalSources);
                    current.sourceQuery = sourceValues;
                    current.additionalCards.clear(); current.additionalCards.putAll(additionalCards);
                    current.sourceActions.putAll(catalogs);
                    domain = sourceValues.domain();
                }
                return map("state", decisionState(snapshot, sourceValues), "domain", domain, "semantics", semantics);
            }
        });
    }

    private Map<String, Object> decisionState(Map<String, Object> snapshot, SourceQueryValues sourceValues) {
        if (sourceValues == null || sourceValues.additionalSources().isEmpty() || snapshot.get("prompt") == null) return snapshot;
        var enriched = new LinkedHashMap<>(snapshot);
        if (snapshot.get("actionSources") instanceof List<?> existing && !existing.isEmpty()) {
            var sources = new ArrayList<Object>(existing);
            sources.addAll(sourceValues.additionalSources());
            enriched.put("actionSources", List.copyOf(sources));
        } else enriched.put("actionSources", sourceValues.additionalSources());
        return Collections.unmodifiableMap(enriched);
    }

    private static Map<String, Object> emptyDecisionSemantics() {
        return map("intent", "Unknown", "amount", null, "options", List.of(), "legalTextValues", List.of(), "selectionIsCost", false);
    }

    private Map<String, Object> automatedSemantics(Pending current, CurrentDecisionProjection.Capture captured) {
        return current == null ? emptyDecisionSemantics() : captured.automatedFacts();
    }

    /** Actual controller ownership is separate from command scheduling. A
     * queued action alone does not retire its still-current rules input. */
    private boolean inputOwnerCurrent(Input input) {
        if (input == null || human.getInputQueue().getInput() != input || human.getInputProxy().getInput() != input) return false;
        if (input instanceof InputPassPriority || input instanceof InputPayMana) return sourceInputActive(input);
        return !isSelectionInput(input) || selectionInputActive(input);
    }

    private boolean sourceInputCurrent(Pending current) {
        return !closed && error == null && !conceded && !viewer.getHasLost() && !game.isGameOver() && !inputActionQueued
                && current.kind.equals("input") && (current.input instanceof InputPassPriority || current.input instanceof InputPayMana)
                && inputOwnerCurrent(current.input);
    }

    private boolean selectionInputCurrent(Pending current) {
        return !closed && error == null && !conceded && !viewer.getHasLost() && !game.isGameOver() && !inputActionQueued
                && current.kind.equals("input") && isSelectionInput(current.input) && inputOwnerCurrent(current.input);
    }

    private static boolean isSelectionInput(Input input) {
        return input instanceof InputSelectTargets || input instanceof InputSelectManyBase<?> || input instanceof InputConfirm;
    }

    private static boolean selectionInputActive(Input input) {
        return input instanceof InputSelectTargets targets ? targets.isTargetSelectionActive()
                : input instanceof InputSelectManyBase<?> many ? many.isSelectionActive()
                : input instanceof InputConfirm confirmation && confirmation.isConfirmationActive();
    }

    private static boolean selectionDialog(Pending current) {
        return current != null && current.input == null && current.offeredChoices != null
                && (current.kind.equals("choice") || current.kind.equals("reveal"));
    }

    private boolean selectionOwnerCurrent(Pending current) {
        if (!selectionDialog(current)) return selectionInputCurrent(current);
        // Synchronous dialogs can suspend queued actions and parent inputs.
        // A bound payment child also retains its actual parent input owner.
        return decisionOwnerCurrent(current);
    }

    private boolean decisionOwnerCurrent(Pending current) {
        if (current == null || closed || error != null || conceded || viewer.getHasLost() || game.isGameOver()
                || pending != current) return false;
        if (current.input == null) {
            // Required dialogs may suspend a queued action or parent input.
            // Their exact unfinished response owns the answer, not that input.
            return !current.response.isDone() && (current.colorPaymentOwner == null
                    || human.getInputQueue().getInput() == current.colorPaymentOwner);
        }
        return current.kind.equals("input") && !inputActionQueued && inputOwnerCurrent(current.input)
                && (!(current.input instanceof InputAttack || current.input instanceof InputBlock) || currentCombatChoices(current) != null);
    }

    private CurrentDecisionProjection.Capture currentDecisionCapture(Pending current) {
        if (current == null) return null;
        var captured = current.publishedDecision;
        if (!decisionCaptureCurrent(current, captured)) throw new StaleObservationException();
        return captured;
    }

    private boolean decisionCaptureCurrent(Pending current, CurrentDecisionProjection.Capture captured) {
        return current != null && captured != null && current.publishedDecision == captured
                && latest.get("boardRevision") instanceof Number board
                && captured.matches(current.id, board.longValue(), sourceActionVersion.get(),
                        (String)current.prompt.get("executionId"), (String)current.prompt.get("executionStep"))
                && decisionOwnerCurrent(current);
    }

    private String semanticCardId(CardView card) {
        return semanticCardId(card, pending == null ? Map.of() : pending.additionalCards);
    }

    private String semanticCardId(CardView card, Map<String, CardView> additionalCards) {
        ZoneType zone = card.getZone();
        if (zone == null || !card.canBeShownTo(viewer)) return "";
        if (!currentCardView(card)) return "";
        if (zone == ZoneType.Library && table.libraryInspectionActive()) return "";
        if (List.of(ZoneType.Battlefield, ZoneType.Hand, ZoneType.Library, ZoneType.Graveyard, ZoneType.Exile, ZoneType.Command).contains(zone)) {
            // A current rules object need not be part of the audience's card
            // projection. Internal replacement/effect sources can have a zone
            // and a readable decision portrait while PlayerView omits them.
            // Only the exact published zone occurrence grants a semantic ID.
            boolean published = game.getRegisteredPlayers().stream().map(Player::getView)
                    .map(player -> player.getCards(zone)).filter(Objects::nonNull)
                    .anyMatch(cards -> cards.stream().anyMatch(current -> current == card && isVisibleInZone(current, zone, viewer)));
            return published ? combatIds.id(card) : "";
        }
        if (zone == ZoneType.Stack && game.getView().getStack().stream().anyMatch(item -> card.equals(item.getSourceCard())))
            return combatIds.id(card);
        if (zone == ZoneType.Sideboard && additionalCards.values().stream().anyMatch(current -> current == card)) return combatIds.id(card);
        return "";
    }

    private boolean currentCardView(CardView card) {
        return CurrentCardViews.isCurrent(game, card);
    }

    private CardView currentCardOccurrence(CardView prior) {
        return CurrentCardViews.currentOccurrence(game, prior);
    }

    private static boolean sourceInputActive(Input input) {
        return input instanceof InputPassPriority priority ? priority.isPriorityActive()
                : input instanceof InputPayMana payment && payment.isPaymentActive();
    }

    private Card sourceCard(CardView view) {
        if (view == null || view.getZone() == null || !isVisibleInZone(view, view.getZone(), viewer)) return null;
        Card source = human.getCard(view);
        return source == null || source.getZone() == null ? null : source;
    }

    private boolean visibleActionHost(Card card) {
        return card != null && card.getZone() != null && !card.isFaceDown()
                && isVisibleInZone(card.getView(), card.getZone().getZoneType(), viewer);
    }
    private boolean actionHostVisible(Card card) {
        return card != null && card.getZone() != null
                && isVisibleInZone(card.getView(), card.getZone().getZoneType(), viewer)
                && (!card.isFaceDown() || card.getView().canFaceDownBeShownTo(viewer));
    }

    private boolean sourceActionCurrent(Pending current, SourceActions.Catalog catalog, SourceActions.Action action) {
        // inputActionQueued is expected after acceptance, so recheck the exact
        // owned input directly rather than using sourceInputCurrent here.
        Card source = sourceCard(current.handles.cards.containsKey(catalog.key()) ? current.handles.cards.get(catalog.key()) : current.additionalCards.get(catalog.key()));
        return !closed && error == null && !conceded && !viewer.getHasLost() && !game.isGameOver()
                && sourceInputActive(current.input)
                && human.getInputQueue().getInput() == current.input && human.getInputProxy().getInput() == current.input
                && catalog.matches(source, sourceActionVersion.get()) && actionHostVisible(source)
                && action.matches(source) && actionHostVisible(action.host()) && action.ability().canPlay(true);
    }

    public Map<String, Object> action(JsonObject request) {
        return action(request, true);
    }
    private Map<String, Object> action(JsonObject request, boolean playerDriven) {
        return legacyProjection(game.getAction().readState(() -> actionInState(request, playerDriven)));
    }
    private Map<String, Object> actionInState(JsonObject request, boolean playerDriven) {
        synchronized (gate) {
            String suppliedAction = string(request, "action");
            String action = suppliedAction.isEmpty() && request.has("choices") && pending != null
                    && pending.handReductionOffer != null && pending.input instanceof InputSelectHandSizeDiscard
                    ? "choose" : suppliedAction;
            if (action.equals("revokePriorityContinuation")) {
                if (!id.equals(string(request, "sessionId"))) throw new IllegalArgumentException("This match is no longer active");
                priorityContinuation.revokeThrough(finiteYieldVersion(request, "throughSequence"));
                refreshContinuationProjection(); return latest;
            }
            if (action.equals("acknowledgePriorityObservation")) {
                requireSession(request);
                long board = finiteYieldVersion(request, "boardRevision"), sequence = finiteYieldVersion(request, "publicActivitySequence");
                // Loss retires action authority, not this connection's ongoing
                // audience. A surviving table still needs its accepted delivery
                // prefixes acknowledged without granting another rules input.
                if (human.isExternallyAutomated() && (closed || game.isGameOver()))
                    throw new AutomatedPriorityControlRetired();
                if (priorityObserverOverflowed()) throw new IllegalArgumentException("Priority observation overflowed; reload the table before enabling Auto");
                boolean registering = !priorityObservation.registered();
                long executionSequence = priorityObservation.acknowledge(board, sequence);
                if (registering && human.isExternallyAutomated()) {
                    activity.beginDelivery(sequence); executions.beginDelivery(executionSequence);
                }
                activity.acknowledgeDelivery(priorityObservation.acknowledgedActivity());
                executions.acknowledgeDelivery(executionSequence);
                refreshContinuationProjection(); table.continuePriority(); return latest;
            }
            if (action.equals("revokeFiniteStackYield")) {
                if (!id.equals(string(request, "sessionId"))) throw new IllegalArgumentException("This match is no longer active");
                if (!finiteStackYield.id().equals(string(request, "grantId")) || finiteStackYield.id().isEmpty())
                    throw new IllegalArgumentException("That finite yield is no longer current");
                finiteStackYield.revoke("explicit");
                if (!closed && error == null) table.publish();
                return latest;
            }
            requireSession(request);
            if (action.equals("grantPriorityContinuation")) return grantPriorityContinuation(request);
            if (action.equals("grantFiniteStackYield")) return grantFiniteStackYield(request);
            String automaticGrant = null;
            if (request.has("finiteStackYieldGrantId")) {
                if (playerDriven || !action.equals("passPriority")) throw new IllegalArgumentException("A finite yield cannot answer another task");
                automaticGrant = string(request, "finiteStackYieldGrantId");
                refreshFiniteStackYield();
                if (!finiteStackYield.active() || !finiteStackYield.id().equals(automaticGrant))
                    throw new IllegalArgumentException("That finite yield has stopped");
            }
            if (action.equals("priorityUndo") || action.equals("cancel") && pending != null && pending.input instanceof InputPassPriority)
                throw new IllegalArgumentException("In-game action Undo is not supported. Use the current priority controls.");
            if (action.equals("setAbilityAutoPass")) { finiteStackYield.revoke("manual-action"); return setAbilityAutoPass(request); }
            Pending next = pending;
            if (next == null || !next.id.equals(string(request, "promptId"))) throw new IllegalArgumentException("That choice has changed. Use the current prompt.");
            if (isSelectionInput(next.input) && !selectionInputCurrent(next))
                throw new IllegalArgumentException("That selection has changed. Use the current prompt.");
            if (request.has("expectedTask") && !semanticTask(next).equals(string(request, "expectedTask")))
                throw new IllegalArgumentException("That command does not answer the current decision.");
            // Indexed dialogs keep their own response future and validation below.
            // Only an input-owned choice can enter the cleanup batch admission.
            List<Card> handReductionCards = next.kind.equals("input") && action.equals("choose")
                    ? handReductionSelection(next, request) : null;
            if ((next.input instanceof InputAttack || next.input instanceof InputBlock) && currentCombatChoices(next) == null)
                throw new IllegalArgumentException("Combat choices changed. Wait for the current offers.");
            if (action.equals("undoCertifiedAction")) return undoAction(next, request, playerDriven);
            if (finiteStackYield.active() && !action.equals("passPriority")) {
                @SuppressWarnings("unchecked") var offer = next.prompt.get("optionalDecline") instanceof Map<?, ?> value
                        ? (Map<String, Object>) value : null;
                if (!action.equals("cancel") || !(next.input instanceof InputPayMana) || offer == null
                        || !finiteStackYield.expectedNegative(offer)) finiteStackYield.revoke("manual-action");
            }
            Long stackVersion = null;
            if (request.has("stackInterruptionVersion")) {
                var supplied = request.get("stackInterruptionVersion");
                try {
                    if (!action.equals("passPriority") || supplied == null || !supplied.isJsonPrimitive()
                            || !supplied.getAsJsonPrimitive().isNumber()) throw new ArithmeticException();
                    stackVersion = supplied.getAsBigDecimal().longValueExact();
                    if (stackVersion < 0 || !permitsStackPass(next, stackVersion)) throw new ArithmeticException();
                } catch (ArithmeticException | NumberFormatException invalid) {
                    throw new IllegalArgumentException("The stack changed. Review the current effects before continuing.");
                }
            }
            PriorityAvailabilityLease availabilityLease = action.equals("passIfNoResponse") ? admitNoResponsePass(next) : null;
            String yieldToken = "";
            if (action.equals("passUntilPublicAction")) {
                var supplied = request.get("yieldToken");
                if (supplied == null || !supplied.isJsonPrimitive() || !supplied.getAsJsonPrimitive().isString()
                        || supplied.getAsString().isEmpty())
                    throw new IllegalArgumentException("The table has changed. Review the current decision before passing for now.");
                yieldToken = supplied.getAsString();
            }
            if (action.equals("passUntilPublicAction") && (!next.kind.equals("input")
                    || !Objects.equals(next.prompt.get("quietYieldToken"), yieldToken) || !permitsQuietYield(next, yieldToken)))
                throw new IllegalArgumentException("The table has changed. Review the current decision before passing for now.");
            if (!next.kind.equals("input")) {
                if (!decisionOwnerCurrent(next))
                    throw new IllegalArgumentException("That choice has changed. Use the current prompt.");
                validateDialog(next, request);
                table.invalidateUndo("accepted-choice");
                if (playerDriven) table.tempo.activity(viewer.getId());
                pending = null;
                markBusy(next);
                next.response.complete(request.deepCopy());
                return latest;
            }
            CardView card = null;
            CardView attacker = null;
            PlayerView target = null;
            String placementAbility = null;
            Integer placementHandId = null;
            SourceActions.Catalog sourceCatalog = null;
            SourceActions.Action sourceAction = null;
            Player invocationActor = null;
            ManaOutputChoice manaOutput = ManaOutputChoice.parse(request.get("manaOutput"));
            if (manaOutput != null && !action.equals("useSourceAction"))
                throw new IllegalArgumentException("A mana output belongs to an exact current source action");
            switch (action) {
                case "choose" -> { /* The entire immutable batch was validated before changing any consent or input state. */ }
                case "autoPayOptionalPayment" -> {
                    if (!(next.input instanceof InputPayMana mana) || !sourceInputCurrent(next)
                            || !currentOptionalPayment(next, string(request, "offerId"))
                            || !(next.prompt.get("optionalPaymentSupport") instanceof Map<?, ?> support)
                            || !Boolean.TRUE.equals(support.get("canAutoPay")) || OptionalManaPayment.witness(mana) == null)
                        throw new IllegalArgumentException("Automatic payment is not available for this current optional cost");
                }
                case "spendPoolMana" -> {
                    if (!(next.input instanceof InputPayMana mana)) throw new IllegalArgumentException("Mana can only pay the current payment");
                    String color = string(request, "manaColor");
                    if (!List.of("W", "U", "B", "R", "G", "C").contains(color)
                            || !next.poolManaColors.contains(color))
                        throw new IllegalArgumentException("That pool mana cannot pay this cost");
                }
                case "ok", "passIfNoResponse", "passUntilPublicAction" -> { if (!okEnabled) throw new IllegalArgumentException("Continue is not available"); }
                case "passPriority" -> {
                    if (!(next.input instanceof InputPassPriority priority) || !priority.isPriorityActive() || !okEnabled)
                        throw new IllegalArgumentException("Passing priority is not available");
                }
                case "priorityPassTurn" -> {
                    String alternative = "passTurn";
                    if (!cancelEnabled || !Objects.equals(next.prompt.get("priorityAlternative"), alternative)
                            || !priorityAlternative(next.input).equals(alternative))
                        throw new IllegalArgumentException("That priority action changed. Use the current decision.");
                }
                case "cancel" -> { if (!cancelEnabled) throw new IllegalArgumentException("Cancel is not available"); }
                case "attackAll" -> { if (!(next.input instanceof InputAttack)) throw new IllegalArgumentException("Not declaring attackers"); }
                case "card" -> {
                    card = next.handles.cards.get(string(request, "key"));
                    if (card == null) throw new IllegalArgumentException("Card is not visible in this prompt");
                    if (!currentSelectionCard(next.input, card))
                        throw new IllegalArgumentException("That card cannot be selected for this choice");
                }
                case "useSourceAction" -> {
                    if (!sourceInputCurrent(next)) throw new IllegalArgumentException("Source actions are not available in this decision");
                    invocationActor = next.input instanceof InputPayMana payment ? payment.getPayer() : human.getPlayer();
                    sourceCatalog = next.sourceActions.get(string(request, "key"));
                    String actionId = string(request, "actionId");
                    if (sourceCatalog != null) sourceAction = sourceCatalog.actions().stream()
                            .filter(candidate -> candidate.id().equals(actionId)).findFirst().orElse(null);
                    // IPC validation reads only the scoped cache. Live source
                    // resolution and canPlay run on the owned input thread.
                    if (sourceAction == null || sourceCatalog.version() != sourceActionVersion.get())
                        throw new IllegalArgumentException("That source action is no longer available. Read the current card again.");
                    // Read-only validation precedes consuming the decision or
                    // touching express choices, mana, or the physical source.
                    if (manaOutput != null) manaOutput.choicesFor(sourceAction.ability());
                }
                case "useHandPlacement" -> {
                    if (!(next.input instanceof InputPassPriority) || human.getInputQueue().getInput() != next.input
                            || closed || viewer.getHasLost() || game.isGameOver())
                        throw new IllegalArgumentException("Use a hand-placement option during your current priority");
                    var abilityId = request.get("abilityId");
                    if (abilityId == null || !abilityId.isJsonPrimitive() || !abilityId.getAsJsonPrimitive().isString()
                            || abilityId.getAsString().isBlank()) throw new IllegalArgumentException("Choose an available hand-placement ability");
                    var hand = next.handles.cards.get(string(request, "handKey"));
                    if (hand == null || hand.getZone() != ZoneType.Hand || !viewer.getCards(ZoneType.Hand).contains(hand)
                            || !human.canUseHandPlacement(abilityId.getAsString(), hand.getId()))
                        throw new IllegalArgumentException("That hand-placement option is no longer available");
                    placementAbility = abilityId.getAsString();
                    placementHandId = hand.getId();
                }
                case "attack" -> {
                    if (!(next.input instanceof InputAttack)) throw new IllegalArgumentException("Not declaring attackers");
                    attacker = next.handles.cards.get(string(request, "attackerKey"));
                    String defender;
                    if (request.has("defenderPlayerId") && !request.has("defenderKey")) {
                        int playerId = exactInt(string(request, "defenderPlayerId"));
                        target = game.getView().getPlayers().stream().filter(p -> p.getId() == playerId).findFirst().orElseThrow();
                        defender = "player:" + playerId;
                    } else {
                        card = next.handles.cards.get(string(request, "defenderKey"));
                        defender = card == null || request.has("defenderPlayerId") ? "" : "card:" + card.getId();
                    }
                    if (attacker == null || !next.handles.attackPairs.contains(attacker.getId() + ":" + defender))
                        throw new IllegalArgumentException("That creature cannot attack this defender");
                }
                case "block" -> {
                    if (!(next.input instanceof InputBlock)) throw new IllegalArgumentException("Not declaring blockers");
                    attacker = next.handles.cards.get(string(request, "attackerKey"));
                    card = next.handles.cards.get(string(request, "blockerKey"));
                    if (attacker == null || card == null || !next.handles.blockPairs.contains(attacker.getId() + ":" + card.getId()))
                        throw new IllegalArgumentException("That creature cannot block this attacker");
                }
                case "player" -> {
                    int playerId = exactInt(string(request, "playerId"));
                    if (isSelectionInput(next.input) && !next.players.contains(playerId))
                        throw new IllegalArgumentException("That player is not selectable in this decision");
                    if (next.input instanceof InputSelectManyBase<?>) {
                        // A generic rules list may retain a registered player
                        // outside the live-player view. Its actual membership
                        // below remains the authority for this choice.
                        Player player = game.getPlayer(playerId);
                        target = player == null ? null : player.getView();
                    } else {
                        target = game.getView().getPlayers().stream().filter(p -> p.getId() == playerId).findFirst().orElseThrow();
                    }
                    if (!currentSelectionPlayer(next.input, target))
                        throw new IllegalArgumentException("That player is not selectable in this decision");
                }
                default -> throw new IllegalArgumentException("Unknown match action");
            }
            CardView chosenCard = card;
            CardView chosenAttacker = attacker;
            PlayerView chosenPlayer = target;
            String chosenPlacementAbility = placementAbility;
            Integer chosenPlacementHandId = placementHandId;
            String chosenYieldToken = yieldToken;
            SourceActions.Catalog chosenSourceCatalog = sourceCatalog;
            SourceActions.Action chosenSourceAction = sourceAction;
            Player chosenInvocationActor = invocationActor;
            List<Card> chosenHandReductionCards = handReductionCards;
            Long chosenStackVersion = stackVersion;
            String chosenFiniteGrant = automaticGrant;
            Long chosenCombatVersion = next.input instanceof InputAttack || next.input instanceof InputBlock ? sourceActionVersion.get() : null;
            Long chosenPaymentVersion = action.equals("autoPayOptionalPayment") ? sourceActionVersion.get() : null;
            table.invalidateUndo("accepted-action");
            if (next.input instanceof InputPassPriority && Set.of("card", "useSourceAction", "useHandPlacement").contains(action))
                table.stackInterruption.action();
            if (playerDriven) table.tempo.activity(viewer.getId());
            if (next.input instanceof InputAttack || next.input instanceof InputBlock) combatChoices.invalidate();
            pending = null;
            inputActionQueued = true;
            markBusy(next);
            HeadlessPlatform.later(() -> {
                boolean restorePriority = false;
                try {
                    if (closed || conceded || viewer.getHasLost() || game.isGameOver() || human.getInputQueue().getInput() != next.input
                            || human.getInputProxy().getInput() != next.input) return;
                    // Admission intentionally queued this action. Recheck the
                    // exact confirmation's own flag without the !queued gate,
                    // and never restore an already completed question's scope.
                    if ((action.equals("ok") || action.equals("cancel")) && next.input instanceof InputConfirm confirmation
                            && !confirmation.isConfirmationActive()) return;
                    switch (action) {
                        case "choose" -> restorePriority = !(next.input instanceof InputSelectHandSizeDiscard discard)
                                || !discard.submitSelection(next.handReductionOffer, chosenHandReductionCards);
                        case "autoPayOptionalPayment" -> {
                            var input = (InputPayMana) next.input;
                            var step = Objects.equals(chosenPaymentVersion, sourceActionVersion.get())
                                    && currentOptionalPayment(next, string(request, "offerId"))
                                    ? OptionalManaPayment.witness(input) : null;
                            if (step == null || !step.apply(input)) restorePriority = true;
                        }
                        case "spendPoolMana" -> {
                            byte color = ManaAtom.fromName(string(request, "manaColor"));
                            if (((InputPayMana) next.input).getUsablePoolManaColors().contains(color)) human.useMana(color);
                            else restorePriority = true;
                        }
                        case "ok" -> human.selectButtonOk();
                        case "passPriority" -> {
                            synchronized (gate) {
                                if (chosenFiniteGrant != null) refreshFiniteStackYield();
                                restorePriority = chosenStackVersion != null && !permitsStackPass(next, chosenStackVersion)
                                        || chosenFiniteGrant != null && (!finiteStackYield.active() || !finiteStackYield.id().equals(chosenFiniteGrant));
                                if (!restorePriority) {
                                    ((InputPassPriority) next.input).passPriority();
                                    if (chosenFiniteGrant != null && !((InputPassPriority) next.input).isPriorityActive()) finiteStackYield.passed();
                                }
                            }
                        }
                        case "passIfNoResponse" -> {
                            synchronized (gate) {
                                restorePriority = !noResponseLeaseCurrent(next, availabilityLease);
                                if (!restorePriority) ((InputPassPriority) next.input).passPriority();
                            }
                        }
                        case "priorityPassTurn" -> restorePriority = !((InputPassPriority) next.input).passTurn();
                        case "passUntilPublicAction" -> {
                            synchronized (gate) {
                                // Recheck on the owned input thread. A queued
                                // permission must never consume a changed input.
                                restorePriority = !permitsQuietYield(next, chosenYieldToken);
                                if (!restorePriority) ((InputPassPriority) next.input).passPriority();
                            }
                        }
                        case "cancel" -> human.selectButtonCancel();
                        case "attackAll" -> human.alphaStrike();
                        case "card" -> {
                            restorePriority = !currentSelectionCard(next.input, chosenCard);
                            if (restorePriority) showCurrentSelection(next.input);
                            else if (!restorePriority) human.selectCard(chosenCard, null, CARD_CLICK);
                        }
                        case "useSourceAction" -> {
                            synchronized (gate) {
                                restorePriority = !sourceActionCurrent(next, chosenSourceCatalog, chosenSourceAction);
                                if (!restorePriority) {
                                    var ability = chosenSourceAction.invocation(chosenInvocationActor).ability();
                                    var output = manaOutput == null ? null : ManaProductionProjection.outputChoices(ability, manaOutput.colors());
                                    restorePriority = manaOutput != null && output == null;
                                    if (!restorePriority) restorePriority = !(next.input instanceof InputPayMana payment
                                            ? payment.selectAbility(ability, output)
                                            : ((InputPassPriority)next.input).selectAbility(ability, output));
                                }
                            }
                        }
                        case "useHandPlacement" -> restorePriority = !human.useHandPlacement(chosenPlacementAbility, chosenPlacementHandId);
                        case "block" -> {
                            restorePriority = chosenCombatVersion == null || chosenCombatVersion != sourceActionVersion.get()
                                    || !human.getInputProxy().assignBlock(next.combatSequence, chosenAttacker, chosenCard);
                        }
                        case "attack" -> {
                            restorePriority = chosenCombatVersion == null || chosenCombatVersion != sourceActionVersion.get()
                                    || !human.getInputProxy().assignAttack(next.combatSequence, chosenAttacker,
                                    chosenPlayer != null ? chosenPlayer : chosenCard);
                        }
                        case "player" -> {
                            restorePriority = !currentSelectionPlayer(next.input, chosenPlayer);
                            if (restorePriority) showCurrentSelection(next.input);
                            else if (!restorePriority) human.selectPlayer(chosenPlayer, null);
                        }
                    }
                } finally {
                    synchronized (gate) {
                        inputActionQueued = false;
                        // A late engine recheck may revoke this exact option. Keep
                        // the unanswered input usable; never choose a replacement.
                        if (restorePriority && !closed && !conceded && !viewer.getHasLost() && !game.isGameOver()
                                && (!action.equals("passIfNoResponse") || pending == null || pending == next)
                                && human.getInputQueue().getInput() == next.input && human.getInputProxy().getInput() == next.input) {
                            pending = next;
                            notices.add(action.equals("passUntilPublicAction")
                                    ? "The table changed. Passing for now stopped; review the current decision."
                                    : action.equals("passIfNoResponse") ? "Available responses changed. Auto stopped; review the current decision."
                                    : chosenStackVersion != null ? "The stack changed. Resolve these stopped; review the current effects."
                                    : chosenFiniteGrant != null ? "Finite yielding stopped; review the current effects."
                                    : action.equals("useSourceAction") ? "That source action changed. Read the current card again."
                                    : action.equals("autoPayOptionalPayment") ? "Automatic payment stopped. Review the current cost and mana sources."
                                    : action.equals("choose") ? "Your hand changed. Review the current cards before discarding."
                                    : action.equals("card") || action.equals("player") ? "That target changed. Use the current choice."
                                    : action.startsWith("priority") ? "That priority action changed. Use the current decision."
                                    : "That hand-placement option is no longer available. Use the current prompt.");
                            while (notices.size() > 12) notices.remove(0);
                        }
                    }
                    if (restorePriority) {
                        if ((next.input instanceof InputAttack || next.input instanceof InputBlock)
                                && human.getInputQueue().getInput() == next.input && human.getInputProxy().getInput() == next.input)
                            next.input.showMessageInitial();
                        publishInput();
                    }
                }
            });
            return latest;
        }
    }

    private PriorityAvailabilityLease admitNoResponsePass(Pending current) {
        var captured = current.publishedDecision;
        if (!Boolean.TRUE.equals(current.prompt.get("canAutoPass")) || !canAutoPass(current.input)
                || !sourceInputCurrent(current) || !decisionCaptureCurrent(current, captured))
            throw new IllegalArgumentException("This response window needs your decision");
        return new PriorityAvailabilityLease((InputPassPriority) current.input,
                human.getInputProxy().getInputSequence(), captured.sourceVersion());
    }

    private boolean noResponseLeaseCurrent(Pending current, PriorityAvailabilityLease lease) {
        // Admission consumes the publication via markBusy. Its own view revision
        // is not a rules change, so retain the certified input/resource stamp
        // separately and recheck it without reviving the consumed capture.
        return lease != null && lease.input() == current.input && inputActionQueued && pending == null
                && lease.inputSequence() == human.getInputProxy().getInputSequence()
                && lease.sourceVersion() == sourceActionVersion.get() && inputOwnerCurrent(lease.input())
                && canAutoPass(lease.input());
    }

    private boolean currentTargetCard(InputSelectTargets input, CardView view) {
        Card card = sourceCard(view);
        return input.isTargetSelectionActive() && card != null && card.getView() == view && input.canSelectCard(card);
    }

    private List<Card> handReductionSelection(Pending current, JsonObject request) {
        if (!(current.input instanceof InputSelectHandSizeDiscard discard) || current.handReductionOffer == null
                || !selectionInputCurrent(current) || !discard.isOfferCurrent(current.handReductionOffer))
            throw new IllegalArgumentException("That hand choice has changed. Use the current prompt.");
        var values = request.get("choices");
        if (values == null || !values.isJsonArray()
                || values.getAsJsonArray().size() != current.handReductionOffer.discardCount())
            throw new IllegalArgumentException("Choose the required number of cards to discard");
        var selected = new ArrayList<Card>();
        var indices = new HashSet<Integer>();
        for (var value : values.getAsJsonArray()) {
            int index;
            try {
                if (!value.isJsonPrimitive() || !value.getAsJsonPrimitive().isNumber()) throw new ArithmeticException();
                index = value.getAsBigDecimal().intValueExact();
            } catch (ArithmeticException | NumberFormatException invalid) {
                throw new IllegalArgumentException("Invalid or duplicate discard choice");
            }
            if (index < 0 || index >= current.handReductionOffer.cards().size() || !indices.add(index))
                throw new IllegalArgumentException("Invalid or duplicate discard choice");
            selected.add(current.handReductionOffer.cards().get(index));
        }
        if (!discard.acceptsSelection(current.handReductionOffer, selected))
            throw new IllegalArgumentException("That hand choice has changed. Use the current prompt.");
        return List.copyOf(selected);
    }

    private boolean currentTargetPlayer(InputSelectTargets input, PlayerView view) {
        Player player = view == null ? null : game.getPlayer(view);
        return input.isTargetSelectionActive() && player != null && player.getView() == view
                && !player.hasLost() && game.getPlayers().contains(player) && input.canSelectPlayer(player);
    }

    private boolean currentSelectionCard(Input input, CardView view) {
        if (input instanceof InputSelectTargets targets) return currentTargetCard(targets, view);
        if (!(input instanceof InputSelectManyBase<?> many)) return true;
        Card card = view == null ? null : human.getCard(view);
        // Generic list choices may own sideboard or disclosed cards. Their
        // concrete membership, not target visibility/zone rules, grants clicks.
        return card != null && card.getView() == view && many.canSelectEntity(card);
    }

    private boolean currentSelectionPlayer(Input input, PlayerView view) {
        if (input instanceof InputSelectTargets targets) return currentTargetPlayer(targets, view);
        if (!(input instanceof InputSelectManyBase<?> many)) return true;
        Player player = view == null ? null : game.getPlayer(view);
        return player != null && player.getView() == view && many.canSelectEntity(player);
    }

    private void showCurrentSelection(Input input) {
        if (!selectionInputActive(input) || human.getInputQueue().getInput() != input
                || human.getInputProxy().getInput() != input) return;
        if (input instanceof InputSelectTargets targets) targets.showMessage();
        else if (input instanceof InputSelectManyBase<?> many) many.showMessage();
    }

    private Map<String, Object> undoProjection(Pending prompt) {
        boolean current = !human.isExternallyAutomated() && prompt != null
                && prompt.input instanceof InputPassPriority && sourceInputCurrent(prompt);
        return MatchUndo.project(game, viewer.getId(), current ? prompt.id : null, card -> semanticCardId(card.getView()));
    }

    void refreshUndoProjection() {
        var undo = undoProjection(pending);
        if (Objects.equals(latest.get("undo"), undo)) return;
        var next = new LinkedHashMap<>(latest);
        next.put("revision", ++revision); next.put("undo", undo);
        latest = freezePublishedView(next);
    }

    Map<String, Object> committedView() { return latest; }
    void retainCommittedView(Map<String, Object> previous) { latest = freezePublishedView(new LinkedHashMap<>(previous)); }

    void reconcileUndo(ReversibleManaAction.Restoration restored) {
        sourceActionVersion.incrementAndGet();
        quietYield.invalidate();
        finiteStackYield.revoke("action-restored");
        if (pending != null) {
            pending.sourceActions.clear(); pending.additionalCards.clear(); pending.sourceQuery = null;
            pending.publishedDecision = null; pending.poolManaColors.clear();
            if (viewer.getId() == restored.actorId()) pending = null;
        }
        Player actor = game.getRegisteredPlayers().stream().filter(player -> player.getId() == restored.actorId()).findFirst().orElse(null);
        activity.restored(actor == null ? null : actor.getView(), restored.executionId());
        if (actor != null) history.restored(actor.getId(), restored.executionId(), forge.game.event.ManaPaymentReceipt.pool(actor));
    }

    private Map<String, Object> undoAction(Pending next, JsonObject request, boolean playerDriven) {
        var reversal = game.getReversibleManaAction();
        String offer = string(request, "offerId"), action = string(request, "actionId");
        long version;
        try {
            var supplied = request.get("undoBarrierVersion");
            if (supplied == null || !supplied.isJsonPrimitive() || !supplied.getAsJsonPrimitive().isNumber())
                throw new ArithmeticException();
            version = supplied.getAsBigDecimal().longValueExact();
            if (version < 0) throw new ArithmeticException();
        } catch (ArithmeticException | NumberFormatException invalid) {
            throw new IllegalArgumentException("That Undo offer is no longer current.");
        }
        if (!playerDriven || !(next.input instanceof InputPassPriority) || !sourceInputCurrent(next)
                || !reversal.validate(offer, action, version, human.getPlayer()))
            throw new IllegalArgumentException("That Undo offer is no longer current.");
        pending = null; inputActionQueued = true; markBusy(next);
        HeadlessPlatform.later(() -> restoreUndo(next, offer, action, version));
        return latest;
    }

    private void restoreUndo(Pending next, String offer, String action, long version) {
        synchronized (gate) {
            table.publishUndo(() -> {
            boolean completed = false;
            try {
                boolean current = !closed && !conceded && !viewer.getHasLost() && !game.isGameOver()
                        && human.getInputQueue().getInput() == next.input && human.getInputProxy().getInput() == next.input
                        && ((InputPassPriority) next.input).isPriorityActive();
                var reversal = game.getReversibleManaAction();
                if (current && reversal.restore(offer, action, version, human.getPlayer()) == ReversibleManaAction.Result.APPLIED)
                    table.restoredUndo(reversal.lastRestoration());
                else if (!closed && !conceded) notices.add("Undo expired. The game has moved on; no action was reversed.");
                completed = true;
            } finally {
                inputActionQueued = false;
                if (completed && !closed && !conceded && !viewer.getHasLost() && !game.isGameOver()
                        && human.getInputQueue().getInput() == next.input && human.getInputProxy().getInput() == next.input) {
                    // Keep the waiting input/tempo episode, but allocate a fresh
                    // decision and source handles for the restored live board.
                    pending = null;
                    if (!human.refreshRestoredPriority((InputPassPriority) next.input))
                        throw new IllegalStateException("The restored priority input changed before publication");
                    next.input.showMessageInitial();
                    publishInput();
                }
            }
            });
        }
    }

    private boolean currentOptionalPayment(Pending current, String offerId) {
        if (!(current.input instanceof InputPayMana payment) || !payment.isPaymentActive()
                || !(current.prompt.get("optionalDecline") instanceof Map<?, ?> advertised)
                || !Objects.equals(advertised.get("offerId"), offerId)) return false;
        var live = ResolutionBatchProjection.optional(payment, viewer, this::semanticCardId, current.executionId, executions.frame());
        return live != null && live.entrySet().stream().allMatch(entry -> Objects.equals(advertised.get(entry.getKey()), entry.getValue()));
    }

    private Map<String, Object> grantFiniteStackYield(JsonObject request) {
        String grantId = string(request, "grantId"), decisionId = string(request, "promptId");
        if (grantId.isBlank() || grantId.length() > 256 || grantId.chars().anyMatch(Character::isISOControl))
            throw new IllegalArgumentException("A finite yield needs a fresh identity");
        var node = request.get("executionIds");
        if (node == null || !node.isJsonArray() || node.getAsJsonArray().isEmpty() || node.getAsJsonArray().size() > FiniteStackYield.MAXIMUM_MEMBERS)
            throw new IllegalArgumentException("A finite yield needs a bounded current queue");
        var supplied = node.getAsJsonArray();
        var members = new ArrayList<String>();
        for (var value : supplied) {
            if (!value.isJsonPrimitive() || !value.getAsJsonPrimitive().isString() || value.getAsString().isBlank()
                    || value.getAsString().length() > 256 || value.getAsString().chars().anyMatch(Character::isISOControl))
                throw new IllegalArgumentException("A finite yield needs exact current executions");
            members.add(value.getAsString());
        }
        if (new HashSet<>(members).size() != members.size()) throw new IllegalArgumentException("A finite yield cannot repeat an execution");
        long action = finiteYieldVersion(request, "stackActionVersion"), choice = finiteYieldVersion(request, "resolutionChoiceVersion");
        if (finiteStackYield.repeated(grantId, decisionId, members, action, choice)) return latest;
        if (priorityContinuation.accepted()) throw new IllegalArgumentException("Withdraw standing Auto before resolving a finite queue");
        Pending current = pending;
        var live = liveStackWitness();
        if (request.has("expectedTask") && !string(request, "expectedTask").equals("priority")
                || current == null || !current.id.equals(decisionId) || !(current.input instanceof InputPassPriority)
                || !sourceInputCurrent(current) || !Boolean.TRUE.equals(current.prompt.get("okEnabled"))
                || live == null || live.isEmpty() || live.size() != members.size()
                || !new HashSet<>(live.stream().map(FiniteStackWitness.Member::executionId).toList()).equals(new HashSet<>(members))
                || action < 0 || choice < 0 || action != table.stackInterruption.actionVersion() || choice != resolutionChoiceVersion)
            throw new IllegalArgumentException("The current stack or decision changed before finite yielding");
        finiteStackYield.begin(grantId, decisionId, members, action, choice, game.getPhaseHandler().getTurn(), game.getPhaseHandler().getPhase().name(), live);
        executions.finiteGrant(grantId, members);
        activity.finiteGrant(grantId, members);
        table.publish(); return latest;
    }

    private Map<String, Object> grantPriorityContinuation(JsonObject request) {
        var rawMode = string(request, "mode");
        PriorityContinuation.Mode mode = switch (rawMode) {
            case "NoResponse" -> PriorityContinuation.Mode.NO_RESPONSE;
            case "Quiet" -> PriorityContinuation.Mode.QUIET;
            default -> throw new IllegalArgumentException("Choose a supported priority continuation policy");
        };
        var rawPhases = request.get("phaseStops");
        if (rawPhases == null || !rawPhases.isJsonArray()) throw new IllegalArgumentException("Priority phase stops are required");
        var phases = new ArrayList<String>();
        for (var phase : rawPhases.getAsJsonArray()) {
            if (!phase.isJsonPrimitive() || !phase.getAsJsonPrimitive().isString()) throw new IllegalArgumentException("Invalid priority phase stop");
            phases.add(phase.getAsString());
        }
        var instruction = new PriorityContinuation.Instruction(finiteYieldVersion(request, "sequence"),
                string(request, "grantId"), mode, phases, string(request, "quietYieldToken"));
        if (priorityContinuation.repeated(instruction)) { refreshContinuationProjection(); return latest; }
        Pending current = pending;
        if (human.isExternallyAutomated() && mode == PriorityContinuation.Mode.NO_RESPONSE
                && (closed || human.getPlayer().hasLost() || game.isGameOver())) throw new AutomatedPriorityControlRetired();
        if (finiteStackYield.active()) throw new IllegalArgumentException("Withdraw the finite queue before enabling standing Auto");
        if (!priorityObservation.registered() || priorityObserverOverflowed()) throw new IllegalArgumentException("Observe this table before enabling Auto");
        if (request.has("expectedTask") && !string(request, "expectedTask").equals("priority"))
            throw new IllegalArgumentException("That priority decision changed before enabling Auto");
        if (current == null || !current.id.equals(string(request, "promptId"))
                || !(current.input instanceof InputPassPriority) || !sourceInputCurrent(current)) {
            if (human.isExternallyAutomated() && mode == PriorityContinuation.Mode.NO_RESPONSE) throw new AutomatedPriorityControlRetired();
            throw new IllegalArgumentException("That priority decision changed before enabling Auto");
        }
        if (!okEnabled) throw new IllegalArgumentException("That priority decision changed before enabling Auto");
        if (mode == PriorityContinuation.Mode.QUIET && (!Objects.equals(current.prompt.get("quietYieldToken"), instruction.quietYieldToken())
                || !permitsQuietYield(current, instruction.quietYieldToken())))
            throw new IllegalArgumentException("The public table changed before enabling Quiet Auto");
        priorityContinuation.begin(instruction);
        synchronizeExternalPriorityAvailability();
        if (human.isExternallyAutomated() && mode == PriorityContinuation.Mode.NO_RESPONSE
                && human.refreshExternalPriorityAvailability((InputPassPriority)current.input)
                && pending == current && sourceInputCurrent(current)) {
            // The control receipt must include this actual completed scan,
            // even when its first automatic pass could elide a priority hop.
            publishInputInState(true);
        }
        refreshContinuationProjection(); queuePriorityContinuation(); return latest;
    }

    private static long finiteYieldVersion(JsonObject request, String key) {
        var supplied = request.get(key);
        try {
            if (supplied == null || !supplied.isJsonPrimitive() || !supplied.getAsJsonPrimitive().isNumber()) throw new ArithmeticException();
            long value = supplied.getAsBigDecimal().longValueExact();
            if (value < 0) throw new ArithmeticException();
            return value;
        } catch (ArithmeticException | NumberFormatException invalid) {
            throw new IllegalArgumentException("A finite yield needs the current provider guards");
        }
    }

    private static String priorityAlternative(Input input) {
        if (!(input instanceof InputPassPriority priority)) return "none";
        return priority.canPassTurn() ? "passTurn" : "none";
    }

    private static void projectPriorityAlternative(Map<String, Object> prompt, Input input) {
        String alternative = priorityAlternative(input);
        prompt.put("priorityAlternative", alternative);
        if (input instanceof InputPassPriority && alternative.equals("none")) {
            prompt.put("cancel", "");
            prompt.put("cancelEnabled", false);
        }
    }

    private static String semanticTask(Pending prompt) {
        if (!prompt.kind.equals("input"))
            return prompt.kind.equals("text") && Boolean.TRUE.equals(prompt.prompt.get("numeric")) ? "number" : prompt.kind;
        Input input = prompt.input;
        if (input instanceof InputConfirmMulligan) return "openingHand";
        if (input instanceof InputPassPriority) return "priority";
        if (input instanceof InputPayMana) return "mana";
        if (input instanceof InputAttack) return "attack";
        if (input instanceof InputBlock) return "block";
        if (input instanceof InputSelectHandSizeDiscard && prompt.handReductionOffer != null) return "choice";
        if (input instanceof InputSelectTargets || input instanceof InputSelectManyBase<?> || input instanceof InputLondonMulligan)
            return "selection";
        return "confirmation";
    }

    /** Priority preferences never consume an input, activate an ability, or traverse a running board. */
    private Map<String, Object> setAbilityAutoPass(JsonObject request) {
        if (closed || conceded || viewer.getHasLost() || game.isGameOver()) throw new IllegalArgumentException("This match has ended");
        var value = request.get("ignored");
        if (value == null || !value.isJsonPrimitive() || !value.getAsJsonPrimitive().isBoolean())
            throw new IllegalArgumentException("Choose whether to pass for this ability");
        boolean ignored = value.getAsBoolean();
        var requestedAbility = request.get("abilityId");
        if (requestedAbility == null || !requestedAbility.isJsonPrimitive() || !requestedAbility.getAsJsonPrimitive().isString()
                || requestedAbility.getAsString().isBlank()) throw new IllegalArgumentException("Choose an available ability");
        String abilityId = requestedAbility.getAsString();
        Pending current = pending;
        if (ignored && (current == null || !current.id.equals(string(request, "promptId"))
                || !(current.input instanceof InputPassPriority) || human.getInputQueue().getInput() != current.input))
            throw new IllegalArgumentException("That choice has changed. Use the current prompt.");
        if (!human.setPriorityAbilityIgnored(abilityId, ignored))
            throw new IllegalArgumentException("That ability is no longer available");

        // Preserve the published board and prompt-scoped card handles. Undo is also
        // available during another player's priority or while the game is resolving.
        var next = new LinkedHashMap<>(latest);
        next.put("revision", ++revision);
        next.put("ignoredPriorityAbilities", priorityAbilities(human.getIgnoredPriorityAbilities(), current));
        if (current != null && current.input instanceof InputPassPriority) {
            var prompt = new LinkedHashMap<>(current.prompt);
            prompt.put("canAutoPass", canAutoPass(current.input));
            prompt.put("responseAvailability", responseAvailability(current.input).name());
            prompt.put("priorityAbilities", priorityAbilities(human.getPriorityAbilities(), current));
            current.prompt = prompt;
            next.put("prompt", prompt);
        }
        latest = freezePublishedView(next);
        if (priorityContinuation.accepted()) {
            // The preference updates the controller's existing completed scan.
            // Its newly eligible window must re-enter the same authority-owned
            // dispatcher without waiting for another UI command or board event.
            refreshContinuationProjection(); queuePriorityContinuation();
        }
        return latest;
    }

    private List<Map<String, Object>> priorityAbilities(List<PlayerControllerHuman.PriorityAbility> abilities, Pending prompt) {
        return priorityAbilities(abilities, prompt, prompt == null ? null : prompt.handles);
    }
    private List<Map<String, Object>> priorityAbilities(List<PlayerControllerHuman.PriorityAbility> abilities, Pending prompt, DecisionHandles handles) {
        return abilities.stream().<Map<String, Object>>map(ability -> {
            String sourceKey = prompt == null ? "" : handles.cards.entrySet().stream()
                    .filter(entry -> entry.getValue().getId() == ability.sourceCardId())
                    .map(Map.Entry::getKey).findFirst().orElse("");
            var handKeys = prompt == null || !(prompt.input instanceof InputPassPriority) ? List.<String>of()
                    : handles.cards.entrySet().stream().filter(entry -> entry.getValue().getZone() == ZoneType.Hand
                            && viewer.getCards(ZoneType.Hand).contains(entry.getValue())
                            && ability.eligibleHandCardIds().contains(entry.getValue().getId()))
                    .map(Map.Entry::getKey).toList();
            return map("id", ability.id(), "sourceCardKey", sourceKey, "sourceName", ability.sourceName(),
                    "text", ability.text(), "ignoredUntilNextTurn", ability.ignoredUntilNextTurn(), "isSpell", ability.isSpell(),
                    "eligibleHandKeys", handKeys, "handPlacementLimit", 1);
        }).toList();
    }

    public Map<String, Object> concede(JsonObject request) {
        return legacyProjection(game.getAction().readState(() -> concedeInState(request)));
    }
    private Map<String, Object> concedeInState(JsonObject request) {
        synchronized (gate) {
            requireSession(request);
            if (game.isGameOver() || conceded) return latest;
            table.invalidateUndo("concession");
            concedingInput = pending;
            pending = null;
            conceded = true;
            finiteStackYield.revoke("conceded");
            markBusy(concedingInput);
            // Always enqueue, even when admission runs on a Game thread. The
            // transport/pipe receipt must return before any survivor's reveal
            // acknowledgement or required choice can be requested.
            forge.util.ThreadUtil.invokeInGameThread(() -> game.getAction().withState(this::completeConcession));
            return latest;
        }
    }

    private void completeConcession() {
        try {
            synchronized (gate) { if (closed || error != null || game.isGameOver()) return; }
            // Rules cleanup can wait for another controller. No table gate or
            // transport monitor belongs to this detached rules continuation.
            human.concede();
            synchronized (gate) {
                if (concessionTimedOut && viewer.getHasLost()) table.tempo.lost(viewer.getId());
                table.stopIfNoHumans();
                releaseInput();
            }
            table.publishInput();
            table.publish();
        } catch (Throwable failure) {
            if (!closed && !game.isGameOver()) table.fail(failure);
        } finally {
            synchronized (gate) {
                // A cancelled old dialog must see the actual rules departure,
                // or an explicit table stop, before its waiter resumes.
                if (concedingInput != null)
                    concedingInput.response.completeExceptionally(new CancellationException("Match conceded"));
                concedingInput = null;
                concessionCompletion.complete(null);
            }
        }
    }

    private void requireSession(JsonObject request) {
        if (!id.equals(string(request, "sessionId"))) throw new IllegalArgumentException("This match is no longer active");
        if (error != null) throw new IllegalStateException(error);
    }

    private void markBusy(Pending consumed) {
        if (consumed != null) { consumed.publishedDecision = null; consumed.poolManaColors.clear(); }
        var next = new LinkedHashMap<>(latest);
        next.put("revision", ++revision); next.put("prompt", null); next.put("status", "resolving");
        next.put("publicInspection", null);
        next.put("publicChoice", null);
        next.put("actionSources", List.of());
        next.put("undo", undoProjection(null));
        next.put("players", resolvingPlayers(consumed));
        next.put("playAccesses", PlayAccessProjection.withoutCurrentOffers(next.get("playAccesses")));
        next.put("finiteStackYield", finiteStackYield.frame(table.stackInterruption.actionVersion(), resolutionChoiceVersion));
        next.put("priorityContinuation", priorityContinuation.frame());
        latest = freezePublishedView(next);
        table.refreshDecisionState();
    }

    @SuppressWarnings("unchecked")
    private List<Map<String, Object>> resolvingPlayers(Pending consumed) {
        var players = new ArrayList<Map<String, Object>>();
        for (var previous : (List<Map<String, Object>>) latest.get("players")) {
            var player = new LinkedHashMap<>(previous);
            var zones = new ArrayList<Map<String, Object>>();
            for (var oldZone : (List<Map<String, Object>>) previous.get("zones")) {
                var zone = new LinkedHashMap<>(oldZone);
                var zoneType = ZoneType.valueOf((String) zone.get("name"));
                var retained = new ArrayList<Map<String, Object>>();
                Object top = null;
                for (var oldCard : (List<Map<String, Object>>) oldZone.get("cards")) {
                    boolean hidden = zoneType == ZoneType.Library || zoneType == ZoneType.Hand
                            && !Objects.equals(previous.get("id"), viewer.getId())
                            || zoneType == ZoneType.Exile && Boolean.TRUE.equals(oldCard.get("faceDown"));
                    CardView view = consumed == null ? null : consumed.handles.cards.get(oldCard.get("key"));
                    if (hidden && !visibleOutsideTemporaryDecision(view, zoneType)) continue;
                    var card = new LinkedHashMap<>(oldCard);
                    card.put("key", ""); card.put("selectable", false); card.put("highlighted", false);
                    var frozen = Collections.unmodifiableMap(card);
                    retained.add(frozen);
                    if (oldCard == oldZone.get("topCard")) top = frozen;
                }
                zone.put("cards", List.copyOf(retained));
                if (oldZone.containsKey("topCard")) zone.put("topCard", top);
                zones.add(Collections.unmodifiableMap(zone));
            }
            player.put("zones", List.copyOf(zones));
            players.add(Collections.unmodifiableMap(player));
        }
        return List.copyOf(players);
    }

    private boolean visibleOutsideTemporaryDecision(CardView view, ZoneType zone) {
        if (view == null || !isVisibleInZone(view, zone, viewer)) return false;
        Card current = human.getCard(view);
        if (current == null || !current.isInZone(zone)) return false;
        if (current.mayPlayerLookWithoutTemporary(human.getPlayer())) return true;
        // Preserve the engine's controlled-player viewing relationship without
        // borrowing a temporary peek from that player's completed decision.
        var controller = view.getController();
        return controller != null && viewer.equals(controller.getMindSlaveMaster())
                && (zone == ZoneType.Hand || current.mayPlayerLookWithoutTemporary(current.getController()));
    }

    record PublicDecision(int ownerId, String actionClass) { }

    private Object tempoEpisode() {
        if (publicDecision() == null || game.isGameOver() || inputActionQueued && pending.input != null) return null;
        // A nested ability menu/payment/confirmation must not refund the parent
        // decision when cancelled. Its current input still determines whether a
        // timeout can pass or must allow required-choice grace.
        var root = human.getInputQueue().getRootInput();
        return root != null ? root : pending;
    }
    void observeTempo() {
        table.tempo.observe(viewer.getId(), tempoEpisode(), pending != null && pending.input instanceof InputPassPriority priority
                && priority.isPriorityActive() && okEnabled);
    }
    public Map<String, Object> tempoPresented(JsonObject request) {
        synchronized (gate) {
            requireSession(request);
            if (finished()) return Map.of("accepted", false);
            return Map.of("accepted", table.tempo.presented(viewer.getId(), string(request, "clockId")));
        }
    }
    void expireTempo(DecisionTempo.Expired expiry) {
        if (viewer.getId() != expiry.player() || tempoEpisode() != expiry.episode()) return;
        if (expiry.outcome() == DecisionTempo.Outcome.WARNING) return;
        var request = new JsonObject(); request.addProperty("sessionId", id);
        if (expiry.outcome() == DecisionTempo.Outcome.LOSS) {
            notices.add("Decision time expired.");
            concessionTimedOut = true;
            concede(request);
        } else {
            request.addProperty("promptId", pending.id); request.addProperty("action", "passPriority");
            action(request, false);
        }
    }

    PublicDecision publicDecision() {
        Pending current = pending;
        if (current == null || closed || error != null || conceded || viewer.getHasLost()) return null;
        String actionClass = current.kind;
        if (current.input != null) {
            Input input = current.input;
            actionClass = input instanceof InputPassPriority ? "priority" : input instanceof InputPayMana ? "mana"
                    : input instanceof InputAttack ? "attack" : input instanceof InputBlock ? "block"
                    : input instanceof InputSelectHandSizeDiscard && current.handReductionOffer != null ? "choice"
                    : input instanceof InputSelectTargets || input instanceof InputSelectEntitiesFromList<?> ? "selection"
                    : input instanceof InputLondonMulligan ? "mulligan" : input instanceof InputConfirm ? "confirm" : "choice";
        }
        return new PublicDecision(viewer.getId(), actionClass);
    }

    Object requiredChoiceEpisode() {
        Pending current = pending;
        if (current == null || closed || error != null || conceded || viewer.getHasLost() || current.input instanceof InputPassPriority) return null;
        return current.input == null ? current : current.input;
    }

    private Map<String, Object> optionalDecline(Pending prompt, MatchExecutions.Frame frame) {
        Object episode = requiredChoiceEpisode();
        if (episode == null) return null;
        Map<String, Object> offer = prompt != null && prompt.input instanceof InputPayMana payment
                && Boolean.TRUE.equals(prompt.prompt.get("cancelEnabled")) && sourceInputCurrent(prompt)
                ? ResolutionBatchProjection.optional(payment, viewer, this::semanticCardId, prompt.executionId, frame) : null;
        if (offer == null && resolutionEpisodes.put(episode, true) == null) resolutionChoiceVersion++;
        if (offer == null) return null;
        var lineage = declineEpisodes.get(episode);
        if (lineage == null) {
            String offerId = inputEpisodes.computeIfAbsent(prompt.input, ignored -> id + ":input:" + UUID.randomUUID());
            lineage = new DeclineLineage(offerId, lastDeclineOfferId);
            declineEpisodes.put(episode, lineage); lastDeclineOfferId = offerId;
        }
        offer.put("offerId", lineage.id()); offer.put("previousOfferId", lineage.previousId());
        return offer;
    }

    private CurrentDecisionProjection.Capture captureDecision(Pending prompt, long boardRevision, long sourceVersion,
                                                              ExecutionTracker.Reference execution, MatchExecutions.Frame frame,
                                                              Map<String, Object> projectedPrompt) {
        if (!decisionOwnerCurrent(prompt) || !table.currentPublication(boardRevision)
                || sourceActionVersion.get() != sourceVersion) return null;
        String decisionId = prompt.id;
        var promptFacts = new LinkedHashMap<String, Object>();
        var automatedFacts = emptyDecisionSemantics();
        var playerChoices = new ArrayList<Integer>();
        var poolColors = new ArrayList<String>();
        projectedPrompt.remove("targetRestrictions");
        boolean selection = isSelectionInput(prompt.input) || selectionDialog(prompt);
        // Residual inputs and plain dialogs retain the same ambient cost
        // classification as selections, copied at this publication boundary.
        var paying = selection ? null : game.costPaymentStack.peek();
        if (!capturePayment(prompt, boardRevision, sourceVersion, frame, promptFacts, automatedFacts, poolColors)) return null;
        if (selection) {
            if (isSelectionInput(prompt.input)) projectedPrompt.remove("playerChoices");
            boolean captured;
            if (prompt.input instanceof InputSelectTargets) {
                projectedPrompt.remove("min"); projectedPrompt.remove("max");
                projectedPrompt.remove("effect"); projectedPrompt.remove("librarySearch");
                captured = captureTargets(prompt, boardRevision, sourceVersion, execution, promptFacts, automatedFacts, playerChoices);
            } else if (prompt.input instanceof InputSelectManyBase<?>) {
                projectedPrompt.remove("manaReduction"); projectedPrompt.remove("counterPayment");
                captured = captureMany(prompt, boardRevision, sourceVersion, promptFacts, automatedFacts, playerChoices);
            } else if (prompt.input instanceof InputConfirm) {
                projectedPrompt.remove("librarySearch");
                captured = captureConfirm(prompt, boardRevision, sourceVersion, promptFacts, automatedFacts);
            } else {
                captured = captureChoice(prompt, boardRevision, sourceVersion, projectedPrompt, automatedFacts);
            }
            if (!captured) return null;
            captureAttachmentDecisionSource(prompt, projectedPrompt, automatedFacts);
        }
        if (!captureNumeric(prompt, boardRevision, sourceVersion, promptFacts, automatedFacts)) return null;
        if (!selection) {
            // A changed ambient part cannot label a still-current response.
            // Preserve that response and its typed facts with unknown context.
            // Read the scalar context after typed queries so a same-entry
            // amount change cannot leave the earlier value in this new cut.
            var base = DecisionSemantics.describeContext(paying);
            automatedFacts.putAll(game.costPaymentStack.peek() == paying ? base
                    : map("intent", "Unknown", "amount", null, "selectionIsCost", false, "counterType", ""));
            if (projectedPrompt.containsKey("counterPayment") || projectedPrompt.containsKey("counterPaymentChoice")) {
                automatedFacts.put("intent", "RemoveCounters"); automatedFacts.put("selectionIsCost", true);
            }
        }
        // Work allowances follow the actual input, including its nested GUI
        // dialogs, rather than each transport prompt UUID.
        Input episodeOwner = prompt.input != null ? prompt.input : human.getInputQueue().getInput();
        if (episodeOwner != null) automatedFacts.put("episodeId", inputEpisodes.computeIfAbsent(episodeOwner,
                ignored -> id + ":input:" + UUID.randomUUID()));
        if (prompt.input instanceof InputAttack || prompt.input instanceof InputBlock)
            automatedFacts.put("episodeId", combatDeclarationId());
        if (prompt.input instanceof InputLondonMulligan) automatedFacts.put("intent", "Discard");
        if (!table.currentPublication(boardRevision) || sourceActionVersion.get() != sourceVersion
                || pending != prompt || !decisionOwnerCurrent(prompt)) return null;
        return new CurrentDecisionProjection.Capture(decisionId, boardRevision, sourceVersion,
                execution == null ? null : execution.id(), execution == null ? null : execution.step(),
                promptFacts, automatedFacts, playerChoices, poolColors);
    }

    /** An announced casting portrait is current reading provenance, not a zone
     * occurrence. Bind only this active Attach operation to the exact portrait
     * already admitted in this publication; generic entity/action guards stay
     * untouched. Old wire readers continue to see Unknown operation semantics. */
    @SuppressWarnings("unchecked")
    private void captureAttachmentDecisionSource(Pending prompt, Map<String, Object> projectedPrompt,
                                                Map<String, Object> automatedFacts) {
        if (!(prompt.input instanceof InputSelectTargets targeting) || !selectionInputCurrent(prompt)) return;
        var ability = targeting.getSpellAbility();
        var host = ability == null ? null : ability.getHostCard();
        if (ability == null || ability.getApi() != ApiType.Attach || host == null || host.isFaceDown()
                || !host.getView().canBeShownTo(viewer) || !(projectedPrompt.get("sourceCard") instanceof Map<?, ?> portrait)
                || Boolean.TRUE.equals(portrait.get("faceDown")) || !Objects.toString(portrait.get("key"), "").isEmpty()
                || Boolean.TRUE.equals(portrait.get("selectable"))) return;
        String sourceId = Objects.toString(portrait.get("visualId"), "");
        if (sourceId.isEmpty()) sourceId = Objects.toString(portrait.get("combatId"), "");
        if (sourceId.isEmpty() || !sourceId.equals(combatIds.id(host.getView()))
                || !(automatedFacts.get("operationId") instanceof Number active)
                || !(automatedFacts.get("operationGraph") instanceof Map<?, ?> graph)
                || !(graph.get("operations") instanceof List<?> nodes)) return;
        var amended = new ArrayList<Map<String, Object>>();
        for (var value : nodes) {
            if (!(value instanceof Map<?, ?> node)) return;
            var copy = new LinkedHashMap<>((Map<String, Object>) node);
            if (Objects.equals(node.get("id"), active.intValue()) && node.get("attachment") instanceof Map<?, ?>
                    && node.get("sources") instanceof Map<?, ?> sources && sources.get("knowledge").equals("Unknown")
                    && sources.get("entities") instanceof List<?> entities && entities.isEmpty())
                copy.put("attachmentSourceCardId", sourceId);
            amended.add(copy);
        }
        var replacement = new LinkedHashMap<>((Map<String, Object>) graph);
        replacement.put("operations", List.copyOf(amended));
        automatedFacts.put("operationGraph", replacement);
    }

    private boolean captureNumeric(Pending prompt, long boardRevision, long sourceVersion,
                                   Map<String, Object> promptFacts, Map<String, Object> automatedFacts) {
        var ability = prompt.announcedAbility;
        if (ability == null) return true;
        if (!prompt.kind.equals("number") || !decisionOwnerCurrent(prompt) || !table.currentPublication(boardRevision)
                || sourceActionVersion.get() != sourceVersion) return false;
        String symbol = prompt.announcedSymbol;
        var facts = NumericDecisionProjection.describe(ability, symbol, human.getPlayer(), this::numericSourceId);
        if (!table.currentPublication(boardRevision) || sourceActionVersion.get() != sourceVersion
                || !decisionOwnerCurrent(prompt) || prompt.announcedAbility != ability
                || !Objects.equals(prompt.announcedSymbol, symbol)) return false;
        // Null is a completed, unavailable source projection. Plain numbers
        // have no numeric key, and must not acquire announcement metadata.
        automatedFacts.put("numeric", facts);
        promptFacts.put("manaInvestment", facts);
        return true;
    }

    private boolean capturePayment(Pending prompt, long boardRevision, long sourceVersion, MatchExecutions.Frame frame,
                                   Map<String, Object> promptFacts, Map<String, Object> automatedFacts, List<String> poolColors) {
        boolean direct = prompt.input instanceof InputPayMana && sourceInputCurrent(prompt);
        boolean nested = prompt.colorPaymentOwner != null && prompt.kind.equals("choice")
                && "colorChoice".equals(prompt.prompt.get("context"))
                && human.getInputQueue().getInput() == prompt.colorPaymentOwner;
        Input owner = direct ? prompt.input : nested ? prompt.colorPaymentOwner : null;
        SpellAbility ability = null;
        Player payer = null;
        ManaCostBeingPaid remaining = null;
        if (owner instanceof InputPayMana payment) {
            ability = payment.getPaidForAbility();
            payer = payment.getPayer();
            // Counted public parts and policy compatibility strings describe
            // this one detached bill, including nested color choices.
            remaining = payment.getRemainingManaCost();
            if (remaining != null) automatedFacts.put("unpaidMana", ManaPaymentFacts.unpaid(remaining));
            if (direct) {
                var provenance = PaymentDecisionProjection.describe(ability, payer, payment.isPaymentMandatory(),
                        payment.isEffectPayment(), this::numericSourceId);
                if (provenance != null) automatedFacts.put("payment", provenance);
                poolColors.addAll(payment.getUsablePoolManaColors().stream().map(MagicColor::toShortString).toList());
                promptFacts.putAll(ManaPaymentFacts.describe(ability, payer, remaining, poolColors, this::semanticCardId));
            }
        } else if (owner instanceof InputSelectCardsForConvokeOrImprovise reduction) {
            ability = reduction.getSpellAbility(); payer = reduction.getPayer();
            remaining = reduction.getRemainingManaCost();
        }
        if (nested && payer != null && remaining != null)
            promptFacts.put("manaPaymentContext", colorPaymentContext(ability, payer, remaining));
        // Also record non-equivalent required choices exactly once when no
        // optional payment is currently offered.
        var declineOffer = optionalDecline(prompt, frame);
        if (declineOffer != null) {
            promptFacts.put("optionalDecline", Collections.unmodifiableMap(new LinkedHashMap<>(declineOffer)));
            var support = OptionalManaPayment.describe((InputPayMana) prompt.input, declineOffer);
            if (support != null) promptFacts.put("optionalPaymentSupport", support);
        }
        return (owner == null || payer != null && remaining != null)
                && table.currentPublication(boardRevision) && pending == prompt && sourceActionVersion.get() == sourceVersion
                && (!direct || sourceInputCurrent(prompt)) && (!nested || human.getInputQueue().getInput() == owner);
    }

    private boolean captureTargets(Pending prompt, long boardRevision, long sourceVersion, ExecutionTracker.Reference execution,
                                   Map<String, Object> promptFacts, Map<String, Object> automatedFacts, List<Integer> playerChoices) {
        if (!(prompt.input instanceof InputSelectTargets targeting) || !selectionInputCurrent(prompt)) return false;
        var ability = targeting.getSpellAbility();
        promptFacts.put("min", targeting.getMinTargets()); promptFacts.put("max", targeting.getMaxTargets());
        var effect = pendingEffect(ability);
        if (effect != null) promptFacts.put("effect", effect);
        if (ability.getTargetRestrictions().canTgtPlayer()) {
            var search = librarySearch(LibrarySearchOffer.targeting(ability), ability);
            if (search != null) promptFacts.put("librarySearch", search);
        }
        playerChoices.addAll(java.util.stream.StreamSupport.stream(game.getPlayers().threadSafeIterable().spliterator(), false)
                .filter(targeting::canSelectPlayer).map(Player::getId).toList());
        promptFacts.put("playerChoices", playerChoices);
        automatedFacts.putAll(DecisionSemantics.describeTargets(ability, game.costPaymentStack.peek(), human.getPlayer(), this::semanticCardId));
        var targets = ability.getTargets();
        var selectedPlayers = java.util.stream.StreamSupport.stream(
                targets.getTargetPlayers().spliterator(), false).map(Player::getId).toList();
        promptFacts.put("targetSelectionProgress", map("selectedCount", targets.size(), "selectedPlayers", selectedPlayers));
        automatedFacts.put("selectedPlayers", selectedPlayers);
        if (!promptFacts.containsKey("librarySearch")) {
            var previous = prompt.publishedDecision;
            Object restrictions = previous != null && previous.matches(prompt.id, boardRevision, sourceVersion,
                    execution == null ? null : execution.id(), execution == null ? null : execution.step())
                    ? previous.promptFacts().get("targetRestrictions") : null;
            if (!(restrictions instanceof List<?>)) restrictions = TargetRestrictionProjection.describe(targeting,
                    game.getCardsIn(ZoneType.Battlefield), human.getPlayer(), selectable::contains, activity::visualId);
            promptFacts.put("targetRestrictions", restrictions);
        }
        return table.currentPublication(boardRevision) && pending == prompt && sourceActionVersion.get() == sourceVersion
                && selectionInputCurrent(prompt);
    }

    private boolean captureMany(Pending prompt, long boardRevision, long sourceVersion,
                                Map<String, Object> promptFacts, Map<String, Object> automatedFacts, List<Integer> playerChoices) {
        if (!(prompt.input instanceof InputSelectManyBase<?> many) || !selectionInputCurrent(prompt)) return false;
        var observed = prompt.publishedDecision;
        // The active part, not the initiating spell, owns a cost selection.
        // Keep this exact entry through queries without retaining it in a view.
        var paying = game.costPaymentStack.peek();
        var ability = many.getSpellAbility();
        if (many instanceof InputSelectEntitiesFromList<?> list) {
            // List inputs count entities. Other Many inputs can count counters
            // or mana instead, and retain their specialized progress facts.
            promptFacts.put("min", list.getMinimumSelection());
            promptFacts.put("max", list.getMaximumSelection());
            var selectable = many.getSelectableEntitiesSnapshot();
            // Preserve provider order and exact occurrences; a subclass may
            // narrow click membership without changing its supplied list.
            playerChoices.addAll(list.getValidChoices().stream().filter(Player.class::isInstance)
                    .filter(entity -> selectable.stream().anyMatch(candidate -> candidate == entity))
                    .map(entity -> ((Player) entity).getId()).toList());
        }
        promptFacts.put("playerChoices", playerChoices);
        if (many instanceof InputSelectCardsForConvokeOrImprovise reduction)
            promptFacts.put("manaReduction", map("remainingManaParts", ManaPaymentFacts.parts(reduction.getRemainingManaCost())));
        if (many instanceof HumanCostDecision.InputSelectCardToRemoveCounter counters) {
            var payment = counters.getCounterPayment();
            if (payment.amount() > 0) promptFacts.put("counterPayment", map("amount", payment.amount(), "remaining", payment.remaining()));
        }
        automatedFacts.putAll(DecisionSemantics.describeSelection(many, ability, paying, human.getPlayer(), this::semanticCardId));
        if (many instanceof InputSelectHandSizeDiscard discard) {
            automatedFacts.put("intent", "Discard"); automatedFacts.put("selectionIsCost", false);
            if (prompt.handReductionOffer != null) {
                var offer = prompt.handReductionOffer;
                if (!discard.isOfferCurrent(offer) || offer.playerId() != viewer.getId()) return false;
                var choices = new ArrayList<Map<String, Object>>();
                boolean completeHand = true;
                for (int index = 0; index < offer.cards().size(); index++) {
                    var view = offer.cards().get(index).getView();
                    boolean visible = isVisibleInZone(view, ZoneType.Hand, viewer);
                    var face = visible ? cardState(view, null) : choiceCard(view, viewer);
                    face.put("key", ""); face.put("selectable", false); face.put("highlighted", false);
                    String identity = visible ? semanticCardId(view) : "";
                    completeHand &= visible && identity != null && !identity.isEmpty();
                    choices.add(map("index", index, "label", face.get("name"), "card", face, "cardId", identity));
                }
                promptFacts.put("choices", List.copyOf(choices));
                promptFacts.put("ordered", false);
                promptFacts.put("min", offer.discardCount()); promptFacts.put("max", offer.discardCount());
                if (completeHand) promptFacts.put("handReduction", map("playerId", offer.playerId(),
                        "handSize", offer.handSize(), "maximumHandSize", offer.maximumHandSize()));
                automatedFacts.put("amount", offer.discardCount());
            }
        }
        automatedFacts.put("selectedPlayers", many.getSelected().stream().filter(Player.class::isInstance)
                .map(entity -> ((Player) entity).getId()).toList());
        if (promptFacts.containsKey("counterPayment")) {
            automatedFacts.put("intent", "RemoveCounters"); automatedFacts.put("selectionIsCost", true);
        }
        if (game.costPaymentStack.peek() != paying) {
            withdrawSelection(prompt, observed, boardRevision, sourceVersion);
            return false;
        }
        return table.currentPublication(boardRevision) && pending == prompt && sourceActionVersion.get() == sourceVersion
                && selectionInputCurrent(prompt)
                && (!(many instanceof InputSelectHandSizeDiscard discard) || prompt.handReductionOffer == null
                    || discard.isOfferCurrent(prompt.handReductionOffer));
    }

    private boolean captureConfirm(Pending prompt, long boardRevision, long sourceVersion,
                                   Map<String, Object> promptFacts, Map<String, Object> automatedFacts) {
        if (!(prompt.input instanceof InputConfirm confirmation) || !selectionInputCurrent(prompt)
                || !table.currentPublication(boardRevision) || sourceActionVersion.get() != sourceVersion) return false;
        var paying = game.costPaymentStack.peek();
        var ability = confirmation.getSpellAbility();
        var offer = confirmation.getLibrarySearchOffer();
        promptFacts.put("playerChoices", List.of());
        if (offer != null) {
            promptFacts.put("librarySearch", librarySearch(offer, ability));
            promptFacts.put("ok", "Search library"); promptFacts.put("cancel", "Don\u2019t search");
        }
        var base = DecisionSemantics.describeConfirmation(ability, paying, human.getPlayer(), this::semanticCardId);
        base.put("optionalTrigger", confirmation.isOptionalTrigger() && paying == null);
        // A changed ambient cost does not discard the actual Yes/No question.
        automatedFacts.putAll(game.costPaymentStack.peek() == paying ? base
                : map("intent", "Unknown", "amount", null, "selectionIsCost", false, "counterType", ""));
        return table.currentPublication(boardRevision) && sourceActionVersion.get() == sourceVersion
                && pending == prompt && selectionInputCurrent(prompt);
    }

    private boolean captureChoice(Pending prompt, long boardRevision, long sourceVersion,
                                  Map<String, Object> projectedPrompt, Map<String, Object> automatedFacts) {
        if (!selectionDialog(prompt) || !selectionOwnerCurrent(prompt) || !table.currentPublication(boardRevision)
                || sourceActionVersion.get() != sourceVersion) return false;
        var choices = prompt.offeredChoices;
        var effectChoice = human.getEffectChoiceContext();
        boolean ordered = prompt.orderedChoices;
        int minimum = prompt.min, maximum = prompt.max;
        var paying = game.costPaymentStack.peek();
        projectedPrompt.remove("libraryAcquisition");
        var acquisition = prompt.libraryAcquisitionOffer;
        if (acquisition != null && paying == null && !ordered && acquisition == human.getLibraryAcquisitionOffer()
                && acquisition.matches(human.getPlayer(), choices)) {
            int owner = acquisition.actorPlayerId();
            projectedPrompt.put("libraryAcquisition", map("actorPlayerId", owner, "libraryOwnerId", owner, "recipientPlayerId", owner,
                    "stage", acquisition.stage(), "currentDestination", acquisition.currentDestination(), "additionalCostKnownAbsent", true,
                    "plannedDestinations", acquisition.plannedDestinations().stream().map(item ->
                            map("destination", item.destination(), "maximumCount", item.maximumCount())).toList()));
        }
        var base = DecisionSemantics.describeContext(paying);
        var currentChoice = paying == null && !ordered && minimum == 1 && maximum == 1
                ? CurrentEffectChoice.capture(choices, effectChoice, human.getPlayer()) : null;
        var options = DecisionSemantics.options(choices, human::getDecisionAbility, human.getPlayer(), this::semanticCardId, currentChoice);
        var ordering = DecisionSemantics.ordering(choices, ordered, minimum, maximum);
        // Offered indices remain answerable when an ambient cost changes.
        automatedFacts.putAll(game.costPaymentStack.peek() == paying ? base
                : map("intent", "Unknown", "amount", null, "selectionIsCost", false, "counterType", ""));
        automatedFacts.put("options", options);
        automatedFacts.putAll(ordering);
        if (projectedPrompt.containsKey("counterPaymentChoice")) {
            automatedFacts.put("intent", "RemoveCounters"); automatedFacts.put("selectionIsCost", true);
        }
        return table.currentPublication(boardRevision) && sourceActionVersion.get() == sourceVersion
                && selectionOwnerCurrent(prompt) && prompt.offeredChoices == choices
                && human.getEffectChoiceContext() == effectChoice
                && (currentChoice == null || currentChoice.selectedPlayer() != null)
                && prompt.orderedChoices == ordered && prompt.min == minimum && prompt.max == maximum
                && (!projectedPrompt.containsKey("libraryAcquisition") || acquisition == human.getLibraryAcquisitionOffer()
                    && acquisition.matches(human.getPlayer(), choices));
    }

    private void withdrawSelection(Pending prompt, CurrentDecisionProjection.Capture observed, long boardRevision, long sourceVersion) {
        if (closed || error != null || game.isGameOver() || !table.currentPublication(boardRevision) || pending != prompt
                || sourceActionVersion.get() != sourceVersion || prompt.publishedDecision != observed) return;
        // Withhold only this observed owner, not a newer reentrant publication.
        pending = null;
        markBusy(prompt);
        // Earlier seats may have projected this aborted cohort. Republish all
        // audiences without retrying the unstable selection query.
        table.publish();
    }

    void updatePublicDecision(Integer owner, String actionClass, MatchPresence.Context publicInspection) {
        updatePublicDecision(owner, actionClass, publicInspection, null);
    }

    void updatePublicDecision(Integer owner, String actionClass, MatchPresence.Context publicInspection, MatchChoices.Context publicChoice) {
        updatePublicDecision(owner, actionClass, publicInspection, publicChoice, null, null);
    }

    void updatePublicDecision(Integer owner, String actionClass, MatchPresence.Context publicInspection,
            MatchChoices.Context publicChoice, List<Map<String, Object>> matchWaits, List<Integer> readingWaits) {
        var previousView = latest;
        var previousPending = pending;
        long publication = table.publicationGeneration(), previousRevision = revision, sourceVersion = sourceActionVersion.get();
        // Only ownership/class is public. Another seat choosing attackers is
        // observed until an attack actually exists; choosing none stays quiet.
        // Other required prompts still revoke without exposing private options.
        boolean otherAttackChoice = actionClass.equals("attack") && owner != null && owner != viewer.getId();
        boolean requiredChoice = !actionClass.equals("priority") && !actionClass.equals("resolving") && !otherAttackChoice;
        if (requiredChoice) quietYield.invalidate();
        String status = (String) latest.get("status");
        if (status.equals("finished") || status.equals("error") || status.equals("starting")) { owner = null; actionClass = status; publicInspection = null; publicChoice = null; }
        boolean clearPriority = actionClass.equals("resolving") || actionClass.equals("finished") || actionClass.equals("error");
        var undo = undoProjection(actionClass.equals("priority") && Objects.equals(owner, viewer.getId()) ? pending : null);
        if (!table.currentPublication(publication) || latest != previousView || revision != previousRevision
                || pending != previousPending || sourceActionVersion.get() != sourceVersion) return;
        var next = new LinkedHashMap<>(previousView);
        next.put("decisionOwnerId", owner); next.put("actionClass", actionClass);
        if (clearPriority) next.put("priorityPlayerId", null);
        publicInspection = inspectionForAudience(next, publicInspection);
        publicChoice = choiceForAudience(next, publicChoice);
        if (Objects.equals(latest.get("decisionOwnerId"), owner) && Objects.equals(latest.get("actionClass"), actionClass)
                && (matchWaits == null || Objects.equals(latest.get("matchWaits"), matchWaits))
                && (readingWaits == null || Objects.equals(latest.get("matchReadingWaits"), readingWaits))
                && Objects.equals(latest.get("stackInterruptionVersion"), table.stackInterruption.version())
                && Objects.equals(latest.get("undo"), undo)
                && Objects.equals(latest.get("publicInspection"), publicInspection)
                && Objects.equals(latest.get("publicChoice"), publicChoice)
                && (!clearPriority || latest.get("priorityPlayerId") == null)) return;
        next.put("undo", undo);
        if (matchWaits != null) next.put("matchWaits", matchWaits);
        if (readingWaits != null) next.put("matchReadingWaits", readingWaits);
        next.put("publicInspection", publicInspection);
        next.put("publicChoice", publicChoice);
        long reservedRevision = ++revision;
        next.put("revision", reservedRevision); next.put("decisionOwnerId", owner); next.put("actionClass", actionClass);
        next.put("stackInterruptionVersion", table.stackInterruption.version());
        next.put("stackActionVersion", table.stackInterruption.actionVersion());
        next.put("resolutionChoiceVersion", resolutionChoiceVersion);
        refreshFiniteStackYield();
        // A stack-witness query may publish reentrantly even while the board
        // is unchanged. Its newer metadata and Pending facts own the commit.
        if (!table.currentPublication(publication) || latest != previousView || revision != reservedRevision
                || pending != previousPending || sourceActionVersion.get() != sourceVersion) return;
        next.put("finiteStackYield", finiteStackYield.frame(table.stackInterruption.actionVersion(), resolutionChoiceVersion));
        if (!actionClass.equals("priority") || !Objects.equals(owner, viewer.getId())) {
            var current = pending;
            if (current != null && current.prompt != null && !Objects.equals(current.prompt.get("quietYieldToken"), "")) {
                var prompt = new LinkedHashMap<>(current.prompt);
                prompt.put("quietYieldToken", "");
                current.prompt = prompt;
                next.put("prompt", prompt);
            }
        }
        if (clearPriority) next.put("priorityPlayerId", null);
        if (!actionClass.equals("priority") || !Objects.equals(owner, viewer.getId()))
            next.put("playAccesses", PlayAccessProjection.withoutCurrentOffers(next.get("playAccesses")));
        latest = freezePublishedView(next);
    }

    private void publish(Pending prompt) {
        if (prompt == null || pending != prompt || prompt.response.isDone()
                || prompt.kind.equals("input") && !inputOwnerCurrent(prompt.input)) return;
        if (prompt != null && !(prompt.input instanceof InputPassPriority) && prompt.executionId == null) {
            // A nested source's callback can restore the outer payment before
            // its own execution scope unwinds. The input explicitly owns the
            // paid-for ability; the callback's current cause does not own it.
            var execution = prompt.input instanceof InputPayMana payment
                    ? game.getExecutions().reference(payment.getPaidForAbility())
                    : game.getExecutions().current();
            if (execution != null) {
                // This path is reached only by this session's validated owned
                // input or synchronous rules dialog. A source-less SBA may own
                // a required legend/commander choice before it mutates a zone.
                executions.referenceDecision(execution);
                prompt.executionId = execution.id();
            }
        }
        pending = prompt; table.publishCurrentDecision();
    }

    void refreshVisibility() { activity.refreshVisibility(); }

    boolean publishView(long boardRevision) {
        var prepared = prepareView(boardRevision).view();
        if (prepared == null || !prepared.current()) return false;
        prepared.commit();
        return true;
    }

    ViewPreparation prepareView(long boardRevision) {
        // Failure retains the last published board. The table aborts rules work
        // and releases waiters without manufacturing player concessions.
        if (error != null || !table.currentPublication(boardRevision)) return new ViewPreparation(null, false);
        if (viewer.getHasLost() || game.isGameOver()) {
            Pending old = pending;
            pending = null;
            if (old != null) old.response.completeExceptionally(new CancellationException("Match ended"));
        }
        Pending available = pending;
        if (available != null && (available.input instanceof InputAttack || available.input instanceof InputBlock) && currentCombatChoices(available) == null) {
            queueCombatRefresh(available.input); pending = null; available = null;
        }
        if (available != null && available.kind.equals("input") && !inputOwnerCurrent(available.input)) {
            // A stopped/replaced input cannot supply decision facts, but its
            // audience still needs the new board and matching execution frame.
            // Required dialog futures remain owned independently of inputs.
            available.publishedDecision = null; available.poolManaColors.clear();
            pending = null; available = null;
        }
        final Pending prompt = available;
        final long publicationSourceVersion = sourceActionVersion.get();
        final var previousView = latest;
        final long publicationRevision = ++revision;
        final var viewOwner = new ViewOwner(boardRevision, prompt, publicationSourceVersion, previousView, publicationRevision,
                prompt == null ? null : prompt.handles, prompt == null ? 0 : prompt.handles.nextCardKey);
        final var handles = prompt == null ? null : new DecisionHandles(prompt.handles);
        var view = game.getView();
        var players = new ArrayList<Object>();
        var registeredPlayers = game.getRegisteredPlayers();
        var allPlayers = registeredPlayers.stream().map(Player::getView).toList();
        var publishedAccessCards = new HashMap<PlayAccessProjection.PublishedOccurrence, String>();
        var statesByPlayer = new LinkedHashMap<Integer, List<PublicPlayerStates.State>>();
        var teamsByPlayer = new HashMap<Integer, Integer>();
        for (Player player : registeredPlayers) {
            statesByPlayer.put(player.getId(), PublicPlayerStates.of(player));
            teamsByPlayer.put(player.getId(), player.getTeam());
        }
        for (PlayerView player : allPlayers) {
            var states = statesByPlayer.get(player.getId());
            activity.observePlayerStates(player, states);
            var zones = new ArrayList<Object>();
            for (ZoneType zone : List.of(ZoneType.Battlefield, ZoneType.Hand, ZoneType.Library, ZoneType.Graveyard, ZoneType.Exile, ZoneType.Command)) {
                var visible = new ArrayList<Object>();
                var cards = player.getCards(zone);
                Map<String, Object> topCard = null;
                if (cards != null && !(zone == ZoneType.Library && table.libraryInspectionActive()))
                    for (CardView card : cards) if (isVisibleInZone(card, zone, viewer)) {
                    var state = cardState(card, prompt, handles);
                    visible.add(state);
                    if ((zone == ZoneType.Library || zone == ZoneType.Graveyard || zone == ZoneType.Exile)
                            && !Boolean.TRUE.equals(state.get("faceDown")) && state.get("visualId") instanceof String visualId && !visualId.isBlank())
                        publishedAccessCards.put(new PlayAccessProjection.PublishedOccurrence(player.getId(), zone, card), visualId);
                    if (zone == ZoneType.Library && card.equals(cards.get(0))) topCard = state;
                }
                var zoneState = map("name", zone.name(), "count", player.getZoneSize(zone), "cards", visible);
                // A visible card elsewhere in the library is not necessarily its top card.
                if (zone == ZoneType.Library) zoneState.put("topCard", topCard);
                zones.add(zoneState);
            }
            var mana = publicMana(player);
            var actual = registeredPlayers.stream().filter(registered -> registered.getId() == player.getId()).findFirst().orElseThrow();
            var commanderDamage = table.commanderCombat.damage(actual);
            players.add(map("id", player.getId(), "name", player.equals(viewer) ? "You" : player.getName(), "human", player.equals(viewer),
                    "participantId", table.participantId(player.getId()),
                    "seat", allPlayers.indexOf(player) + 1, "teamId", teamsByPlayer.get(player.getId()), "eliminated", player.getHasLost(),
                    "life", player.getLife(), "maxHandSize", player.hasUnlimitedHandSize() ? null : player.getMaxHandSize(),
                    "landPlaysUsed", player.getNumLandThisTurn(), "landPlayLimit", player.hasUnlimitedLandPlay() ? null : player.getMaxLandPlay(),
                    "priority", player.getHasPriority(), "mana", mana, "counters", publicCounters(player), "states", states, "zones", zones, "commanderDamage", commanderDamage));
        }
        var stack = new ArrayList<Object>();
        var pendingEffects = new HashMap<Integer, Map<String, Object>>();
        var pendingOperations = new HashMap<Integer, Map<String, Object>>();
        var stackExecutions = new HashMap<Integer, String>();
        var stackKinds = new HashMap<Integer, String>();
        var stackRepetitions = new HashMap<Integer, ResolutionBatchProjection.Group>();
        for (var instance : game.getStack()) {
            var ability = instance.getSpellAbility();
            var execution = executions.reference(ability.getExecutionId());
            if (execution != null) stackExecutions.put(instance.getId(), execution.id());
            stackKinds.put(instance.getId(), ability.isTrigger() ? "triggered" : ability.isSpell() ? "spell"
                    : ability.isActivatedAbility() ? "activated" : "ability");
            if (execution != null) {
                var group = ResolutionBatchProjection.group(ability, viewer, this::semanticCardId);
                if (group != null) stackRepetitions.put(instance.getId(), group);
            }
            var effect = pendingEffect(ability);
            if (effect != null) pendingEffects.put(instance.getId(), effect);
            pendingOperations.put(instance.getId(), ActionOperationProjection.describeCommitted(ability, human.getPlayer(), this::semanticCardId));
        }
        for (var item : view.getStack()) {
            CardView source = item.getSourceCard();
            boolean visible = source != null && source.canBeShownTo(viewer) && !source.isFaceDown();
            stack.add(map("id", item.getId(), "name", visible ? source.getCurrentState().getName() : "Face-down spell", "text", visible ? item.getText() : "",
                    "card", source != null && source.canBeShownTo(viewer) ? cardState(source, null) : null,
                    "ability", item.isAbility(),
                    "kind", visible ? stackKinds.getOrDefault(item.getId(), item.isAbility() ? "ability" : "spell")
                            : item.isAbility() ? "ability" : "spell",
                    "effect", visible ? pendingEffects.get(item.getId()) : null,
                    "operationGraph", visible ? pendingOperations.getOrDefault(item.getId(), ActionOperationProjection.unknown()) : ActionOperationProjection.unknown(),
                    "executionId", stackExecutions.get(item.getId()),
                    "repetition", visible ? stackRepetitions.get(item.getId()) : null,
                    "targets", visible ? stackTargets(item) : List.of(),
                    "controller", item.getActivatingPlayer() == null ? "" : item.getActivatingPlayer().getName(),
                    "controllerId", item.getActivatingPlayer() == null ? null : item.getActivatingPlayer().getId()));
        }
        var outcome = MatchOutcomeProjection.of(table, error);
        String result = gameResult(outcome);
        var pinnedExecutions = new HashSet<>(stackExecutions.values()); pinnedExecutions.addAll(finiteStackYield.pinned());
        executions.pinStack(pinnedExecutions);
        var publication = MatchActivity.capture(activity::frame, executions::frame);
        var activityFrame = publication.activity();
        Map<String, Object> projectedPrompt = null;
        CurrentDecisionProjection.Capture captured = null;
        if (prompt != null) {
            projectedPrompt = new LinkedHashMap<>(prompt.prompt);
            // Identity-bearing dialog facts belong to this reconciled board.
            // Constructing them before the all-audience visibility prepass can
            // leave a frozen portrait on a revoked occurrence generation.
            for (var projection : prompt.contextProjections) projection.accept(projectedPrompt);
            projectedPrompt.put("task", semanticTask(prompt));
            var execution = executions.reference(prompt.executionId);
            projectedPrompt.put("executionId", execution == null ? null : execution.id());
            projectedPrompt.put("executionStep", execution == null ? null : execution.step());
            projectedPrompt.put("purpose", prompt.input instanceof InputConfirmMulligan ? "openingHand"
                    : prompt.input instanceof InputSelectTargets ? "targets"
                    : Objects.equals(prompt.prompt.get("context"), "playAbility") ? "abilities" : "");
            projectedPrompt.remove("payerId"); projectedPrompt.remove("unpaidMana");
            projectedPrompt.remove("unpaidManaParts");
            projectedPrompt.remove("fundingContext"); projectedPrompt.remove("usablePoolManaColors");
            projectedPrompt.remove("manaPaymentContext");
            projectedPrompt.remove("optionalDecline");
            projectedPrompt.remove("optionalPaymentSupport");
            captured = captureDecision(prompt, boardRevision, publicationSourceVersion, execution, publication.executions(), projectedPrompt);
            if (captured == null || !viewPublicationCurrent(viewOwner)) return abandonedView(viewOwner);
            projectedPrompt.putAll(captured.promptFacts());
            projectedPrompt.put("executionId", captured.executionId());
            projectedPrompt.put("executionStep", captured.executionStep());
            if (prompt.input instanceof InputPassPriority) {
                projectedPrompt.put("canAutoPass", canAutoPass(prompt.input));
                projectedPrompt.put("responseAvailability", responseAvailability(prompt.input).name());
                projectedPrompt.put("priorityAbilities", priorityAbilities(human.getPriorityAbilities(), prompt, handles));
                projectPriorityAlternative(projectedPrompt, prompt.input);
            }
        }
        refreshFiniteStackYield(projectedPrompt);
        var snapshot = map("id", id, "revision", publicationRevision, "boardRevision", boardRevision, "format", format, "status", error != null ? "error" : game.isGameOver() ? "finished" : "playing",
                "commanderCombat", table.commanderCombat.rules(),
                "partyId", table.partyId(), "encounterId", table.encounterId(),
                "stackInterruptionVersion", table.stackInterruption.version(),
                "stackActionVersion", table.stackInterruption.actionVersion(), "resolutionChoiceVersion", resolutionChoiceVersion,
                "finiteStackYield", finiteStackYield.frame(table.stackInterruption.actionVersion(), resolutionChoiceVersion),
                "priorityContinuation", priorityContinuation.frame(), "humanPlayerIds", table.humanPlayerIds(),
                "error", error, "playerCount", allPlayers.size(), "viewerId", viewer.getId(), "turn", view.getTurn(), "phase", view.getPhase() == null ? "Pregame" : view.getPhase().nameForUi,
                "phaseKey", view.getPhase() == null ? "PREGAME" : view.getPhase().name(),
                "activePlayerId", view.getPlayerTurn() == null ? null : view.getPlayerTurn().getId(), "players", players,
                "priorityPlayerId", allPlayers.stream().filter(p -> !p.getHasLost() && p.getHasPriority()).map(PlayerView::getId).findFirst().orElse(null),
                "decisionOwnerId", null, "actionClass", "resolving",
                "stack", stack, "combat", combatState(prompt, handles), "prompt", projectedPrompt,
                "actionSources", privateBattlefieldSources(prompt, handles),
                "undo", undoProjection(prompt),
                "states", PublicStates.of(forge.game.PublicTableStates.snapshot(game)),
                "playAccesses", playAccess.project(human.getPlayer(), allPlayers,
                        prompt != null && prompt.input instanceof InputPassPriority && sourceInputCurrent(prompt) ? prompt.input : null,
                        human::getCard, activity::visualId, publishedAccessCards),
                "ignoredPriorityAbilities", priorityAbilities(human.getIgnoredPriorityAbilities(), prompt, handles),
                "result", result, "outcome", outcome, "notices", List.copyOf(notices), "activity", activityFrame.entries(), "executions", publication.executions());
        if (!viewPublicationCurrent(viewOwner)) return abandonedView(viewOwner);
        String quietToken = quietYield.observe(snapshot, activity.quietSequence());
        if (prompt != null) {
            var quietPrompt = new LinkedHashMap<>(projectedPrompt);
            quietPrompt.put("quietYieldToken", canQuietYield(prompt.input) ? quietToken : "");
            projectedPrompt = quietPrompt;
            snapshot.put("prompt", quietPrompt);
        }
        if (!viewPublicationCurrent(viewOwner)) return abandonedView(viewOwner);
        var nextSubjects = MatchPresence.subjects(players, stack);
        var nextReferences = MatchChoices.publicReferences(players, nextSubjects);
        var nextChoiceDomain = capturePublicChoice(prompt, projectedPrompt, snapshot, stack, nextReferences);
        var nextObservation = new ObservationPublication(boardRevision, activity.sequence(), publication.executions().lastSequence(),
                ((Number)snapshot.get("stackInterruptionVersion")).longValue());
        snapshot.put("priorityObservation", priorityObservation.projectedFrame(boardRevision, nextObservation.activity(), priorityObserverOverflowed()));
        refreshPriorityContinuation(prompt);
        if (!priorityObserversReady()) priorityContinuation.hold(priorityObservationReason());
        snapshot.put("priorityContinuation", priorityContinuation.frame());
        var committedView = freezePublishedView(snapshot);
        if (!viewPublicationCurrent(viewOwner)) return abandonedView(viewOwner);
        return new ViewPreparation(new PreparedView(viewOwner, handles, projectedPrompt, captured, nextSubjects,
                nextReferences, nextChoiceDomain, nextObservation, committedView), false);
    }

    /** MatchTable validates every prepared owner before entering this
     * callback-free commit phase. No rules query or metadata refresh belongs here. */
    private void commitPreparedView(PreparedView prepared) {
        var prompt = prepared.owner.prompt();
        if (prompt != null) {
            prompt.handles = prepared.handles; prompt.prompt = prepared.promptFacts; prompt.publishedDecision = prepared.decision;
            if (isSelectionInput(prompt.input) || selectionDialog(prompt)) {
                prompt.players.clear(); prompt.players.addAll(prepared.decision.playerChoices());
            }
            prompt.poolManaColors.clear(); prompt.poolManaColors.addAll(prepared.decision.poolManaColors());
            if (prompt.input instanceof InputPayMana || prompt.colorPaymentOwner != null
                    && prompt.kind.equals("choice") && "colorChoice".equals(prompt.prompt.get("context"))) {
                // A current input can publish a smaller bill. Retire its old
                // bill-dependent source query only with the replacement view.
                prompt.sourceQuery = null;
            }
        }
        inspectionSubjects = prepared.subjects;
        choiceReferences = prepared.references; choiceDomain = prepared.choice; choicePublishedInput = prompt == null ? null : prompt.input;
        inspectionSubjectsBoardRevision = prepared.owner.board();
        stagedObservation = prepared.observation;
        latest = prepared.view;
        publishedSourceActionVersion = prepared.owner.sourceVersion();
    }

    private ViewPreparation abandonedView(ViewOwner owner) {
        return new ViewPreparation(null, viewOwnershipSuperseded(owner));
    }

    private boolean viewOwnerCurrent(ViewOwner owner) {
        return table.currentPublication(owner.board()) && pending == owner.prompt()
                && sourceActionVersion.get() == owner.sourceVersion()
                && (owner.prompt() == null || decisionOwnerCurrent(owner.prompt()));
    }
    private boolean viewPublicationCurrent(ViewOwner owner) {
        return viewOwnerCurrent(owner) && latest == owner.previousView() && revision == owner.reservedRevision()
                && viewHandlesCurrent(owner);
    }
    private boolean viewHandlesCurrent(ViewOwner owner) {
        return owner.prompt() == null || owner.prompt().handles == owner.handles()
                && owner.prompt().handles.nextCardKey == owner.handleFrontier();
    }
    private boolean viewOwnershipSuperseded(ViewOwner owner) {
        return viewOwnerCurrent(owner) && (latest != owner.previousView() || revision != owner.reservedRevision()
                || !viewHandlesCurrent(owner));
    }

    private MatchChoices.Domain capturePublicChoice(Pending prompt, Map<String, Object> projectedPrompt,
            Map<String, Object> snapshot, List<?> stack, Set<MatchChoices.Reference> references) {
        if (prompt == null || !decisionOwnerCurrent(prompt)) return null;
        if (prompt.input instanceof InputAttack || prompt.input instanceof InputBlock)
            return currentCombatChoices(prompt) == null ? null : MatchChoices.combatDomain(
                    prompt.input instanceof InputAttack ? MatchChoices.Kind.ATTACK : MatchChoices.Kind.BLOCK,
                    snapshot.get("combat") instanceof Map<?, ?> combat ? combat : null, (List<?>)snapshot.get("players"), references);
        if (!(prompt.input instanceof InputSelectTargets targeting) || !selectionInputCurrent(prompt)
                || projectedPrompt.get("librarySearch") != null) return null;
        var ability = targeting.getSpellAbility();
        var source = ability == null || ability.getHostCard() == null ? null : publicChoiceCard(ability.getHostCard().getView(), stack, references);
        if (source == null) return null;
        var targets = new HashSet<MatchChoices.Reference>();
        // InputSelectTargets publishes this exact selectable-card domain while
        // it is current. Never discover actions or retain a private card face.
        for (var card : selectable) {
            var reference = publicChoiceCard(card, stack, references);
            if (reference != null) targets.add(reference);
        }
        if (projectedPrompt.get("playerChoices") instanceof List<?> players)
            for (var player : players) if (player instanceof Number id) {
                var reference = new MatchChoices.Reference(MatchChoices.ReferenceKind.PLAYER, Integer.toString(id.intValue()));
                if (references.contains(reference)) targets.add(reference);
            }
        return targets.isEmpty() ? null : new MatchChoices.Domain(MatchChoices.Kind.TARGET, source, Map.of(source, targets));
    }

    private MatchChoices.Reference publicChoiceCard(CardView card, List<?> stack, Set<MatchChoices.Reference> references) {
        if (card == null || card.isFaceDown() || card.isPhasedOut()) return null;
        String visual = activity.visualId(card);
        if (card.getZone() == ZoneType.Battlefield) {
            var reference = new MatchChoices.Reference(MatchChoices.ReferenceKind.CARD, visual);
            return references.contains(reference) ? reference : null;
        }
        if (card.getZone() != ZoneType.Stack) return null;
        var matches = new ArrayList<MatchChoices.Reference>();
        for (var value : stack) if (value instanceof Map<?, ?> item && Boolean.FALSE.equals(item.get("ability"))
                && item.get("card") instanceof Map<?, ?> face && Objects.equals(face.get("visualId"), visual)) {
            var reference = new MatchChoices.Reference(MatchChoices.ReferenceKind.STACK, String.valueOf(item.get("id")));
            if (references.contains(reference)) matches.add(reference);
        }
        return matches.size() == 1 ? matches.get(0) : null;
    }

    private static Map<String, Integer> publicMana(PlayerView player) {
        var mana = new LinkedHashMap<String, Integer>();
        // Colorless mana has its own atom; the card-color absence mask is zero.
        byte[] colors = ManaAtom.MANATYPES;
        String[] labels = {"W", "U", "B", "R", "G", "C"};
        for (int i = 0; i < colors.length; i++) mana.put(labels[i], player.getMana(colors[i]));
        return mana;
    }

    private List<StackTargetProjection.Reference> stackTargets(StackItemView root) {
        var targets = new ArrayList<StackTargetProjection.Reference>();
        for (var item = root; item != null; item = item.getSubInstance()) {
            if (item.getTargetCards() != null) for (var card : item.getTargetCards()) {
                targets.add(StackTargetProjection.card(game, card, combatIds::id));
            }
            if (item.getTargetPlayers() != null) for (var player : item.getTargetPlayers())
                targets.add(StackTargetProjection.player(player, player.equals(viewer) ? "You" : player.getName()));
        }
        return StackTargetProjection.distinct(targets);
    }

    /** Copy combat only at a safe publish boundary, never from an IPC state read. */
    private CombatInputState currentCombatChoices(Pending prompt) {
        if (prompt == null || prompt.input == null || prompt.combatSequence != human.getInputProxy().getInputSequence()
                || human.getInputProxy().getInput() != prompt.input
                || human.getInputQueue().getInput() != prompt.input) return null;
        return combatChoices.current(prompt.input, viewer.getId(), human.getInputProxy().getInputSequence(), sourceActionVersion.get());
    }
    private void queueCombatRefresh(Input input) {
        if (input == null || combatRefreshQueued == input) return;
        combatRefreshQueued = input;
        HeadlessPlatform.later(() -> {
            if (combatRefreshQueued == input) combatRefreshQueued = null;
            if (!closed && error == null && human.getInputProxy().getInput() == input && human.getInputQueue().getInput() == input)
                input.showMessageInitial();
        });
    }

    /** A rules query can invalidate its own publication while the controller
     * is still waiting. Retire the mixed read now and let the input owner commit
     * a new cohort later; snapshot reads must not publish or answer the input. */
    private void queueDecisionRefresh(Pending current) {
        if (current == null || !current.kind.equals("input") || pending != current
                || inputActionQueued || !inputOwnerCurrent(current.input) || decisionRefreshQueued == current) return;
        decisionRefreshQueued = current;
        long sequence = human.getInputProxy().getInputSequence();
        HeadlessPlatform.later(() -> {
            if (decisionRefreshQueued != current) return;
            decisionRefreshQueued = null;
            if (pending == current && !inputActionQueued && inputOwnerCurrent(current.input)
                    && human.getInputProxy().getInputSequence() == sequence) publishInputInState(true);
        });
    }
    private Map<String, Object> combatState(Pending prompt, DecisionHandles handles) {
        var combat = game.getCombat();
        if (combat == null || game.isGameOver()) return null;
        boolean blocking = prompt != null && prompt.input instanceof InputBlock;
        boolean attacking = prompt != null && prompt.input instanceof InputAttack;
        var offered = currentCombatChoices(prompt);
        var defenders = new ArrayList<Object>();
        GameEntity selectedDefender = null;
        for (var defender : combat.getDefenders()) {
            if (!CombatDefenders.isCurrent(game, defender)) continue;
            defenders.add(combatDefender(defender));
            if (attacking && offered != null && offered.selectedDefender() != null && offered.selectedDefender().id() == defender.getId()
                    && offered.selectedDefender().player() == (defender instanceof Player)) selectedDefender = defender;
        }
        var candidates = new ArrayList<String>();
        var attackOptions = new ArrayList<Object>();
        final var selected = selectedDefender;
        if (attacking && offered != null) for (Card card : human.getPlayer().getCreaturesInPlay()) {
            var choices = offered.attackOptions().getOrDefault(card.getId(), List.of());
            if (choices.isEmpty()) continue;
            if (combat.isAttacking(card) || selected != null && choices.stream().anyMatch(choice -> choice.id() == selected.getId()
                    && choice.player() == (selected instanceof Player)))
                candidates.add(combatIds.id(card.getView()));
            var legalDefenders = new ArrayList<Object>();
            for (GameEntity defender : combat.getDefenders()) {
                if (!CombatDefenders.isCurrent(game, defender)) continue;
                if (choices.stream().noneMatch(choice -> choice.id() == defender.getId() && choice.player() == (defender instanceof Player))) continue;
                legalDefenders.add(combatDefender(defender));
                handles.attackPairs.add(card.getId() + ":" + (defender instanceof Player ? "player:" : "card:") + defender.getId());
            }
            if (!legalDefenders.isEmpty()) attackOptions.add(map("cardId", combatIds.id(card.getView()), "defenders", legalDefenders));
        }
        var blockers = blocking && offered != null ? human.getPlayer().getCreaturesInPlay().stream()
                .filter(card -> offered.blockerCandidates().contains(card.getId())).toList() : List.<Card>of();
        var attacks = new ArrayList<Object>();
        for (Card attacker : combat.getAttackers()) {
            if (!currentCardView(attacker.getView()) || !attacker.getView().canBeShownTo(viewer)) continue;
            var assigned = combat.getBlockers(attacker);
            var eligible = new ArrayList<String>();
            for (Card blocker : blockers) {
                if (offered.blockOptions().getOrDefault(attacker.getId(), List.of()).contains(blocker.getId())) {
                    eligible.add(combatIds.id(blocker.getView()));
                    handles.blockPairs.add(attacker.getId() + ":" + blocker.getId());
                }
            }
            var defender = combat.getDefenderByAttacker(attacker);
            attacks.add(map("cardId", combatIds.id(attacker.getView()),
                    "hasDefender", CombatDefenders.isCurrent(game, defender), "defender", combatDefender(defender),
                    // Historical assignment, not a current defender/target.
                    // Preserve the actual player even after that player leaves.
                    "defendingPlayerId", combat.getDefenderPlayerByAttacker(attacker) == null
                            ? null : combat.getDefenderPlayerByAttacker(attacker).getId(),
                    "blockerIds", assigned.stream().filter(card -> currentCardView(card.getView()) && card.getView().canBeShownTo(viewer))
                            .map(card -> combatIds.id(card.getView())).toList(),
                    "blocked", combat.isBlocked(attacker), "eligibleBlockerIds", eligible));
        }
        boolean attackValid = !attacking || offered != null && okEnabled;
        var repair = new ArrayList<Object>();
        if (attacking && !attackValid) for (var entry : combat.getAttackConstraints().getLegalAttackers().getLeft().entrySet())
            if (currentCardView(entry.getKey().getView()) && CombatDefenders.isCurrent(game, entry.getValue()))
                repair.add(map("cardId", combatIds.id(entry.getKey().getView()), "defender", combatDefender(entry.getValue())));
        String blockProblem = blocking && offered != null ? offered.blockProblem() : null;
        List<Object> blockRepair = null;
        if (blocking && blockProblem != null) {
            var witness = BlockRemovalRepair.find(combat, human.getPlayer(), 128).assignments();
            if (witness != null) {
                blockRepair = new ArrayList<>();
                for (var assignment : witness)
                    blockRepair.add(map("attackerId", combatIds.id(assignment.attacker().getView()),
                            "blockerId", combatIds.id(assignment.blocker().getView())));
            }
        }
        return map("attackingPlayerId", combat.getAttackingPlayer().getId(), "attackers", attacks,
                "declarationId", attacking || blocking ? combatDeclarationId() : "",
                "defenders", defenders, "selectedDefender", selectedDefender == null ? null : combatDefender(selectedDefender),
                "attackerCandidates", candidates,
                "attackOptions", attackOptions,
                "attackValid", attackValid, "attackRepair", repair,
                "blockRepair", blockRepair,
                "blockerCandidates", blockers.stream().map(card -> combatIds.id(card.getView())).toList(),
                "blockProblem", blockProblem);
    }

    private String combatDeclarationId() {
        return id + ":combat:" + game.getPhaseHandler().getTurn() + ":" + game.getPhaseHandler().getNumCombat()
                + ":" + game.getPhaseHandler().getPhase().name() + ":" + viewer.getId();
    }

    private Map<String, Object> combatDefender(GameEntity entity) {
        // Forge retains attackers against an internal absent-defender card when
        // their planeswalker or battle leaves combat (CR 506.4c). It has no
        // public occurrence and must never acquire a card identity or target.
        if (!CombatDefenders.isCurrent(game, entity)) return null;
        if (entity instanceof Player player) return map("kind", "player", "id", player.getId(),
                "name", player.getView().equals(viewer) ? "You" : player.getName(), "playerId", player.getId());
        if (entity instanceof Card card) {
            boolean visible = card.getView().canBeShownTo(viewer) && !card.isFaceDown();
            return map("kind", "card", "id", combatIds.id(card.getView()), "name", visible ? card.getView().getCurrentState().getName() : "Face-down permanent",
                    "playerId", card.isBattle() && card.getProtectingPlayer() != null ? card.getProtectingPlayer().getId() : card.getController().getId());
        }
        return null;
    }

    static boolean isVisibleInZone(CardView card, ZoneType zone, PlayerView viewer) {
        return card.getZone() == zone && card.canBeShownTo(viewer);
    }

    private String cardKey(CardView card, Pending prompt) {
        return cardKey(card, prompt, prompt.handles);
    }
    private String cardKey(CardView card, Pending prompt, DecisionHandles handles) {
        return handles.cardKeys.computeIfAbsent(card.getId(), ignored -> prompt.id + ":c" + handles.nextCardKey++);
    }

    /** Private reading material is separate from the masked physical occurrence.
     * Publication uses existing view values only; polling never discovers rules
     * actions to learn the face, and the reading card has no action identity. */
    private List<Map<String, Object>> privateBattlefieldSources(Pending prompt, DecisionHandles handles) {
        if (prompt == null || !sourceInputCurrent(prompt)) return List.of();
        var sources = new ArrayList<Map<String, Object>>();
        var battlefield = viewer.getCards(ZoneType.Battlefield);
        if (battlefield == null) return List.of();
        for (CardView card : battlefield) {
            if (!card.isFaceDown() || !viewer.equals(card.getController()) || !card.canFaceDownBeShownTo(viewer)
                    || !isVisibleInZone(card, ZoneType.Battlefield, viewer)) continue;
            String key = handles.cardKeys.get(card.getId());
            var face = card.getAlternateState();
            if (key == null || handles.cards.get(key) != card || face == null) continue;
            var physical = cardState(card, prompt, handles);
            var known = map("key", "", "visualId", "", "combatId", "", "name", face.getName(),
                    "type", face.getType().toString(), "manaCost", face.getManaCost().toString(), "text", CardRulesText.of(face),
                    "power", face.getPower(), "toughness", face.getToughness(), "faceDown", false,
                    "selectable", false, "highlighted", false, "artName", face.getName(), "artFace", "front");
            var printing = forge.util.ImageUtil.getPaperCardFromImageKey(face.getTrackableImageKey());
            if (printing != null) {
                known.put("artSet", CardCatalog.artSet(printing)); known.put("edition", printing.getEdition());
                known.put("collectorNumber", printing.getCollectorNumber());
            }
            sources.add(map("decisionId", prompt.id, "zone", "Battlefield", "playerId", viewer.getId(),
                    "card", physical, "knownFace", known));
        }
        return List.copyOf(sources);
    }

    private Map<String, Object> cardState(CardView card, Pending prompt) {
        return cardState(card, prompt, prompt == null ? null : prompt.handles);
    }
    private Map<String, Object> cardState(CardView card, Pending prompt, DecisionHandles handles) {
        boolean hidden = card.isFaceDown();
        boolean current = currentCardView(card);
        // Refreshes can remove or reorder visible cards without consuming the
        // input. Retain opaque identities separately from the current allowed
        // cards, so a removed card's handle can never select another card.
        // Registered-player views may retain readable historical faces while a
        // last-loss reveal waits. They cannot enter this input's response domain.
        String key = prompt == null || !current ? "" : cardKey(card, prompt, handles);
        if (!key.isEmpty()) handles.cards.put(key, card);
        boolean publicFace = !hidden || card.getZone() == ZoneType.Battlefield;
        var result = new LinkedHashMap<>(PublicCardCharacteristics.capture(card, viewer, game.getView().getCombat(), hidden, publicFace));
        table.commanderCombat.bindPublicCard(result, card);
        result.put("key", key); result.put("visualId", Objects.toString(activity.visualId(card), ""));
        result.put("combatId", Objects.toString(combatIds.id(card), ""));
        result.put("selectable", current && (selectable.contains(card) || actionable.contains(card) || linkedSourceActionable(card, prompt)
                || prompt != null && prompt.input instanceof InputLondonMulligan && card.getController().equals(viewer) && card.getZone() == ZoneType.Hand));
        result.put("highlighted", current && highlighted.contains(card));
        // This is this audience's current cached payment evidence. Legal source
        // offers and conservative highlights do not certify affordability.
        result.put("playAffordability", current && prompt != null && prompt.input instanceof InputPassPriority priority
                && viewer.equals(priority.getOwner()) && card.canBeShownTo(viewer)
                && priority.hasVerifiedFundingFor(card) ? "Payable" : "Unknown");
        AttachmentProjection.add(result, card, viewer, combatIds);
        addCardFaces(result, card, !hidden && card.canBeShownTo(viewer));
        addCardPrinting(result, card, !hidden && card.canBeShownTo(viewer));
        return result;
    }

    private boolean linkedSourceActionable(CardView card, Pending prompt) {
        if (card.isFaceDown() || card.getPreparedSpell() == null || prompt == null || !sourceInputCurrent(prompt)) return false;
        Card source = sourceCard(card);
        return source != null && SourceActions.hasLinkedAction(prompt.input, source, this::visibleActionHost);
    }

    static Map<String, Integer> publicCounters(GameEntityView entity) {
        var counters = new LinkedHashMap<String, Integer>();
        if (entity.getCounters() != null) for (var entry : entity.getCounters().entrySet())
            if (entry.getCount() > 0) counters.put(entry.getElement().getName(), entry.getCount());
        return Collections.unmodifiableMap(counters);
    }

    static void addCardPrinting(Map<String, Object> result, CardView card, boolean visible) {
        if (visible) {
            // Prepared copies retain their creature's image key in Forge. That
            // printing identifies the wrong card face; use the live spell name.
            if (card.getCurrentState().getState() == CardStateName.PreparedSpell) {
                result.put("artName", card.getCurrentState().getName()); result.put("artFace", "front");
                return;
            }
            String imageKey = card.getCurrentState().getTrackableImageKey();
            String tokenImage = imageKey == null ? null : forge.ImageKeys.getTokenImageName(imageKey);
            if (card.isToken() && tokenImage != null) {
                String[] parts = tokenImage.split("\\|", -1);
                if (parts.length >= 3) {
                    var token = forge.StaticData.instance().getAllTokens().getPrinting(parts[0], parts[0] + "|" + parts[1] + "|" + parts[2]);
                    if (token != null) {
                        var printing = DeckTokens.describe(parts[0], token);
                        result.put("artName", printing.artName());
                        result.put("artFace", card.getCurrentState().getState() == CardStateName.Backside ? "back" : "front");
                        result.put("artSet", printing.artSet()); result.put("edition", printing.edition());
                        result.put("collectorNumber", printing.collectorNumber());
                    }
                }
                return;
            }
            var printing = forge.util.ImageUtil.getPaperCardFromImageKey(card.getCurrentState().getTrackableImageKey());
            if (printing != null) {
                result.put("artSet", CardCatalog.artSet(printing));
                result.put("edition", printing.getEdition());
                result.put("collectorNumber", printing.getCollectorNumber());
            }
        }
    }

    /** Only add alternate identities after the same visibility check as the current face. */
    static void addCardFaces(Map<String, Object> result, CardView card, boolean visible) {
        if (!visible || !card.isDoubleFacedCard() || !card.hasAlternateState()) return;
        var current = card.getCurrentState();
        var other = card.getAlternateState();
        boolean back = current.getState() == CardStateName.Backside || current.getState() == CardStateName.Meld;
        var front = back ? other : current;
        String artName = Objects.requireNonNullElse(front.getOracleName(), "");
        if (artName.isEmpty()) artName = front.getName();
        result.put("artName", artName);
        result.put("artFace", back ? "back" : "front");
        result.put("otherFace", map("name", other.getName(), "manaCost", other.getManaCost().toString(),
                "type", other.getType().toString(), "oracleText", other.getOracleText(),
                "power", other.getPower(), "toughness", other.getToughness(),
                "artName", artName, "artFace", back ? "front" : "back"));
    }

    @Override
    public void fail(Throwable failure) { table.fail(failure); }
    void fail(String failure) {
        synchronized (gate) {
            if (closed) return;
            error = failure;
            combatChoices.clear();
            finiteStackYield.revoke("match-ended");
            closed = true;
            if (pending != null) pending.response.completeExceptionally(new IllegalStateException(failure));
            pending = null;
            var next = new LinkedHashMap<>(latest);
            next.put("revision", ++revision); next.put("status", "error"); next.put("error", failure); next.put("prompt", null);
            next.put("actionSources", List.of());
            next.put("undo", MatchUndo.faultFrame(latest.get("undo"), game.getReversibleManaAction().barrierVersion()));
            next.put("result", null);
            next.put("outcome", null);
            next.put("finiteStackYield", finiteStackYield.frame(table.stackInterruption.actionVersion(), resolutionChoiceVersion));
            next.put("priorityPlayerId", null); next.put("decisionOwnerId", null); next.put("actionClass", "error");
            next.put("publicInspection", null);
            latest = freezePublishedView(next);
            notifyPlaytest();
        }
    }

    @SuppressWarnings("unchecked")
    private Object invokeGui(String name, Object[] a) {
        return switch (name) {
            case "getGameView" -> game.getView();
            case "isLibgdxPort", "isNetGame", "isGamePaused", "isUiSetToSkipPhase" -> false;
            case "getGameSpeed" -> PlaybackSpeed.NORMAL;
            case "getDayTime" -> null;
            case "isSelecting" -> !selectable.isEmpty();
            case "showPromptMessage" -> {
                message = String.valueOf(a[1]);
                Input nextInput = human.getInputProxy().getInput();
                // A target-error message can omit its card. Retain it only for
                // the same input; priority and subsequent choices must clear it.
                if (a.length > 2 && a[2] instanceof CardView card) promptSource = card;
                else if (nextInput != displayedInput) promptSource = null;
                displayedInput = nextInput;
                yield null;
            }
            case "updateButtons" -> { ok = (String)a[1]; cancel = (String)a[2]; okEnabled = (boolean)a[3]; cancelEnabled = (boolean)a[4]; yield null; }
            case "setSelection" -> {
                var selection = (forge.gamemodes.match.Selection)a[0];
                // Marks describe this publication. They do not grant authority
                // beyond the actual still-owned input and its legal domain.
                selectable.clear();
                if (selection.max() > 0) selectable.addAll(selection.cards());
                actionable.clear();
                actionable.addAll(selection.actionable());
                highlighted.clear();
                var currentInput = human.getInputQueue().getInput();
                if (selection.max() > 0 && currentInput instanceof InputSelectManyBase<?> many && many.isSelectionActive()) {
                    // Upstream marks also retain the spell's earlier targets.
                    // Native cost/selection highlights identify this part's
                    // actual chosen entities, independently of those targets.
                    for (var chosen : many.getSelected()) highlighted.add(chosen.getView());
                } else {
                    for (var chosen : selection.chosen()) {
                        if (chosen instanceof GameEntityView entity) highlighted.add(entity);
                    }
                }
                yield null;
            }
            case "setSelectables" -> { selectable.clear(); ((Iterable<CardView>)a[0]).forEach(selectable::add); yield null; }
            case "clearSelectables" -> { selectable.clear(); yield null; }
            case "setWeaklySelectable" -> { actionable.clear(); ((Iterable<CardView>)a[0]).forEach(actionable::add); yield null; }
            case "clearWeaklySelectable" -> { actionable.clear(); yield null; }
            case "setHighlighted" -> { for (var value : (Iterable<GameEntityView>)a[0]) { if ((boolean)a[1]) highlighted.add(value); else highlighted.remove(value); } yield null; }
            case "openZones" -> new PlayerZoneUpdates();
            case "tempShowZones" -> a[1];
            case "getAbilityToPlay" -> {
                // Engine-driven choices (including triggers) have no pointer event and
                // are not activated abilities. Filtering them by canPlay silently drops triggers.
                var abilities = a[2] == null ? (List<SpellAbilityView>)a[1]
                        : ((List<SpellAbilityView>)a[1]).stream().filter(SpellAbilityView::canPlay).toList();
                yield abilities.size() == 1 && (a[2] == null || !abilities.get(0).promptIfOnlyPossibleAbility()) ? abilities.get(0)
                        : a[2] == null ? first(choose("Choose an ability of " + label(a[0]), 0, 1, abilities, false, null))
                        : chooseAbility((CardView)a[0], abilities);
            }
            case "one" -> first(choose((String)a[0], 1, 1, (List<?>)a[1], false, (FSerializableFunction<Object, String>)a[2]));
            case "oneOrNone" -> first(choose((String)a[0], 0, 1, (List<?>)a[1], false, null));
            case "getChoices" -> choose((String)a[0], (int)a[1], (int)a[2], (List<?>)a[3], false, (FSerializableFunction<Object, String>)a[5]);
            case "many" -> choose(a[0] + " · " + a[1], (int)a[2], (int)a[3], combine(a[4], a[5]), false, null);
            case "order" -> {
                List<?> choices = combine(a[4], a[5]);
                yield new IGuiGame.OrderResult<>(choose(a[0] + " · " + a[1], choices.size() - (int)a[3], choices.size() - (int)a[2], choices, true, null), false);
            }
            case "insertInList" -> { var choices = new ArrayList<Object>((List<?>)a[2]); choices.add(a[1]); yield choose((String)a[0], choices.size(), choices.size(), choices, true, null); }
            case "showConfirmDialog" -> first(choose(a[1] + "\n" + a[0], 1, 1, List.of(a[2], a[3]), false, null)).equals(a[2]);
            case "confirm" -> first(choose((String)a[1], 1, 1, (List<?>)a[3], false, null)).equals(((List<?>)a[3]).get(0));
            case "showOptionDialog" -> { var options = (List<?>)a[3]; yield options.indexOf(first(choose(a[1] + "\n" + a[0], 1, 1, options, false, null))); }
            case "getInteger" -> number((String)a[0], (int)a[1], (int)a[2]);
            case "showInputDialog" -> inputText(a);
            case "chooseSingleEntityForEffect" -> first(chooseForEffect((String)a[0], (boolean)a[3] ? 0 : 1, 1, (List<?>)a[1], (DelayedReveal)a[2]));
            case "chooseEntitiesForEffect" -> chooseForEffect((String)a[0], (int)a[2], (int)a[3], (List<?>)a[1], (DelayedReveal)a[4]);
            case "reveal" -> { reveal((String)a[0], (List<?>)a[1]); yield null; }
            case "message", "showErrorDialog" -> { synchronized (gate) { notices.add(String.valueOf(a[0])); while (notices.size() > 12) notices.remove(0); } yield null; }
            case "assignCombatDamage" -> combatDamage(a);
            case "assignGenericAmount" -> genericAmount(a);
            case "manipulateCardList" -> reorderCards(a);
            case "sideboard" -> null;
            case "setGameView", "setOriginalGameController", "setGameController", "setSpectator", "setCurrentPlayer", "openView",
                 "showCombat", "alertUser", "flashIncorrectAction", "updatePhase", "updateTurn", "updatePlayerControl", "enableOverlay", "disableOverlay",
                 "showManaPool", "hideManaPool", "updateStack", "notifyStackAddition", "notifyStackRemoval", "handleLandPlayed", "handleGameEvent",
                 "hideZones", "updateZones", "updateSingleCard", "updateCards", "updateRevealedCards", "refreshCardDetails", "refreshField",
                 "updateManaPool", "updateLives", "updateShards", "updateDependencies", "setPanelSelection", "setCard", "setPlayerAvatar",
                 "restoreOldZones", "awaitNextInput", "cancelAwaitNextInput", "showWaitingTimer", "updateAutoPassPrompt", "applyYieldUpdate",
                 "setGamePause", "setGameSpeed", "updateDayTime", "afterGameEnd", "finishGame" -> null;
            case "toString" -> "Mana Table match";
            default -> throw new UnsupportedOperationException("Match dialog is not implemented: " + name);
        };
    }

    @Override
    public Object platformDialog(String name, Object[] a) {
        if (name.equals("getChoices")) return choose((String)a[0], (int)a[1], (int)a[2], new ArrayList<>((Collection<?>)a[3]), false, (FSerializableFunction<Object, String>)a[5]);
        if (name.equals("chooseCard")) return first(choose(a[0] + "\n" + a[1], 1, 1, (List<?>)a[2], false, null));
        if (name.equals("order")) {
            var choices = combine(a[4], a[5]);
            return choose(a[0] + "\n" + a[1], choices.size() - (int)a[3], choices.size() - (int)a[2], choices, true, null);
        }
        return invokeGui(name, a);
    }

    private void revealDelayed(DelayedReveal reveal) { if (reveal != null) reveal(reveal.getMessagePrefix(), reveal.getCards()); }
    private void reveal(String title, List<?> choices) {
        if (conceded || viewer.getHasLost() || game.isGameOver()) return;
        try {
            if (!libraryCards(choices)) { dialog("reveal", title, choices, 0, 0, false, null); return; }
            var next = choicePrompt("reveal", title, List.of(), 0, 0, false, null);
            libraryPrompt(next, List.of(), choices, ((CardView)choices.get(0)).getController(), false);
            await(next);
        } catch (CancellationException cancellation) {
            // A departed observer cannot acknowledge a read-only reveal. Their
            // departure does not cancel the ability another player is resolving.
            if (!viewer.getHasLost() && !game.isGameOver()) { throw cancellation; }
        }
    }

    private static boolean libraryCards(List<?> choices) {
        return !choices.isEmpty() && choices.stream().allMatch(item -> item instanceof CardView card && card.getZone() == ZoneType.Library)
                && choices.stream().map(item -> ((CardView)item).getController()).distinct().count() == 1;
    }

    private List<?> chooseForEffect(String title, int min, int max, List<?> choices, DelayedReveal reveal) {
        boolean library = reveal == null ? libraryCards(choices) : reveal.getZone().equals(Set.of(ZoneType.Library)) && choices.stream().allMatch(CardView.class::isInstance);
        if (!library) {
            revealDelayed(reveal);
            if (choices.isEmpty()) return List.of();
            var next = choicePrompt("choice", title, choices, Math.max(0, min), Math.min(choices.size(), max < 0 ? choices.size() : max), false, null);
            if (reveal != null) {
                // The rules controller keeps the delayed window open through
                // this choice. Noneligible faces are current read-only facts,
                // not selection options or permission borrowed from an earlier
                // reveal acknowledgement. Never attach occurrence/action IDs.
                var disclosed = new ArrayList<Map<String, Object>>();
                for (CardView card : new LinkedHashSet<>(reveal.getCards())) {
                    if (choices.contains(card)) continue;
                    var portrait = choiceCard(card, viewer);
                    disclosed.add(map("label", portrait.get("name"), "card", portrait));
                }
                disclosed.sort(Comparator.comparing(item -> String.valueOf(item.get("label")), String.CASE_INSENSITIVE_ORDER));
                if (!disclosed.isEmpty()) next.prompt.put("disclosedCards", List.copyOf(disclosed));
            }
            var selected = new ArrayList<Object>();
            for (var index : await(next).getAsJsonArray("choices")) selected.add(choices.get(index.getAsInt()));
            return selected;
        }
        if (choices.isEmpty()) return List.of();
        // Search handles must not encode shuffled positions. Both the offered
        // indices and the response lookup use this detached canonical order.
        choices = choices.stream().sorted(Comparator.comparing(item -> label(item), String.CASE_INSENSITIVE_ORDER)
                .thenComparing(item -> item instanceof CardView card ? card.getId() : 0)).toList();
        var next = choicePrompt("choice", title, choices, Math.max(0, min), Math.min(choices.size(), max < 0 ? choices.size() : max), false, null);
        var acquisition = human.getLibraryAcquisitionOffer();
        if (acquisition != null && acquisition.matches(human.getPlayer(), choices)) next.libraryAcquisitionOffer = acquisition;
        libraryPrompt(next, choices, reveal == null ? choices : reveal.getCards(),
                reveal == null ? ((CardView)choices.get(0)).getController() : reveal.getOwner(), true);
        var selected = new ArrayList<Object>();
        for (var index : await(next).getAsJsonArray("choices")) selected.add(choices.get(index.getAsInt()));
        return selected;
    }

    private void libraryPrompt(Pending next, List<?> choices, List<?> revealed, PlayerView owner, boolean choosing) {
        String library = owner.equals(viewer) ? "your library" : owner.getName() + "’s library";
        next.prompt.put("context", "librarySearch");
        next.prompt.put("title", (choosing ? "Search " : "Look at ") + library);
        var permitted = new LinkedHashSet<Object>(revealed);
        permitted.addAll(choices);
        var cards = new ArrayList<Map<String, Object>>();
        for (Object item : permitted.stream().sorted(Comparator.comparing(this::label, String.CASE_INSENSITIVE_ORDER)
                .thenComparing(value -> value instanceof CardView card ? card.getId() : 0)).toList()) {
            if (!(item instanceof CardView card)) continue;
            var details = choiceCard(card, viewer);
            int index = choices.indexOf(card);
            cards.add(map("index", index < 0 ? null : index, "label", details.get("name"), "card", details));
        }
        // A search grants access to these cards, not a catalog query or a new
        // permission to inspect another hidden zone. Do not expose deck order.
        cards.sort(Comparator.comparing(card -> String.valueOf(card.get("label")), String.CASE_INSENSITIVE_ORDER));
        next.prompt.put("libraryCards", cards);
    }

    static Map<String, Object> choiceCard(CardView card, PlayerView viewer) {
        boolean hidden = card.isFaceDown() || !card.canBeShownTo(viewer);
        var face = card.getCurrentState();
        var result = map("name", hidden ? "Face-down or hidden card" : face.getName(), "faceDown", hidden,
                "type", hidden ? "" : PublicCardCharacteristics.visibleType(card), "gamePieceType", PublicCardCharacteristics.gamePieceType(card, hidden), "manaCost", hidden ? "" : face.getManaCost().toString(),
                "commanderTax", PublicCardCharacteristics.commanderTax(card, hidden),
                "text", hidden ? "" : CardRulesText.of(card), "power", hidden ? null : face.getPower(), "toughness", hidden ? null : face.getToughness(),
                "combatKeywords", hidden ? List.of() : PublicCardCharacteristics.keywords(face),
                "blockingCapacity", hidden ? null : card.getPublicBlockingCapacity(viewer),
                "states", hidden ? List.of() : PublicStates.of(card.getPublicStates(viewer)));
        addCardFaces(result, card, !hidden);
        return result;
    }
    private static Object first(List<?> choices) { return choices.isEmpty() ? null : choices.get(0); }
    private static List<?> combine(Object source, Object destination) {
        var combined = new ArrayList<Object>((Collection<?>)source);
        if (destination != null) combined.addAll((Collection<?>)destination);
        return combined;
    }

    private SpellAbilityView chooseAbility(CardView host, List<SpellAbilityView> abilities) {
        if (abilities.isEmpty()) return null;
        boolean visible = host != null && host.canBeShownTo(viewer) && !host.isFaceDown();
        String name = visible ? host.getCurrentState().getName() : "this card";
        boolean activating = host != null && host.getZone() == ZoneType.Battlefield;
        var next = choicePrompt("choice", (activating ? "Choose an ability of " : "Choose how to play ") + name + ". Costs and any targets come next.",
                abilities, 0, 1, false, ability -> visible ? String.valueOf(ability) : "Card ability");
        next.prompt.put("context", "playAbility");
        next.prompt.put("title", (activating ? "Activate " : "Play ") + name);
        describeSource(next, host, card -> cardState(card, null), false, true, false);
        var items = new ArrayList<Object>();
        for (int i = 0; i < abilities.size(); i++) {
            var ability = abilities.get(i);
            String description = visible ? ability.getDescription() : "Card ability";
            String title = description;
            String detail = "";
            if (visible && ability.isSpell() && description.startsWith("Bestow ")) {
                title = "Bestow — cast as an Aura";
                detail = description;
            } else if (visible && ability.isSpell() && description.startsWith(name + " - Creature")) {
                title = "Cast as a creature";
                detail = host.getCurrentState().getManaCost() + " · " + description.substring(name.length() + 3);
            }
            items.add(map("index", i, "label", title, "detail", detail));
        }
        next.prompt.put("choices", items);
        var chosen = await(next).getAsJsonArray("choices");
        return chosen.isEmpty() ? null : abilities.get(chosen.get(0).getAsInt());
    }

    private MagicColor.Color chooseColor(String message, CardView source, List<MagicColor.Color> colors) {
        Input owner = human.getInputQueue().getInput();
        List<MagicColor.Color> eligibleColors = owner instanceof InputSelectCardsForConvokeOrImprovise reduction
                ? colors.stream().filter(color -> reduction.getRemainingManaCost().payManaViaConvoke(color.getColorMask()) != null).toList() : colors;
        if (owner instanceof InputSelectCardsForConvokeOrImprovise) {
            if (eligibleColors.isEmpty()) throw new IllegalStateException("The current cost has no productive color contribution");
            if (eligibleColors.size() == 1) return eligibleColors.get(0);
        }
        var next = choicePrompt("choice", message, eligibleColors, 1, 1, false, color -> ((MagicColor.Color) color).getTranslatedName());
        next.prompt.put("context", "colorChoice");
        if (owner instanceof InputPayMana || owner instanceof InputSelectCardsForConvokeOrImprovise) next.colorPaymentOwner = owner;
        boolean visible = source != null && source.canBeShownTo(viewer);
        String name = visible && !source.isFaceDown() ? source.getCurrentState().getName() : "this card";
        next.prompt.put("title", "Choose a color for " + name);
        describeSource(next, source, card -> cardState(card, null), false, true, false);
        next.prompt.put("choices", java.util.stream.IntStream.range(0, eligibleColors.size()).mapToObj(i ->
                map("index", i, "label", next.colorPaymentOwner instanceof InputSelectCardsForConvokeOrImprovise
                                && eligibleColors.get(i) == MagicColor.Color.COLORLESS ? "Generic" : eligibleColors.get(i).getTranslatedName(), "mana",
                        next.colorPaymentOwner instanceof InputSelectCardsForConvokeOrImprovise && eligibleColors.get(i) == MagicColor.Color.COLORLESS
                                ? "{1}" : "{" + eligibleColors.get(i).getShortName() + "}")).toList());
        var answer = await(next);
        return eligibleColors.get(answer.getAsJsonArray("choices").get(0).getAsInt());
    }

    private Map<String, Object> colorPaymentContext(SpellAbility ability, Player payer, ManaCostBeingPaid remaining) {
        var source = ability == null || ability.getHostCard() == null ? null : ability.getHostCard().getView();
        boolean visible = source != null && source.canBeShownTo(viewer);
        Map<String, Object> card = visible ? cardState(source, null) : null;
        if (card != null) {
            card.put("key", ""); card.put("selectable", false); card.put("highlighted", false);
            card = Collections.unmodifiableMap(card);
        }
        String sourceId = card == null ? "" : Objects.toString(card.get("visualId"), "");
        if (sourceId.isEmpty() && card != null) sourceId = Objects.toString(card.get("combatId"), "");
        return Collections.unmodifiableMap(map("payerId", payer.getId(), "unpaidManaParts", ManaPaymentFacts.parts(remaining),
                "source", Collections.unmodifiableMap(map("cardId", sourceId, "card", card,
                        "controllerId", visible && source.getController() != null ? source.getController().getId() : null,
                        "zone", visible && source.getZone() != null ? source.getZone().name() : ""))));
    }

    private CounterType chooseCounterTypeForPayment(String message, CardView permanent, int amount,
            List<CounterType> types, Map<CounterType, Integer> available) {
        if (types.size() <= 1) return types.isEmpty() ? null : types.get(0);
        var next = choicePrompt("choice", message, types, 1, 1, false, type -> ((CounterType) type).getName());
        describeSource(next, promptSource, this::counterPaymentCard, false, true, true);
        if (permanent != null && permanent.getZone() == ZoneType.Battlefield && isAllocationOccurrence(permanent, viewer)) {
            var options = new ArrayList<Object>();
            for (int index = 0; index < types.size(); index++) {
                var type = types.get(index);
                options.add(map("index", index, "type", type.toString(), "label", type.getName(), "available", available.get(type)));
            }
            next.contextProjections.add(projected -> {
                var affected = map("cardId", combatIds.id(permanent), "card", counterPaymentCard(permanent),
                        "controllerId", permanent.getController() == null ? null : permanent.getController().getId(),
                        "zone", permanent.getZone().name());
                projected.put("counterPaymentChoice", map("amount", amount, "permanent", affected, "options", options));
            });
        }
        var answer = await(next);
        return types.get(answer.getAsJsonArray("choices").get(0).getAsInt());
    }

    private void describeSource(Pending next, CardView source,
            java.util.function.Function<CardView, Map<String, Object>> portrait,
            boolean includeId, boolean includeZone, boolean includeController) {
        next.contextProjections.add(projected -> {
            projected.remove("sourceCard"); projected.remove("sourceCardId");
            projected.remove("sourceZone"); projected.remove("sourceControllerId");
            if (source == null || !source.canBeShownTo(viewer)) return;
            var details = portrait.apply(source);
            details.put("key", ""); details.put("selectable", false); details.put("highlighted", false);
            projected.put("sourceCard", details);
            String sourceId = Objects.toString(details.get("visualId"), "");
            if (sourceId.isEmpty()) sourceId = Objects.toString(details.get("combatId"), "");
            if (includeId && !sourceId.isEmpty()) projected.put("sourceCardId", sourceId);
            if (includeZone) projected.put("sourceZone", source.getZone() == null ? "" : source.getZone().name());
            if (includeController) projected.put("sourceControllerId", source.getController() == null ? null : source.getController().getId());
        });
    }

    private Map<String, Object> counterPaymentCard(CardView card) {
        var details = allocationCard(card);
        // A public face-down position has a combat ID, not a disclosed identity.
        if (details.get("visualId") == null) details.remove("visualId");
        if (details.get("combatId") == null) details.remove("combatId");
        return details;
    }

    private List<?> choose(String title, int min, int max, List<?> choices, boolean ordered, FSerializableFunction<Object, String> display) {
        if (choices.isEmpty()) return List.of();
        var answer = dialog("choice", title, choices, Math.max(0, min), Math.min(choices.size(), max < 0 ? choices.size() : max), ordered, display);
        var selected = new ArrayList<Object>();
        for (var index : answer.getAsJsonArray("choices")) selected.add(choices.get(index.getAsInt()));
        return selected;
    }

    private JsonObject dialog(String kind, String title, List<?> choices, int min, int max, boolean ordered, FSerializableFunction<Object, String> display) {
        return await(choicePrompt(kind, title, choices, min, max, ordered, display));
    }

    private Pending choicePrompt(String kind, String title, List<?> choices, int min, int max, boolean ordered, FSerializableFunction<Object, String> display) {
        Pending next = new Pending(kind, null);
        // Preserve every original index, including a legitimate null option.
        next.offeredChoices = Collections.unmodifiableList(new ArrayList<>(choices));
        next.orderedChoices = ordered;
        next.size = choices.size(); next.min = min; next.max = max;
        var items = new ArrayList<Map<String, Object>>();
        for (int i = 0; i < choices.size(); i++) {
            Object choice = choices.get(i);
            String label = display == null ? label(choice) : display.apply(choice);
            var item = map("index", i, "label", label);
            if (choice instanceof CardView card) {
                item.put("card", choiceCard(card, viewer));
                // Link only occurrences already on this seat's table. A revealed
                // library/opponent-hand face must never gain a persistent handle.
            }
            items.add(item);
        }
        next.prompt = map("id", next.id, "kind", kind, "message", title, "choices", items, "min", min, "max", max, "ordered", ordered);
        if (choices.stream().anyMatch(CardView.class::isInstance)) next.contextProjections.add(projected -> {
            var linked = new ArrayList<Object>();
            for (int index = 0; index < items.size(); index++) {
                var item = new LinkedHashMap<>(items.get(index));
                if (choices.get(index) instanceof CardView card && isTableChoice(card, viewer))
                    item.put("cardId", activity.visualId(card));
                linked.add(item);
            }
            projected.put("choices", linked);
        });
        return next;
    }

    static boolean isTableChoice(CardView card, PlayerView viewer) {
        return !card.isFaceDown() && card.canBeShownTo(viewer)
                && (card.getZone() == ZoneType.Battlefield || card.getZone() == ZoneType.Command
                    || card.getZone() == ZoneType.Hand && viewer.equals(card.getController()));
    }

    private List<?> reorderCards(Object[] args) {
        var cards = new ArrayList<CardView>();
        ((Iterable<CardView>)args[1]).forEach(cards::add);
        var movable = new HashSet<CardView>();
        ((Iterable<CardView>)args[2]).forEach(movable::add);
        if (cards.isEmpty()) return cards;
        var next = choicePrompt("choice", (String)args[0], cards, cards.size(), cards.size(), true, null);
        next.validateOrder = order -> {
            var fixed = cards.stream().filter(card -> !movable.contains(card)).toList();
            var arranged = order.stream().map(cards::get).toList();
            if (!arranged.stream().filter(card -> !movable.contains(card)).toList().equals(fixed)) throw new IllegalArgumentException("Keep the hidden or fixed cards in their original order");
            if ((boolean)args[5]) return;
            int firstFixed = fixed.isEmpty() ? cards.size() : arranged.indexOf(fixed.get(0));
            int lastFixed = fixed.isEmpty() ? -1 : arranged.indexOf(fixed.get(fixed.size() - 1));
            for (CardView card : movable) {
                int index = arranged.indexOf(card);
                if (index < 0 || (boolean)args[3] && index < firstFixed || (boolean)args[4] && index > lastFixed) continue;
                long before = cards.subList(0, cards.indexOf(card)).stream().filter(fixed::contains).count();
                long after = arranged.subList(0, index).stream().filter(fixed::contains).count();
                if (before != after) throw new IllegalArgumentException("Move selected cards only to the allowed top or bottom of the library");
            }
        };
        var result = new ArrayList<CardView>();
        for (var index : await(next).getAsJsonArray("choices")) result.add(cards.get(index.getAsInt()));
        return result;
    }

    private String label(Object item) {
        if (item instanceof CardView card) return card.canBeShownTo(viewer) && !card.isFaceDown() ? card.getCurrentState().getName() : "Face-down or hidden card";
        if (item instanceof PlayerView player) return player.equals(viewer) ? "You" : player.getName();
        if (item instanceof PaperCard card) return card.getName();
        return String.valueOf(item);
    }

    private JsonObject await(Pending next) {
        while (true) {
            CompletableFuture<?> previous = game.getAction().readState(() -> { synchronized (gate) {
                if (closed) throw new CancellationException("Match closed");
                if (conceded) {
                    if (viewer.getHasLost() || game.isGameOver()) throw new CancellationException("Match conceded");
                    return concessionCompletion;
                }
                // A detached loss disclosure cannot replace a foreign dialog's
                // response future. Finish the current owner before presenting
                // the next required/read-only dialog on this seat.
                if (pending != null && !pending.kind.equals("input") && !pending.response.isDone())
                    return pending.response;
                table.invalidateUndo("required-dialog");
                pending = next;
                publish(next);
                return null;
            } });
            if (previous == null) break;
            try { game.getAction().awaitState(previous); }
            catch (InterruptedException error) { Thread.currentThread().interrupt(); throw new CancellationException("Match interrupted"); }
            catch (ExecutionException error) { if (closed || conceded || viewer.getHasLost() || game.isGameOver()) throw new CancellationException("Match ended"); }
            if (conceded) throw new CancellationException("Match conceded");
        }
        try { return game.getAction().awaitState(next.response); }
        catch (InterruptedException e) { Thread.currentThread().interrupt(); throw new CancellationException("Match interrupted"); }
        catch (ExecutionException e) { throw new CancellationException(e.getCause().getMessage()); }
    }

    private int number(String title, int min, int max) {
        Pending next = new Pending("number", null);
        next.min = min; next.max = max;
        next.prompt = map("id", next.id, "kind", "number", "message", title, "min", min, "max", max);
        return await(next).get("value").getAsInt();
    }

    private int announcedNumber(String title, SpellAbilityView view, String symbol, int min, int max) {
        SpellAbility ability = human.getDecisionAbility(view);
        Pending next = new Pending("number", null);
        next.min = min; next.max = max;
        next.announcedAbility = ability; next.announcedSymbol = symbol;
        next.prompt = map("id", next.id, "kind", "number", "message", title, "min", min, "max", max);
        if (ability != null && ability.getHostCard() != null) {
            CardView source = ability.getHostCard().getView();
            describeSource(next, source, this::counterPaymentCard, true, true, true);
        }
        return await(next).get("value").getAsInt();
    }

    private String numericSourceId(CardView source) {
        return source != null && source.getZone() != null && !source.isFaceDown() && source.canBeShownTo(viewer)
                ? Objects.toString(combatIds.id(source), "") : "";
    }

    private String inputText(Object[] args) {
        if (args[4] != null) return String.valueOf(first(choose(args[1] + "\n" + args[0], 1, 1, (List<?>)args[4], false, null)));
        Pending next = new Pending("text", null);
        next.numeric = (boolean)args[5];
        next.prompt = map("id", next.id, "kind", "text", "message", args[0], "initial", args[3], "numeric", args[5]);
        return await(next).get("value").getAsString();
    }

    private Map<CardView, Integer> combatDamage(Object[] a) {
        var blockers = (List<CardView>)a[1];
        var choices = new ArrayList<Object>(blockers);
        var attacker = ((CardView)a[0]).getCurrentState();
        boolean canHitDefender = a[3] != null && (attacker.hasTrample() || attacker.hasDivideDamage() && (boolean)a[4]);
        if (canHitDefender) choices.add(a[3]);
        Pending next = allocation("Assign " + a[2] + " combat damage from " + label(a[0]), choices, (int)a[2], false);
        next.defenderIndex = !canHitDefender || attacker.hasDivideDamage() && (boolean)a[4] ? -1 : choices.size() - 1;
        boolean deathtouch = attacker.hasDeathtouch();
        next.lethal = blockers.stream().map(card -> Math.max(0, deathtouch ? Math.min(1, card.getLethalDamage()) : card.getLethalDamage())).toList();
        next.maySkip = (boolean)a[5];
        next.prompt.put("maySkip", next.maySkip);
        describeAllocation(next, choices, (CardView)a[0], "combat", "combat damage");
        next.prompt.put("overrideOrder", a[4]);
        var response = await(next);
        if (string(response, "action").equals("skip")) return null;
        var amounts = response.getAsJsonArray("values");
        var result = new LinkedHashMap<CardView, Integer>();
        for (int i = 0; i < amounts.size(); i++) if (amounts.get(i).getAsInt() > 0) result.put(i < blockers.size() ? blockers.get(i) : null, amounts.get(i).getAsInt());
        return result;
    }

    private Map<Object, Integer> genericAmount(Object[] a) {
        var choices = new ArrayList<>(((Map<?, ?>)a[1]).keySet());
        String amountLabel = forge.util.Localizer.getInstance().getMessageorUseDefault(String.valueOf(a[4]), String.valueOf(a[4]));
        Pending next = allocation("Assign " + a[2] + " " + amountLabel, choices, (int)a[2], (boolean)a[3]);
        next.limits = choices.stream().map(choice -> (Integer)((Map<?, ?>)a[1]).get(choice)).toList();
        next.prompt.put("limits", next.limits);
        describeAllocation(next, choices, (CardView)a[0], "generic", amountLabel);
        var amounts = await(next).getAsJsonArray("values");
        var result = new LinkedHashMap<Object, Integer>();
        for (int i = 0; i < amounts.size(); i++) result.put(choices.get(i), amounts.get(i).getAsInt());
        return result;
    }

    private Pending allocation(String title, List<?> choices, int amount, boolean atLeastOne) {
        Pending next = new Pending("allocate", null);
        next.size = choices.size(); next.amount = amount; next.atLeastOne = atLeastOne;
        var items = new ArrayList<Object>();
        for (int i = 0; i < choices.size(); i++) items.add(map("index", i, "label", label(choices.get(i))));
        next.prompt = map("id", next.id, "kind", "allocate", "message", title, "choices", items, "amount", amount, "atLeastOne", atLeastOne);
        return next;
    }

    /** Allocation indices remain the engine's response ordering. Occurrence links
     * identify public cards without granting an input action or revealing a face. */
    private void describeAllocation(Pending next, List<?> choices, CardView source, String kind, String amountLabel) {
        next.prompt.put("allocationKind", kind);
        next.prompt.put("amountLabel", amountLabel);
        next.contextProjections.add(projected -> projectAllocation(next, projected, choices, source));
    }

    private void projectAllocation(Pending next, Map<String, Object> projected, List<?> choices, CardView source) {
        if (source != null) {
            projected.put("sourceCard", allocationCard(source));
            if (isAllocationOccurrence(source, viewer)) {
                projected.put("sourceCardId", combatIds.id(source));
                if (source.getController() != null) projected.put("sourceControllerId", source.getController().getId());
            }
        }
        var items = new ArrayList<Object>();
        for (int i = 0; i < choices.size(); i++) {
            Object choice = choices.get(i);
            var item = map("index", i, "id", next.id + ":allocation:" + i, "label", label(choice),
                    "minimum", next.atLeastOne ? 1 : 0,
                    "maximum", i < next.limits.size() ? Math.min(next.amount, next.limits.get(i)) : next.amount,
                    "isDefender", i == next.defenderIndex);
            if (i < next.lethal.size()) item.put("lethal", next.lethal.get(i));
            if (choice instanceof CardView card) {
                item.put("card", allocationCard(card));
                if (isAllocationOccurrence(card, viewer)) {
                    item.put("cardId", combatIds.id(card));
                    if (card.getController() != null) item.put("controllerId", card.getController().getId());
                    if (card.getOwner() != null) item.put("ownerId", card.getOwner().getId());
                }
            } else if (choice instanceof PlayerView player) item.put("playerId", player.getId());
            items.add(item);
        }
        projected.put("choices", items);
    }

    private Map<String, Object> allocationCard(CardView card) {
        var details = allocationCardDetails(card, viewer);
        if (isAllocationOccurrence(card, viewer)) {
            details.put("visualId", Objects.toString(activity.visualId(card), ""));
            details.put("combatId", Objects.toString(combatIds.id(card), ""));
        }
        return details;
    }

    static boolean isAllocationOccurrence(CardView card, PlayerView viewer) {
        if (!card.canBeShownTo(viewer)) return false;
        ZoneType zone = card.getZone();
        if (card.isFaceDown()) return zone == ZoneType.Battlefield;
        return zone == ZoneType.Hand ? viewer.equals(card.getController())
                : zone == ZoneType.Battlefield || zone == ZoneType.Stack || zone == ZoneType.Graveyard
                || zone == ZoneType.Exile || zone == ZoneType.Command;
    }

    /** Face-down permanents have public current characteristics, but their
     * original identity, rules text, mana cost and alternate faces stay hidden. */
    static Map<String, Object> allocationCardDetails(CardView card, PlayerView viewer) {
        var details = choiceCard(card, viewer);
        details.put("key", "");
        boolean visible = card.canBeShownTo(viewer);
        boolean publicFace = visible && (!card.isFaceDown() || card.getZone() == ZoneType.Battlefield);
        if (!publicFace) return details;
        var face = card.getCurrentState();
        details.put("type", face.getType().toString());
        details.put("power", face.getPower());
        details.put("toughness", face.getToughness());
        details.put("damage", card.getDamage());
        details.put("tapped", card.isTapped());
        details.put("phasedOut", card.isPhasedOut());
        var counters = new LinkedHashMap<String, Integer>();
        if (card.getCounters() != null) for (var entry : card.getCounters().entrySet()) counters.put(entry.getElement().getName(), entry.getCount());
        details.put("counters", counters);
        details.put("combatKeywords", PublicCardCharacteristics.keywords(face));
        details.put("states", PublicStates.of(card.getPublicStates(viewer)));
        return details;
    }

    private static void validateDialog(Pending next, JsonObject request) {
        switch (next.kind) {
            case "choice" -> {
                var choices = request.getAsJsonArray("choices");
                if (choices == null || choices.size() < next.min || choices.size() > next.max) throw new IllegalArgumentException("Choose the required number of items");
                Set<Integer> selected = new LinkedHashSet<>();
                for (var item : choices) {
                    int index = exactInt(item.getAsString());
                    if (index < 0 || index >= next.size || !selected.add(index)) throw new IllegalArgumentException("Invalid or duplicate choice");
                }
                if (next.validateOrder != null) next.validateOrder.accept(new ArrayList<>(selected));
            }
            case "number" -> { int value = exactInt(string(request, "value")); if (value < next.min || value > next.max) throw new IllegalArgumentException("Number is out of range"); }
            case "text" -> {
                String value = string(request, "value");
                if (value.length() > 500) throw new IllegalArgumentException("Input is too long");
                if (next.numeric) exactInt(value);
            }
            case "allocate" -> {
                if (next.maySkip && string(request, "action").equals("skip")) return;
                var values = request.getAsJsonArray("values");
                if (values == null || values.size() != next.size) throw new IllegalArgumentException("Assign every amount");
                long total = 0;
                for (var value : values) { int amount = exactInt(value.getAsString()); if (amount < (next.atLeastOne ? 1 : 0) || amount > next.amount) throw new IllegalArgumentException("Invalid amount"); total += amount; }
                if (total != next.amount) throw new IllegalArgumentException("The assigned amounts must total " + next.amount);
                for (int i = 0; i < next.limits.size(); i++) if (values.get(i).getAsInt() > next.limits.get(i)) throw new IllegalArgumentException("An amount exceeds its target's limit");
                if (next.defenderIndex >= 0 && values.get(next.defenderIndex).getAsInt() > 0) {
                    for (int i = 0; i < next.lethal.size(); i++) if (values.get(i).getAsInt() < next.lethal.get(i)) throw new IllegalArgumentException("Assign lethal damage to blockers before the defender");
                }
            }
            case "reveal" -> { }
            default -> throw new IllegalArgumentException("Unknown prompt");
        }
    }

    private static int exactInt(String value) { if (!value.matches("-?\\d{1,10}")) throw new IllegalArgumentException("Expected an integer"); return Integer.parseInt(value); }
    private static String string(JsonObject json, String key) { return json.has(key) ? json.get(key).getAsString() : ""; }
    private static LinkedHashMap<String, Object> map(Object... fields) {
        var result = new LinkedHashMap<String, Object>();
        for (int i = 0; i < fields.length; i += 2) result.put((String)fields[i], fields[i + 1]);
        return result;
    }
}
