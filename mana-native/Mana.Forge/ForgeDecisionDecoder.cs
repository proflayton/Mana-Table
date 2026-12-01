using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mana.Contracts;

namespace Mana.Forge;

// The wire discriminants belong to this provider. Construct one closed native
// payload directly; no mutable JSON or shared record deserializer classifies it.
internal static class ForgeDecisionDecoder
{
    private static readonly JsonSerializerOptions FundingJson = new() { PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() } };
    private static readonly JsonSerializerOptions DeclineJson = new() { PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) } };
    internal static Decision Decode(JsonElement prompt, IReadOnlySet<int>? players = null, int? viewerId = null)
    {
        try {
            Object(prompt);
            string id = Text(prompt, "id", required: true), task = Text(prompt, "task", required: true);
            string kind = Text(prompt, "kind", required: true), purpose = Text(prompt, "purpose");
            if (string.IsNullOrWhiteSpace(id)) throw Invalid();
            bool ordered = Flag(prompt, "ordered"), numeric = Flag(prompt, "numeric");
            if (Present(prompt, "manaInvestment") && task != "number") throw Invalid();
            bool input = task is "priority" or "mana" or "attack" or "block" or "selection" or "openingHand" or "confirmation";
            bool dialog = task is "choice" or "reveal" or "number" or "text" or "allocate";
            if (!input && !dialog || input && kind != "input" || dialog && kind != task
                && !(task == "number" && kind == "text" && numeric) || ordered && task != "choice"
                || numeric && task != "number" || purpose is not ("" or "openingHand" or "targets" or "abilities")
                || (task == "openingHand") != (purpose == "openingHand") || purpose == "targets" && task != "selection"
                || purpose == "abilities" && (task != "choice" || ordered)) throw Invalid();
            if (Present(prompt, "librarySearch") && task != "confirmation" && !(task == "selection" && purpose == "targets")
                || Present(prompt, "openingHand") && task != "openingHand"
                || Present(prompt, "effect") && !(task == "selection" && purpose == "targets")
                || Present(prompt, "targetSelectionProgress") && !(task == "selection" && purpose == "targets")
                || Present(prompt, "targetRestrictions") && !(task == "selection" && purpose == "targets")
                || Present(prompt, "counterPayment") && !(task == "selection" && purpose == "")
                || Present(prompt, "counterPaymentChoice") && !(task == "choice" && purpose == "" && !ordered)) throw Invalid();
            if (Present(prompt, "disclosedCards") && (task != "choice" || purpose != "" || ordered
                || Present(prompt, "counterPaymentChoice") || Present(prompt, "libraryCards"))) throw Invalid();
            if (Present(prompt, "manaPaymentContext") && (task != "choice" || purpose != "" || ordered
                || Present(prompt, "counterPaymentChoice") || Present(prompt, "disclosedCards") || Present(prompt, "libraryCards"))) throw Invalid();
            if (Present(prompt, "manaReduction") && (task != "selection" || purpose != ""
                || Present(prompt, "counterPayment") || Array(prompt, "playerChoices").Length != 0)) throw Invalid();
            if (Present(prompt, "handReduction") && (task != "choice" || purpose != "" || ordered
                || Present(prompt, "manaPaymentContext") || Present(prompt, "counterPaymentChoice")
                || Present(prompt, "disclosedCards") || Present(prompt, "libraryCards"))) throw Invalid();
            if (Present(prompt, "libraryAcquisition") && (task != "choice" || purpose != "" || ordered
                || Present(prompt, "manaPaymentContext") || Present(prompt, "counterPaymentChoice") || Present(prompt, "handReduction")
                || Present(prompt, "disclosedCards") || Text(prompt, "context") != "librarySearch" || !Present(prompt, "libraryCards"))) throw Invalid();
            if (task != "mana" && (Present(prompt, "unpaidMana") || Present(prompt, "unpaidManaParts") || Present(prompt, "fundingContext")
                || Present(prompt, "usablePoolManaColors") || Present(prompt, "payerId"))) throw Invalid();
            if (Present(prompt, "unpaidMana") && Present(prompt, "unpaidManaParts")) throw Invalid();
            string alternative = Text(prompt, "priorityAlternative"), quiet = Text(prompt, "quietYieldToken");
            PriorityResponseAvailability? response = Present(prompt, "responseAvailability")
                ? Field(prompt, "responseAvailability").Deserialize<PriorityResponseAvailability>() : null;
            if (alternative is not ("" or "none" or "undo" or "passTurn")
                || task != "priority" && (alternative is "undo" or "passTurn" || quiet.Length != 0 || Flag(prompt, "canAutoPass") || response != null)
                || response is { } availability && Flag(prompt, "canAutoPass") != (availability == PriorityResponseAvailability.Absent)) throw Invalid();
            if (task != "priority" && Array(prompt, "priorityAbilities").Length != 0) throw Invalid();
            var context = SourceContext(prompt);
            if (task != "mana" && (Present(prompt, "optionalDecline") || Present(prompt, "optionalPaymentSupport"))) throw Invalid();
            DecisionReply Ok() => new(Text(prompt, "ok", fallback: "Confirm"), Flag(prompt, "okEnabled"));
            DecisionReply Cancel() => new(Text(prompt, "cancel", fallback: "Cancel"), Flag(prompt, "cancelEnabled"));
            DecisionPayload payload = task switch {
                "priority" => new PriorityPayload(Ok(), alternative switch {
                    "undo" => new(PriorityAlternative.UndoLastAction, Cancel()),
                    "passTurn" => new(PriorityAlternative.PassTurn, Cancel()), _ => null
                }, Flag(prompt, "canAutoPass"), quiet, PriorityAbilities(prompt)) { ResponseAvailability = response },
                "openingHand" => new OpeningHandPayload(Ok(), Cancel(), Opening(prompt)),
                "mana" => new PaymentPayload(Ok(), Cancel()) {
                    UnpaidMana = PaymentSymbols(prompt, "unpaidMana"),
                    UnpaidManaParts = PaymentParts(prompt),
                    FundingContext = Present(prompt, "fundingContext")
                        ? Field(prompt, "fundingContext").Deserialize<ManaFundingContext>(FundingJson) ?? throw Invalid() : null,
                    UsablePoolManaColors = Present(prompt, "usablePoolManaColors") ? PaymentColors(prompt) : null,
                    PayerId = NullableInteger(prompt, "payerId"),
                    OptionalDecline = Present(prompt, "optionalDecline")
                        ? Field(prompt, "optionalDecline").Deserialize<OptionalDeclineOffer>(DeclineJson) ?? throw Invalid() : null,
                    OptionalPaymentSupport = Present(prompt, "optionalPaymentSupport")
                        ? Field(prompt, "optionalPaymentSupport").Deserialize<OptionalManaPaymentSupport>(DeclineJson) ?? throw Invalid() : null
                },
                "attack" => new AttackPayload(Ok()), "block" => new BlockPayload(Ok()),
                "selection" when purpose == "targets" => new TargetSelectionPayload(Ok(), Cancel(), Range(prompt),
                    PlayerChoices(prompt, players), Optional<PendingEffect>(prompt, "effect"), SearchTarget(prompt)) {
                    Progress = TargetProgress(prompt, players), TargetRestrictions = TargetRestrictions(prompt)
                },
                "selection" => new EntitySelectionPayload(Ok(), Cancel(), PlayerChoices(prompt, players), OptionalRange(prompt), CounterPayment(prompt)) {
                    ManaReduction = ManaReduction(prompt)
                },
                "confirmation" => new ConfirmationPayload(Ok(), Flag(prompt, "cancelEnabled") ? Cancel() : null, SearchOffer(prompt, players)),
                "choice" when purpose == "abilities" => new AbilityChoicePayload(Selection(prompt)),
                "choice" when ordered => new OrderingPayload(Selection(prompt)),
                "choice" => new OptionsPayload(Selection(prompt), CounterChoice(prompt, players)) {
                    ManaPaymentContext = ManaColorPayment(prompt, players), HandReduction = HandReduction(prompt, players),
                    LibraryAcquisition = LibraryAcquisition(prompt, players, viewerId)
                },
                "reveal" => new RevealPayload(Reveal(prompt)),
                "number" => new NumberPayload(Text(prompt, "initial"), kind == "text" ? OptionalNumberRange(prompt) : NumberRange(prompt)) {
                    ManaInvestment = Present(prompt, "manaInvestment") ? Field(prompt, "manaInvestment").Deserialize<NumericDecision>(FundingJson) : null
                },
                "text" => new TextPayload(Text(prompt, "initial")),
                "allocate" => Allocation(prompt), _ => throw Invalid()
            };
            if (payload is PaymentPayload { PayerId: { } payer } && (players == null || !players.Contains(payer))) throw Invalid();
            return new(id, context, payload) {
                ExecutionId = Text(prompt, "executionId"),
                ExecutionStep = Present(prompt, "executionStep")
                    ? Field(prompt, "executionStep").Deserialize<ExecutionStep>() : null
            };
        } catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException or OverflowException or ArgumentException) {
            throw new IOException("The rules provider published an invalid decision schema.", error);
        }
    }

    private static HandReductionContext? HandReduction(JsonElement prompt, IReadOnlySet<int>? players)
    {
        if (!Present(prompt, "handReduction")) return null;
        var value = Field(prompt, "handReduction"); Object(value);
        int player = Integer(value, "playerId");
        if (players == null || !players.Contains(player)) throw Invalid();
        return new(player, Integer(value, "handSize"), Integer(value, "maximumHandSize"));
    }

    private static LibraryAcquisitionContext? LibraryAcquisition(JsonElement prompt, IReadOnlySet<int>? players, int? viewerId)
    {
        var supplied = prompt.EnumerateObject().Where(property => property.Name.Equals("libraryAcquisition", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (supplied.Length == 0 || supplied.Length == 1 && supplied[0].Name == "libraryAcquisition"
            && supplied[0].Value.ValueKind == JsonValueKind.Null) return null;
        if (supplied.Length != 1 || supplied[0].Name != "libraryAcquisition") throw Invalid();
        var value = supplied[0].Value;
        Closed(value, "actorPlayerId", "libraryOwnerId", "recipientPlayerId", "stage", "currentDestination", "additionalCostKnownAbsent", "plannedDestinations");
        int actor = Integer(value, "actorPlayerId");
        if (viewerId == null || actor != viewerId || players == null || !players.Contains(actor)) throw Invalid();
        var stage = Text(value, "stage", required: true) switch {
            "direct" => LibraryAcquisitionStage.Direct, "select-bundle" => LibraryAcquisitionStage.SelectBundle,
            "distribute-bundle" => LibraryAcquisitionStage.DistributeBundle, _ => throw Invalid()
        };
        var destinations = Array(value, "plannedDestinations", required: true).Select(destination => {
            Closed(destination, "destination", "maximumCount");
            return new LibraryAcquisitionDestination(Text(destination, "destination", required: true), Integer(destination, "maximumCount"));
        }).ToImmutableArray();
        return new(actor, Integer(value, "libraryOwnerId"), Integer(value, "recipientPlayerId"), stage,
            Text(value, "currentDestination", required: true), Flag(value, "additionalCostKnownAbsent", required: true), destinations);
    }

    private static void Closed(JsonElement value, params string[] expected)
    {
        Object(value);
        var actual = value.EnumerateObject().Select(property => property.Name).ToArray();
        if (actual.Length != expected.Length || actual.Distinct(StringComparer.Ordinal).Count() != actual.Length
            || actual.Any(key => !expected.Contains(key, StringComparer.Ordinal))) throw Invalid();
    }

    private static ImmutableArray<string> PaymentSymbols(JsonElement prompt, string key)
    {
        var values = Array(prompt, key).Select(value => value.ValueKind == JsonValueKind.String
            ? value.GetString()! : throw Invalid()).ToImmutableArray();
        if (values.Length > 128 || values.Any(value => string.IsNullOrWhiteSpace(value) || value.Length > 32)) throw Invalid();
        return values;
    }

    private static ManaColorPaymentContext? ManaColorPayment(JsonElement prompt, IReadOnlySet<int>? players)
    {
        if (!Present(prompt, "manaPaymentContext")) return null;
        var value = Field(prompt, "manaPaymentContext"); Object(value);
        if (!Present(value, "unpaidManaParts")) throw Invalid();
        int payer = Integer(value, "payerId");
        // The nested record uses case-insensitive JSON binding. Check every
        // supplied spelling before Card normalizes legacy null identities.
        foreach (var source in value.EnumerateObject().Where(property => property.Name.Equals("source", StringComparison.OrdinalIgnoreCase)
                     && property.Value.ValueKind == JsonValueKind.Object))
            foreach (var rawCard in source.Value.EnumerateObject().Where(property => property.Name.Equals("card", StringComparison.OrdinalIgnoreCase)
                         && property.Value.ValueKind != JsonValueKind.Null))
                ValidateCardIdentityTypes(rawCard.Value);
        var context = value.Deserialize<ManaColorPaymentContext>(FundingJson) ?? throw Invalid();
        ValidateCard(context.Source?.Card);
        if (players == null || !players.Contains(payer)
            || context.Source?.ControllerId is { } controller && !players.Contains(controller)
            || context.Source?.Card is { } card && (card.Key.Length != 0 || card.Selectable || card.Highlighted
                || card.PlayAffordability != ActionAffordability.Unknown)) throw Invalid();
        return context with { UnpaidManaParts = PaymentParts(value) };
    }

    private static ManaReductionProgress? ManaReduction(JsonElement prompt)
    {
        if (!Present(prompt, "manaReduction")) return null;
        var value = Field(prompt, "manaReduction"); Object(value);
        if (!Present(value, "remainingManaParts")) throw Invalid();
        return value.Deserialize<ManaReductionProgress>(FundingJson) ?? throw Invalid();
    }

    private static ImmutableArray<ManaBillPart> PaymentParts(JsonElement prompt)
    {
        if (!Present(prompt, "unpaidManaParts")) return [];
        var parts = Field(prompt, "unpaidManaParts").Deserialize<ImmutableArray<ManaBillPart>>(FundingJson);
        if (parts.IsDefault || parts.Length > 128 || parts.Any(part => part == null || part.Count <= 0
            || string.IsNullOrWhiteSpace(part.Symbol) || part.Symbol.Length > 32
            || part.Symbol[0] != '{' || part.Symbol[^1] != '}' || part.Symbol.Length < 3)
            || parts.Select(part => part.Symbol).Distinct(StringComparer.Ordinal).Count() != parts.Length) throw Invalid();
        return parts;
    }

    private static ImmutableArray<string> PaymentColors(JsonElement prompt)
    {
        var values = PaymentSymbols(prompt, "usablePoolManaColors");
        if (values.Length > 6 || values.Distinct(StringComparer.Ordinal).Count() != values.Length
            || values.Any(value => value is not ("W" or "U" or "B" or "R" or "G" or "C"))) throw Invalid();
        return values;
    }

    private static DecisionContext SourceContext(JsonElement prompt)
    {
        var card = ReadCard(prompt, "sourceCard");
        string id = Text(prompt, "sourceCardId"), zone = Text(prompt, "sourceZone");
        int? controller = NullableInteger(prompt, "sourceControllerId");
        if (card is { Key.Length: > 0 }) throw Invalid();
        var source = card != null || id.Length != 0 || zone.Length != 0 || controller != null ? new DecisionSource(id, card, controller, zone) : null;
        return new(Text(prompt, "message"), Text(prompt, "title"), source);
    }

    private static OpeningHandContext? Opening(JsonElement prompt)
    {
        if (!Present(prompt, "openingHand")) return null;
        var value = Field(prompt, "openingHand"); Object(value);
        int hand = Integer(value, "handSize"), next = Integer(value, "nextHandSize"), bottom = Integer(value, "cardsToReturn");
        bool free = Flag(value, "freeMulligan", required: true);
        if (hand < 0 || next < 0 || next > hand || bottom < 0 || free && (bottom != 0 || next != hand)) throw Invalid();
        return new(hand, next, bottom, free);
    }
    private static CounterPaymentContext? CounterPayment(JsonElement prompt)
    {
        if (!Present(prompt, "counterPayment")) return null;
        var value = Field(prompt, "counterPayment"); Object(value);
        return new(Integer(value, "amount"), Integer(value, "remaining"));
    }
    private static CounterPaymentChoice? CounterChoice(JsonElement prompt, IReadOnlySet<int>? players)
    {
        if (!Present(prompt, "counterPaymentChoice")) return null;
        var value = Field(prompt, "counterPaymentChoice"); Object(value);
        var permanent = Field(value, "permanent"); Object(permanent);
        var card = ReadCard(permanent, "card") ?? throw Invalid();
        int? controller = NullableInteger(permanent, "controllerId");
        if (controller is { } owner && (players == null || !players.Contains(owner))) throw Invalid();
        var source = new DecisionSource(Text(permanent, "cardId", required: true), card, controller, Text(permanent, "zone", required: true));
        var options = Array(value, "options", required: true).Select(option => {
            Object(option);
            return new CounterPaymentOption(Integer(option, "index"), Text(option, "type", required: true),
                Text(option, "label", required: true), Integer(option, "available"));
        }).ToImmutableArray();
        return new(Integer(value, "amount"), source, options);
    }
    private static LibrarySearchTarget? SearchTarget(JsonElement prompt)
    {
        if (!Present(prompt, "librarySearch")) return null;
        var search = Field(prompt, "librarySearch"); Object(search);
        if (!search.TryGetProperty("libraryOwnerId", out var owner) || owner.ValueKind != JsonValueKind.Null) throw Invalid();
        return new(Destination(search), Text(search, "cardName", required: true));
    }
    private static LibrarySearchOffer? SearchOffer(JsonElement prompt, IReadOnlySet<int>? players)
    {
        if (!Present(prompt, "librarySearch")) return null;
        var search = Field(prompt, "librarySearch"); Object(search);
        int owner = Integer(search, "libraryOwnerId");
        if (players == null || !players.Contains(owner)) throw Invalid();
        return new(owner, Destination(search), Text(search, "cardName", required: true));
    }
    private static string Destination(JsonElement search)
    {
        string destination = Text(search, "destination", required: true);
        return string.IsNullOrWhiteSpace(destination) ? throw Invalid() : destination;
    }
    private static ImmutableArray<int> PlayerChoices(JsonElement prompt, IReadOnlySet<int>? players)
    {
        var result = Array(prompt, "playerChoices").Select(value => value.TryGetInt32(out int id) ? id : throw Invalid()).ToImmutableArray();
        if (result.Distinct().Count() != result.Length || result.Any(id => players == null || !players.Contains(id))) throw Invalid();
        return result;
    }
    private static TargetSelectionProgress? TargetProgress(JsonElement prompt, IReadOnlySet<int>? players)
    {
        if (!Present(prompt, "targetSelectionProgress")) return null;
        var value = Field(prompt, "targetSelectionProgress"); Object(value);
        var selected = Array(value, "selectedPlayers", required: true)
            .Select(item => item.TryGetInt32(out int id) ? id : throw Invalid()).ToImmutableArray();
        if (selected.Any(id => players == null || !players.Contains(id))) throw Invalid();
        return new(Integer(value, "selectedCount"), selected);
    }
    private static ImmutableArray<TargetRestriction> TargetRestrictions(JsonElement prompt)
    {
        if (!Present(prompt, "targetRestrictions")) return [];
        var rows = Array(prompt, "targetRestrictions", required: true).Select(value => {
            Object(value);
            string reason = Text(value, "reason", required: true);
            if (string.IsNullOrWhiteSpace(reason) || reason.Length > 64 || reason.Any(char.IsControl)) throw Invalid();
            var known = reason switch {
                "shroud" => TargetRestrictionReason.Shroud, "hexproof" => TargetRestrictionReason.Hexproof,
                "protection" => TargetRestrictionReason.Protection, "restriction" => TargetRestrictionReason.Restriction,
                _ => TargetRestrictionReason.Unknown
            };
            return new TargetRestriction(Text(value, "cardId", required: true), known,
                Text(value, "detail", required: known != TargetRestrictionReason.Unknown),
                Present(value, "sourceCardId") ? Text(value, "sourceCardId", required: true) : null);
        }).ToImmutableArray();
        return TargetRestrictionFacts.ValidateRows(rows);
    }
    private static SelectionRange Range(JsonElement prompt) => new(Integer(prompt, "min"), Integer(prompt, "max"));
    private static SelectionRange? OptionalRange(JsonElement prompt) => Present(prompt, "min") || Present(prompt, "max") ? Range(prompt) : null;
    private static NumberRange NumberRange(JsonElement prompt) => new(Integer(prompt, "min"), Integer(prompt, "max"));
    private static NumberRange? OptionalNumberRange(JsonElement prompt) => Present(prompt, "min") || Present(prompt, "max") ? NumberRange(prompt) : null;

    private static ChoiceSelection Selection(JsonElement prompt)
    {
        var choices = Array(prompt, "choices", required: true).Select(value => {
            Object(value);
            var card = ReadCard(value, "card");
            if (card is { Key.Length: > 0 }) throw Invalid();
            return new Choice(Integer(value, "index"), Text(value, "label", required: true), card) {
                CardId = Text(value, "cardId"), Detail = Text(value, "detail"), Mana = Text(value, "mana")
            };
        }).ToImmutableArray();
        return new(choices, Range(prompt), Disclosures(prompt).AddRange(CurrentChoiceDisclosures(prompt)));
    }
    private static ImmutableArray<LibraryChoice> CurrentChoiceDisclosures(JsonElement prompt) => Array(prompt, "disclosedCards").Select(value => {
        Object(value);
        // These are additional faces readable in this current choice, never
        // eligible option indices or links to hidden physical occurrences.
        if (value.TryGetProperty("index", out _) || value.TryGetProperty("cardId", out _)) throw Invalid();
        var card = ReadCard(value, "card") ?? throw Invalid();
        if (card.Key.Length != 0 || card.VisualId.Length != 0 || card.CombatId.Length != 0
            || card.Selectable || card.Highlighted || card.PlayAffordability != ActionAffordability.Unknown
            || card.AttachedTo != null || !card.Attachments.IsEmpty) throw Invalid();
        return new LibraryChoice(null, Text(value, "label", required: true), card);
    }).ToImmutableArray();
    private static ImmutableArray<LibraryChoice> Disclosures(JsonElement prompt) => Array(prompt, "libraryCards").Select(value => {
        Object(value);
        var card = ReadCard(value, "card") ?? throw Invalid();
        if (card.Key.Length != 0 || card.VisualId.Length != 0 || card.CombatId.Length != 0) throw Invalid();
        return new LibraryChoice(NullableInteger(value, "index"), Text(value, "label", required: true), card);
    }).ToImmutableArray();
    private static ImmutableArray<LibraryChoice> Reveal(JsonElement prompt)
    {
        var disclosed = Disclosures(prompt);
        if (disclosed.Any(card => card.Index != null)) throw Invalid();
        var ordinary = Array(prompt, "choices").Select(value => {
            Object(value);
            var card = ReadCard(value, "card") ?? throw Invalid();
            if (card.Key.Length != 0) throw Invalid();
            return new LibraryChoice(null, Text(value, "label", required: true), card) { CardId = Text(value, "cardId") };
        }).ToImmutableArray();
        return ordinary.AddRange(disclosed);
    }

    private static AllocationPayload Allocation(JsonElement prompt)
    {
        int amount = Integer(prompt, "amount"), baseMinimum = Flag(prompt, "atLeastOne") ? 1 : 0;
        if (amount < 0) throw Invalid();
        var limits = Array(prompt, "limits").Select(value => value.TryGetInt32(out int limit) && limit >= 0 ? limit : throw Invalid()).ToImmutableArray();
        var values = Array(prompt, "choices", required: true);
        if (limits.Length != 0 && limits.Length != values.Length) throw Invalid();
        var recipients = values.Select((value, position) => {
            Object(value);
            int index = Integer(value, "index");
            if (index != position) throw Invalid(); // Amount arrays use engine positions, not presentation order.
            int? suppliedMinimum = NullableInteger(value, "minimum"), suppliedMaximum = NullableInteger(value, "maximum");
            if (suppliedMinimum < 0 || suppliedMaximum < 0) throw Invalid();
            int minimum = suppliedMinimum ?? baseMinimum;
            int maximum = Math.Min(amount, suppliedMaximum ?? (position < limits.Length ? limits[position] : amount));
            var card = ReadCard(value, "card");
            if (card is { Key.Length: > 0 }) throw Invalid();
            return new AllocationRecipient(index, Text(value, "id"), Text(value, "label", required: true), card,
                Text(value, "cardId"), NullableInteger(value, "playerId"), NullableInteger(value, "controllerId"), NullableInteger(value, "ownerId"),
                minimum, maximum, NullableInteger(value, "lethal"), Flag(value, "isDefender"));
        }).ToImmutableArray();
        var kind = Text(prompt, "allocationKind") switch {
            "combat" => AllocationKind.Combat, "generic" or "" => AllocationKind.Generic, _ => throw Invalid()
        };
        return new(amount, kind, Text(prompt, "amountLabel"), Flag(prompt, "maySkip"), recipients);
    }

    private static ImmutableArray<PriorityAbility> PriorityAbilities(JsonElement prompt)
    {
        var abilities = ReadArray<PriorityAbility>(prompt, "priorityAbilities");
        if (abilities.Any(ability => ability == null || string.IsNullOrWhiteSpace(ability.Id)
                || ability.SourceCardKey == null || ability.SourceName == null || ability.Text == null
                || ability.EligibleHandKeys.IsDefault || ability.HandPlacementLimit < 0
                || ability.EligibleHandKeys.Any(string.IsNullOrWhiteSpace))
                || abilities.Select(ability => ability.Id).Distinct(StringComparer.Ordinal).Count() != abilities.Length) throw Invalid();
        return abilities;
    }
    private static Card? ReadCard(JsonElement node, string key)
    {
        if (Present(node, key)) ValidateCardIdentityTypes(Field(node, key));
        var card = Optional<Card>(node, key);
        ValidateCard(card);
        return card;
    }
    private static void ValidateCardIdentityTypes(JsonElement card)
    {
        Object(card);
        foreach (var property in card.EnumerateObject())
            if ((property.Name.Equals("key", StringComparison.OrdinalIgnoreCase)
                    || property.Name.Equals("visualId", StringComparison.OrdinalIgnoreCase)
                    || property.Name.Equals("combatId", StringComparison.OrdinalIgnoreCase))
                && property.Value.ValueKind != JsonValueKind.String) throw Invalid();
    }
    private static void ValidateCard(Card? card)
    {
        if (card != null && (card.Key == null || card.VisualId == null || card.CombatId == null || card.Name == null)) throw Invalid();
        BlockingCapacityFacts.Validate(card);
    }
    private static T? Optional<T>(JsonElement node, string key) where T : class => !Present(node, key) ? null
        : Field(node, key).Deserialize<T>(ForgeSnapshotDecoder.Json) ?? throw Invalid();
    private static ImmutableArray<T> ReadArray<T>(JsonElement node, string key) => Array(node, key).Select(value =>
        value.Deserialize<T>(ForgeSnapshotDecoder.Json) ?? throw Invalid()).ToImmutableArray();
    private static JsonElement Field(JsonElement node, string key) => node.TryGetProperty(key, out var value) ? value : default;
    private static bool Present(JsonElement node, string key) => Field(node, key).ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined);
    private static ImmutableArray<JsonElement> Array(JsonElement node, string key, bool required = false)
    {
        var field = Field(node, key);
        if (field.ValueKind == JsonValueKind.Undefined && !required) return [];
        return field.ValueKind == JsonValueKind.Array ? field.EnumerateArray().ToImmutableArray() : throw Invalid();
    }
    private static string Text(JsonElement node, string key, string fallback = "", bool required = false)
    {
        var value = Field(node, key);
        if (value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined && !required) return fallback;
        return value.ValueKind == JsonValueKind.String ? value.GetString()! : throw Invalid();
    }
    private static bool Flag(JsonElement node, string key, bool required = false)
    {
        var value = Field(node, key);
        if (value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined && !required) return false;
        return value.ValueKind is JsonValueKind.True or JsonValueKind.False ? value.GetBoolean() : throw Invalid();
    }
    private static int Integer(JsonElement node, string key) => Field(node, key).TryGetInt32(out int number) ? number : throw Invalid();
    private static int? NullableInteger(JsonElement node, string key) => Present(node, key) ? Integer(node, key) : null;
    private static void Object(JsonElement value) { if (value.ValueKind != JsonValueKind.Object) throw Invalid(); }
    private static IOException Invalid() => new("The rules provider published an unsupported or contradictory decision schema.");
}
