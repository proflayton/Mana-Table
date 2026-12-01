using System.Collections.Immutable;
using System.Globalization;
using Mana.Contracts;

namespace Mana.AI;

/// <summary>
/// A bounded, deterministic whole-seat baseline. Rules offers own legality;
/// public characteristics and typed effect/cost facts own its estimates. This
/// is a heuristic player, not a solver or proof of socially engaging play.
/// </summary>
public sealed class CasualCommanderPolicy : IAiPolicy
{
    public CasualCommanderOptions Options { get; }
    public AiPolicyDescriptor Descriptor { get; }

    public CasualCommanderPolicy() : this(new CasualCommanderOptions(TargetedModeEvaluation: true)) { }

    public CasualCommanderPolicy(CasualCommanderOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (options.LibraryAcquisitionEvaluation && !options.AttachmentEvaluation)
            throw new ArgumentException("The acquisition candidate requires full attachment evaluation.", nameof(options));
        if (options.UncertainLifeRiskEvaluation && (!options.AttachmentEvaluation || options.LibraryAcquisitionEvaluation))
            throw new ArgumentException("The life-risk candidate cannot compose acquisition or attachment ablation.", nameof(options));
        if (options.TargetedModeEvaluation && (!options.AttachmentEvaluation || options.LibraryAcquisitionEvaluation || options.UncertainLifeRiskEvaluation))
            throw new ArgumentException("The targeted-mode candidate cannot compose other experiments.", nameof(options));
        Options = options;
        Descriptor = new(Options.TargetedModeEvaluation ? AiExperimentPolicyRegistry.TargetedModeFactoryId
                : Options.UncertainLifeRiskEvaluation ? AiExperimentPolicyRegistry.UncertainLifeRiskFactoryId
                : Options.LibraryAcquisitionEvaluation ? "casual-commander.v7.library-acquisition.v1"
                : Options.AttachmentEvaluation ? "casual-commander.v6" : "casual-commander.v6.attachment-ablation.v1",
            AiTasks.All, AiPriorityAutomation.NoResponse);
    }

    public Task<AiProposal> EvaluateAsync(AiDecisionRequest request, CancellationToken cancellation)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellation.ThrowIfCancellationRequested();
        if (!request.Work.TrySpend()) return Task.FromResult<AiProposal>(AiProposal.Unavailable.FromWorkLimit(request.Work));
        var state = request.Frame.State;
        var decision = state.Decision!;
        AiProposal result = decision.Payload switch {
            PriorityPayload priority => Priority(request, priority),
            OpeningHandPayload opening => Opening(request, opening),
            PaymentPayload payment => Payment(request, payment),
            AttackPayload attack => Attackers(request, attack),
            BlockPayload block => Blockers(request, block),
            TargetSelectionPayload target => Select(request, target.Complete, target.Cancel, target.Range, target.Players),
            EntitySelectionPayload entity => Select(request, entity.Complete, entity.Cancel, entity.Range, entity.Players),
            ConfirmationPayload confirmation => Confirmation(request, confirmation),
            AbilityChoicePayload ability => Choices(request, ability.Selection, false),
            OptionsPayload options => OptionsChoice(request, options),
            OrderingPayload ordering => Choices(request, ordering.Selection, true),
            RevealPayload => Answer(request, new AcknowledgeReveal(state.Id, decision.Id), "acknowledge-reveal"),
            NumberPayload number => Number(request, number, cancellation),
            TextPayload => Text(request),
            AllocationPayload allocation => Allocate(request, allocation),
            _ => Missing("decision-family")
        };
        cancellation.ThrowIfCancellationRequested();
        return Task.FromResult(result);
    }

    private AiProposal Priority(AiDecisionRequest request, PriorityPayload priority)
    {
        var state = request.Frame.State;
        var offers = Offers(request).ToArray();
        var reservation = AiTurnPlanner.Interaction(request);
        var candidates = new List<(Offered Offer, double Score, bool Preserve)>();
        bool limited = false, waitingForDevelopment = false;
        foreach (var offer in offers.Where(offer => !offer.Semantics.ManaAbility && offer.Semantics.Affordability != ActionAffordability.Unavailable
                && offer.Semantics.TargetsAvailable != false
                && !request.History.HasAttemptedRoute(state, offer.Set.SourceCardId, offer.Semantics))
            .OrderBy(offer => offer.Semantics.Effect == ActionEffectKind.Land || offer.Action.Kind == "play" ? 0 : 1)
            .ThenBy(offer => offer.Semantics.StableId, StringComparer.Ordinal).ThenBy(offer => offer.Source.VisualId, StringComparer.Ordinal)) {
            if (request.Work.Remaining <= 4) { limited = true; break; }
            var local = request with { Work = request.Work.CreateSlice(512, 4) };
            if (AiTurnPlanner.WaitForOwnDevelopment(local, offer.Set, offer.Action, offer.Semantics)) {
                waitingForDevelopment = true;
                continue;
            }
            double score = ActionScore(local, offer, offers);
            bool response = reservation != null && AiTurnPlanner.Matches(reservation, offer.Set.SourceCardId, offer.Semantics);
            int tax = CardViews.FindActionSource(state, offer.Set.SourceCardKey)?.Zone == "Command" && offer.Action.Kind == "cast" ? offer.Source.CommanderTax : 0;
            bool preserve = reservation == null || !response && AiTurnPlanner.Preserves(local, offer.Semantics, reservation, tax);
            if (score > 0 && reservation != null && !response && !preserve) score -= AiTurnPlanner.Opportunity(local, reservation);
            if (local.Work.WasExceeded) { limited = true; continue; }
            if (score > 0) candidates.Add((offer, score, preserve));
        }
        if (request.Work.WasExceeded) return AiProposal.Unavailable.FromWorkLimit(request.Work);
        foreach (var candidate in candidates.OrderByDescending(candidate => candidate.Score)
            .ThenBy(candidate => candidate.Offer.Semantics.StableId, StringComparer.Ordinal)) {
            var offer = candidate.Offer;
            string reason = AttemptReason(state.Turn, offer.Semantics.StableId.Length > 0 ? offer.Semantics.StableId
                : offer.Source.VisualId + ":" + offer.Action.Kind + ":" + offer.Semantics.Effect);
            // A cast which reaches payment and is cancelled must not be tried
            // forever. A supported repeatable activation needs its own actual
            // resolved effect and renewed resource before reconsideration.
            if (request.History.HasAttemptedRoute(state, offer.Set.SourceCardId, offer.Semantics)) continue;
            bool response = reservation != null && AiTurnPlanner.Matches(reservation, offer.Set.SourceCardId, offer.Semantics);
            var nextReservation = candidate.Preserve ? reservation : null;
            if (reservation == null && offer.Action.Kind == "cast") {
                int tax = CardViews.FindActionSource(state, offer.Set.SourceCardKey)?.Zone == "Command" ? offer.Source.CommanderTax : 0;
                foreach (var following in candidates.Where(item => item.Offer.Set.SourceCardId != offer.Set.SourceCardId)
                    .OrderByDescending(item => item.Score).ThenBy(item => item.Offer.Semantics.StableId, StringComparer.Ordinal).Take(8)) {
                    nextReservation = AiTurnPlanner.FollowUp(request, following.Offer.Set, following.Offer.Action,
                        following.Offer.Semantics, offer.Semantics, tax);
                    if (nextReservation != null) break;
                }
            }
            return AiTurnPlanner.Remember(request,
                Answer(request, new UseOfferedAction(state.Id, state.Decision!.Id, offer.Set.SourceCardKey, offer.Action.Id), reason),
                response && reservation?.Purpose == AiReservationPurpose.Interaction ? AiPlanPurpose.Respond
                    : nextReservation?.Purpose == AiReservationPurpose.Interaction ? AiPlanPurpose.HoldInteraction : AiPlanPurpose.Develop,
                nextReservation);
        }
        return priority.Pass.Enabled ? AiTurnPlanner.Remember(request,
            Answer(request, new PassPriority(state.Id, state.Decision!.Id), limited ? "priority-bounded-search"
                : waitingForDevelopment ? "priority-wait-for-own-development" : "priority-no-profitable-route"),
            reservation?.Purpose == AiReservationPurpose.Interaction ? AiPlanPurpose.HoldInteraction : AiPlanPurpose.Develop, reservation)
            : Missing("required-priority-route");
    }

    private double ActionScore(AiDecisionRequest request, Offered offer, Offered[] offers)
    {
        if (!request.Work.TrySpend()) return -1;
        var semantic = offer.Semantics;
        if (!CanInitiate(request, semantic)) return -1;
        if (semantic.Effect == ActionEffectKind.Land || offer.Action.Kind == "play") return 1000;
        if (semantic.Effect == ActionEffectKind.Unknown && offer.Action.Kind != "cast" && semantic.OperationGraph.Operations.IsDefaultOrEmpty) return -1;
        var state = request.Frame.State;
        bool investment = semantic.Costs.Where(cost => cost.Kind == ActionCostKind.Mana)
            .SelectMany(cost => cost.ManaSymbols).Any(symbol => symbol.Trim('{', '}') == "X");
        if (investment) {
            var source = CardViews.FindActionSource(state, offer.Set.SourceCardKey);
            int tax = source?.Zone == "Command" && offer.Action.Kind == "cast" ? source.Value.Card.CommanderTax : 0;
            var funding = AiManaPlanner.ForActionInvestment(request with { Work = request.Work.CreateSlice(256, reserve: 4) }, semantic, 1, tax);
            // X=0 can be rules-legal while doing little for this baseline. Wait
            // for a positive nominal investment without removing that offer.
            if (funding.Status != AiManaPlanStatus.Funded) return -1;
        } else if (semantic.Affordability == ActionAffordability.Unknown && !PlausiblyFunded(request, semantic, offers)) return -1;
        var assessment = CasualActionAssessment.Evaluate(state, semantic.OperationGraph, request.Work, offer.Source, Options.AttachmentEvaluation);
        if (assessment.Status is CasualAssessmentStatus.BudgetExceeded or CasualAssessmentStatus.SearchLimited) return -1;
        bool modeled = assessment.Status is CasualAssessmentStatus.Estimated or CasualAssessmentStatus.EstimatedPartial;
        // A modal root can have no targets while its choices do. Exploration
        // cannot justify paying for an unassessed target trade in a later mode.
        bool targetedChoice = Options.TargetedModeEvaluation && semantic.OperationGraph.Operations.Any(node => node.Targets != null)
            && semantic.OperationGraph.Operations.Any(node => node.Links.Any(link => link.Kind == OperationLinkKind.Choice));
        if (!modeled && (targetedChoice || semantic.Targeted && semantic.Effect is ActionEffectKind.Unknown or ActionEffectKind.Attach)) return -1;
        double value = modeled ? assessment.Value : !semantic.OperationGraph.Operations.IsDefaultOrEmpty
            ? offer.Action.Kind == "cast" ? 2 : CasualActionAssessment.IsConservativeOwnBenefit(state, semantic.OperationGraph, request.Work) ? 1 : -1
            : semantic.Effect switch {
            ActionEffectKind.Permanent => 8 + CasualTableAssessment.CardValue(offer.Source),
            ActionEffectKind.Draw => 8 + Math.Min(4, semantic.EffectAmount ?? 1) * 2,
            ActionEffectKind.Token => 9 + Math.Min(5, semantic.EffectAmount ?? 1),
            ActionEffectKind.AddCounters or ActionEffectKind.Untap or ActionEffectKind.Search => 8,
            ActionEffectKind.Damage or ActionEffectKind.Destroy or ActionEffectKind.Exile or ActionEffectKind.Bounce => 6,
            ActionEffectKind.CounterSpell => -1,
            ActionEffectKind.LifeGain => state.Viewer!.Life < 15 ? 7 : 2,
            ActionEffectKind.LifeLoss or ActionEffectKind.Discard or ActionEffectKind.Mill or ActionEffectKind.Tap => 3,
            ActionEffectKind.RemoveCounters => 2,
            ActionEffectKind.ChangeControl => 9,
            _ => offer.Action.Kind == "cast" ? 2 : -1
        };
        // An unknown counter consequence must not become a profitable cast via
        // the generic exploration fallback above.
        if (!modeled && (semantic.Effect == ActionEffectKind.CounterSpell
                || semantic.OperationGraph.Operations.Any(node => node.Effect == ActionEffectKind.CounterSpell))) return -1;
        // The offered outcome owns body value. A physical creature can also
        // supply a nonpermanent route, and Permanent already prices its body.
        foreach (var cost in semantic.Costs) value -= cost.Kind switch {
            ActionCostKind.Life => (cost.Amount ?? 4) * (state.Viewer!.Life < 12 ? 3 : .35),
            ActionCostKind.Sacrifice => cost.FromSource ? CasualTableAssessment.OpportunityCost(state, offer.Source,
                CardViews.FindActionSource(state, offer.Set.SourceCardKey)?.Zone ?? "Battlefield") : (cost.Amount ?? 1) * 4,
            ActionCostKind.Discard => (cost.Amount ?? 1) * 3,
            ActionCostKind.Exile => (cost.Amount ?? 1) * 2,
            ActionCostKind.Other => 8,
            _ => 0
        };
        if (value <= 0) return value;
        return value + (semantic.Affordability == ActionAffordability.Payable ? .5 : 0)
            + CasualTableAssessment.Tie(request.Seed, offer.Semantics.StableId + offer.Source.VisualId) * .1;
    }

    private static bool PlausiblyFunded(AiDecisionRequest request, ActionSemantics semantic, Offered[] offers)
    {
        var offer = offers.FirstOrDefault(offer => offer.Semantics.ActionId == semantic.ActionId);
        var source = offer == null ? null : CardViews.FindActionSource(request.Frame.State, offer.Set.SourceCardKey);
        int tax = source?.Zone == "Command" && offer!.Action.Kind == "cast" ? source.Value.Card.CommanderTax : 0;
        var plan = AiManaPlanner.ForAction(request with { Work = request.Work.CreateSlice(256, reserve: 4) }, semantic, tax);
        // Starting an optional cost commits real resources. Require a finite
        // nominal witness rather than exploring an unknown producer dependency
        // by tapping permanents and cancelling afterward. Unknown stays unknown:
        // the route remains offered, and authoritative payable knowledge bypasses
        // this strategy. Discounts, convoke and dependent producers need richer
        // funding facts before this baseline can plan those unsupported cases.
        return plan.Status == AiManaPlanStatus.Funded;
    }

    private static AiProposal Opening(AiDecisionRequest request, OpeningHandPayload opening)
    {
        var state = request.Frame.State;
        var hand = state.Viewer!.Zone("Hand").Cards;
        int lands = hand.Count(CasualTableAssessment.IsLand);
        bool keep = lands >= 2 && lands <= Math.Max(4, hand.Length - 2)
            || hand.Length <= 4 || opening.Consequence is { NextHandSize: < 5 };
        if (!keep && opening.Mulligan.Enabled)
            return Answer(request, new MulliganOpeningHand(state.Id, state.Decision!.Id), "opening-seek-resources");
        return opening.Keep.Enabled ? Answer(request, new KeepOpeningHand(state.Id, state.Decision!.Id), "opening-keep-playable-hand")
            : opening.Mulligan.Enabled ? Answer(request, new MulliganOpeningHand(state.Id, state.Decision!.Id), "opening-required-redraw") : Missing("opening-answer");
    }

    private static AiProposal Payment(AiDecisionRequest request, PaymentPayload payment)
    {
        var state = request.Frame.State;
        if (payment.Pay.Enabled) return Answer(request, new PayMana(state.Id, state.Decision!.Id), "payment-commit-funded-cost");
        if (request.Frame.Semantics.Payment is { } provenance && provenance.PayerId != state.ViewerId)
            return payment.Cancel.Enabled ? Answer(request, new CancelPayment(state.Id, state.Decision!.Id), "payment-payer-resource-scope")
                : Missing("payment-payer-resource-scope");
        var reservation = request.Plan?.Reservations.FirstOrDefault();
        var funding = AiManaPlanner.ForPayment(request with { Work = request.Work.CreateSlice(256, reserve: 4) }, preserve: reservation);
        if (reservation != null && funding.Status is AiManaPlanStatus.Unknown or AiManaPlanStatus.BudgetExceeded) {
            // Pool permissions authorize the next unit only. A color with two
            // units can cover a generic bill even when the conservative planner
            // cannot certify both spends. Follow a fresh unreserved permission,
            // then observe again; do not discard the answer to manufacture a
            // full assignment from protected mana.
            string? safeColor = request.Frame.Domain.PoolManaColors
                .Where(color => state.Viewer!.Mana.GetValueOrDefault(color) > reservation.PoolMana.GetValueOrDefault(color))
                .OrderByDescending(color => ManaFit(request.Frame.Semantics.UnpaidMana, [color]))
                .ThenBy(color => color, StringComparer.Ordinal).FirstOrDefault();
            if (safeColor != null) return Answer(request, new SpendPoolMana(state.Id, state.Decision!.Id, safeColor), "payment-preserve-reserve-current-pool");
        }
        bool abandon = reservation != null && funding.Status != AiManaPlanStatus.Funded;
        if (abandon) funding = AiManaPlanner.ForPayment(request with { Work = request.Work.CreateSlice(256, reserve: 4) });
        if (funding.Status == AiManaPlanStatus.Shortfall && payment.Cancel.Enabled
            && request.Frame.Semantics.Payment is { Mandatory: false, Purpose: PaymentPurpose.TriggeredAbilityCost or PaymentPurpose.EffectCost })
            return Answer(request, new CancelPayment(state.Id, state.Decision!.Id), "decline-unfunded-optional-effect-cost");
        // Optional assignment optimization has its own allowance. When it runs
        // out, the exact current offered-resource fallback can still make a
        // legal next step; it does not turn search incompleteness into a table
        // fault or publish a partial funding witness.
        if (request.Work.WasExceeded) return AiProposal.Unavailable.FromWorkLimit(request.Work);
        if (funding.Status == AiManaPlanStatus.Funded && funding.Steps.FirstOrDefault() is { } step) {
            if (step is AiManaStep.Pool pool)
                return PaymentAnswer(new SpendPoolMana(state.Id, state.Decision!.Id, pool.Color), "payment-follow-assignment-pool");
            if (step is AiManaStep.Source producer && Offers(request).FirstOrDefault(offer =>
                    offer.Set.SourceCardKey == producer.SourceCardKey && offer.Action.Id == producer.ActionId) is { } planned
                && CanInitiate(request, planned.Semantics)) {
                var action = new UseOfferedAction(state.Id, state.Decision!.Id, producer.SourceCardKey, producer.ActionId);
                var exact = action with {
                    ManaOutput = new(producer.Output.Where(pair => pair.Value > 0).ToImmutableDictionary())
                };
                // Funding describes the intended resources; only the current
                // offered capability authorizes selecting an exact output.
                // Other routes retain their ordinary activation/cost/choice path.
                return PaymentAnswer(request.Frame.Allows(exact) ? exact : action, "payment-follow-assignment-source");
            }
        }
        var sources = Offers(request).Where(offer => offer.Semantics.ManaAbility && offer.Semantics.ManaAmount > 0
                && offer.Semantics.Affordability != ActionAffordability.Unavailable
                && offer.Semantics.PaymentManaColors is not { IsEmpty: true }
                && CanInitiate(request, offer.Semantics))
            .OrderByDescending(offer => ManaFit(request.Frame.Semantics.UnpaidMana, offer.Semantics.PaymentManaColors ?? offer.Semantics.ManaColors))
            .ThenBy(offer => ManaCost(offer)).ThenByDescending(offer => offer.Semantics.ManaAmount)
            .ThenBy(offer => CasualTableAssessment.Tie(request.Seed, offer.Semantics.StableId + offer.Source.VisualId)).ToArray();
        // A producer's output cannot fund its own unpaid activation. Require a
        // separate prerequisite witness before exploring a dependent route.
        // Start it before spending that prerequisite pool on the outer bill.
        foreach (var source in sources.Where(offer => HasManaPrerequisite(offer.Semantics))) {
            if (source.Semantics.Affordability != ActionAffordability.Payable
                && AiManaPlanner.ForAction(request with { Work = request.Work.CreateSlice(128, reserve: 4) }, source.Semantics).Status != AiManaPlanStatus.Funded)
                continue;
            return PaymentAnswer(new UseOfferedAction(state.Id, state.Decision!.Id, source.Set.SourceCardKey, source.Action.Id), "payment-fund-dependent-producer");
        }
        if (!request.Frame.Domain.PoolManaColors.IsDefaultOrEmpty) {
            string color = request.Frame.Domain.PoolManaColors
                .OrderByDescending(color => ManaFit(request.Frame.Semantics.UnpaidMana, [color]))
                .ThenBy(color => CasualTableAssessment.Tie(request.Seed, color)).First();
            return PaymentAnswer(new SpendPoolMana(state.Id, state.Decision!.Id, color), "payment-spend-current-pool");
        }
        var free = sources.FirstOrDefault(offer => !HasManaPrerequisite(offer.Semantics));
        if (free != null) return PaymentAnswer(new UseOfferedAction(state.Id, state.Decision!.Id, free.Set.SourceCardKey, free.Action.Id), "payment-use-offered-resource");
        return payment.Cancel.Enabled ? Answer(request, new CancelPayment(state.Id, state.Decision!.Id), "payment-no-funding-plan") : Missing("payment-source");

        AiProposal PaymentAnswer(DecisionCommand command, string reason)
            => abandon ? AiTurnPlanner.AbandonReservation(request, Answer(request, command, reason)) : Answer(request, command, reason);
    }
    private static bool CanInitiate(AiDecisionRequest request, ActionSemantics semantic)
        => AiTerminalRisk.CanInitiate(request.Frame.State, semantic.OperationGraph, request.Work)
            // Older/incomplete providers may supply only a terminal headline.
            && !(semantic.OperationGraph.Operations.IsEmpty
                && (semantic.Effect == ActionEffectKind.LoseGame || semantic.Effects.Contains(ActionEffectKind.LoseGame)));
    private static bool HasManaPrerequisite(ActionSemantics semantic) => semantic.Costs.Any(cost => cost.Kind == ActionCostKind.Mana
        && (cost.Amount != 0 || cost.ManaSymbols.Any(symbol => !int.TryParse(symbol.Trim('{', '}'), NumberStyles.None, CultureInfo.InvariantCulture, out int amount) || amount != 0)));
    private static double ManaCost(Offered offer) => offer.Semantics.Costs.Sum(cost => cost.Kind switch {
        ActionCostKind.Sacrifice => (cost.FromSource ? CasualTableAssessment.CardValue(offer.Source) : 5) + 10,
        ActionCostKind.Life => (cost.Amount ?? 4) * 2, ActionCostKind.Discard => 15,
        ActionCostKind.RemoveCounters => 3, ActionCostKind.Other => 30, ActionCostKind.Mana => 20, _ => 0 });
    private static int ManaFit(ImmutableArray<string> unpaid, ImmutableArray<string> colors)
    {
        int colored = 0;
        foreach (string shard in unpaid) {
            string[] parts = shard.Trim('{', '}').Split('/');
            if (parts.Any(part => part is "W" or "U" or "B" or "R" or "G" or "C"))
                colored += colors.Count(color => parts.Contains(color.Trim('{', '}'))) * 10;
        }
        return colored;
    }
    private static double ManaFit(ImmutableArray<ManaBillPart> unpaid, string offered)
    {
        string color = offered.Trim('{', '}');
        double colored = 0;
        bool generic = false;
        foreach (var part in unpaid) {
            string[] shards = part.Symbol.Trim('{', '}').Split('/');
            if (color is "W" or "U" or "B" or "R" or "G" or "C" && shards.Contains(color))
                colored += (double)part.Count * 10;
            generic |= part.Count > 0 && shards.Any(shard => int.TryParse(shard, NumberStyles.None, CultureInfo.InvariantCulture, out int amount) && amount > 0);
        }
        // A convoke {1} is a generic contribution, never a claim to produce or
        // spend {C}. Preserve fixed-color needs before generic contributions.
        return colored > 0 ? colored : generic ? 1 : 0;
    }

    private AiProposal Select(AiDecisionRequest request, DecisionReply complete, DecisionReply cancel, SelectionRange? range, ImmutableArray<int> players)
    {
        var state = request.Frame.State;
        if (state.Decision!.Payload is EntitySelectionPayload { ManaReduction.RemainingManaParts.IsEmpty: true })
            return complete.Enabled ? Answer(request, new CompleteSelection(state.Id, state.Decision.Id), "selection-mana-reduction-complete")
                : Missing("mana-reduction-completion");
        var intent = EffectiveIntent(request.Frame.Semantics);
        bool cost = request.Frame.Semantics.SelectionIsCost || intent is DecisionIntent.Discard or DecisionIntent.Sacrifice;
        // An already legal subset needs no extra recipient. Unknown effect
        // direction is not positive value, even when the counter type is known;
        // coupled transfers cannot be priced as free counter creation.
        bool unknownOptional = !cost && complete.Enabled && intent == DecisionIntent.Unknown;
        bool damage = intent == DecisionIntent.Damage || request.Frame.Semantics.OperationGraph.Operations
            .Any(node => node.Id == request.Frame.Semantics.OperationId && node.Effect == ActionEffectKind.Damage);
        bool attachment = request.Frame.Semantics.OperationGraph.Operations
            .Any(node => node.Id == request.Frame.Semantics.OperationId && node.Effect == ActionEffectKind.Attach);
        var cards = CardViews.InZones(state).Where(item => item.Card.Selectable && item.Card.Key.Length > 0 && !item.Card.Highlighted)
            .GroupBy(item => item.Card.Key).Select(group => group.First())
            .Where(item => !cost || !AiTurnPlanner.ConflictsWithPendingSourceCosts(request, CardViews.Identity(item.Card))).ToArray();
        int selectedCards = CardViews.InZones(state).Where(item => item.Card.Selectable && item.Card.Highlighted)
            .Select(item => item.Card.Key).Distinct(StringComparer.Ordinal).Count();
        // A local damage estimate can compare the first recipient without
        // knowing a divided total, coupled follow-up or extra-target bill. It
        // cannot justify growing an already legal bundle. Keep required target
        // answers legal; optional additions require a complete nominal estimate.
        bool stagedDamage = damage && !cost && complete.Enabled
            && (selectedCards > 0 || !request.Frame.Semantics.SelectedPlayers.IsEmpty);
        int retained = (int)Math.Min(int.MaxValue, Math.Max(64L,
            Math.Max(0L, (long)(range?.Min ?? 0) - selectedCards - request.Frame.Semantics.SelectedPlayers.Length) + 1));
        // Complete a staged selection as soon as the engine permits it. This
        // avoids toggling the same targets or paying an optional cost repeatedly.
        if (complete.Enabled && (range?.Min > 0 || cards.Length == 0 && players.IsEmpty))
            return Answer(request, new CompleteSelection(state.Id, state.Decision!.Id), "selection-complete");
        var options = new List<(DecisionCommand Command, double Score, double Tie, bool PreservesFunding, bool Assessed)>();
        bool limited = false;
        foreach (var occurrence in cards.OrderBy(item => CardViews.Identity(item.Card), StringComparer.Ordinal)) {
            if (request.Work.Remaining <= retained) { limited = true; break; }
            var localWork = request.Work.CreateSlice(128, retained);
            if (!localWork.TrySpend()) { limited = true; break; }
            var card = occurrence.Card;
            // A masked face deliberately lacks a visual identity. Its current
            // opaque occurrence still identifies a legal recipient without
            // disclosing the concealed printed card.
            string identity = CardViews.Identity(card);
            double value = cost ? CasualTableAssessment.OpportunityCost(state, card, occurrence.Zone) : CasualTableAssessment.CardValue(card);
            bool own = occurrence.PlayerId == state.ViewerId;
            double benefit = AiPlayerRelations.Benefit(state, occurrence.PlayerId);
            bool opponent = AiPlayerRelations.Opponent(state, occurrence.PlayerId);
            bool assessed = intent != DecisionIntent.Unknown && !attachment;
            double score = cost ? (own ? 100 - value : -100)
                : IsBenefit(intent) ? (benefit > 0 ? benefit * (100 + value) : benefit < 0 ? -100 : -1)
                : damage ? (opponent ? DamageThreat(occurrence.PlayerId) : benefit > 0 ? -100 : -1)
                : IsHarm(intent) ? (opponent ? 20 + value + CasualTableAssessment.OpponentScore(request, occurrence.PlayerId) : benefit > 0 ? -100 : -1)
                : 1 + CasualTableAssessment.Tie(request.Seed, identity);
            if (stagedDamage || unknownOptional) score = double.NegativeInfinity;
            if (!cost && request.Frame.Semantics.OperationId is { } operation) {
                var assessment = CasualActionAssessment.Target(state, request.Frame.Semantics.OperationGraph, operation,
                    new(identity, SemanticEntityKind.Card, identity, ControllerId: occurrence.PlayerId), localWork,
                    CardViews.Source(state, state.Decision!), Options.AttachmentEvaluation);
                if (assessment.Status == CasualAssessmentStatus.BudgetExceeded) return AiProposal.Unavailable.FromWorkLimit(localWork);
                if (assessment.Status == CasualAssessmentStatus.SearchLimited) { score = double.NegativeInfinity; limited = true; }
                if (assessment.Status == CasualAssessmentStatus.Estimated
                    || !stagedDamage && assessment.Status == CasualAssessmentStatus.EstimatedPartial) {
                    assessed = true;
                    score = assessment.Value
                        + (assessment.Value > 0 && opponent ? Math.Clamp(CasualTableAssessment.OpponentScore(request, occurrence.PlayerId) * .01, 0, .25) : 0);
                }
            }
            if (!cost && benefit == 0 && score == 0) score = -1;
            bool preservesFunding = cost && AiTurnPlanner.PreservesCurrentCostFunding(request with { Work = localWork }, identity);
            options.Add((new SelectCard(state.Id, state.Decision!.Id, card.Key), score,
                CasualTableAssessment.Tie(request.Seed, identity), preservesFunding, assessed));
        }
        foreach (int player in players.Where(player => !request.Frame.Semantics.SelectedPlayers.Contains(player)).Order()) {
            if (request.Work.Remaining <= retained) { limited = true; break; }
            var localWork = request.Work.CreateSlice(128, retained);
            if (!localWork.TrySpend()) { limited = true; break; }
            double benefit = AiPlayerRelations.Benefit(state, player);
            bool opponent = AiPlayerRelations.Opponent(state, player);
            bool assessed = intent != DecisionIntent.Unknown && !attachment;
            double score = intent == DecisionIntent.StartingPlayer ? (player == state.ViewerId ? 100 : 0)
                : IsBenefit(intent) || intent == DecisionIntent.Search ? (benefit > 0 ? benefit * 100 : benefit < 0 ? -100 : -1)
                : damage ? (opponent ? DamageThreat(player) : benefit > 0 ? -100 : -1)
                : IsHarm(intent) ? (opponent ? CasualTableAssessment.OpponentScore(request, player) : benefit > 0 ? -100 : -1)
                : CasualTableAssessment.Tie(request.Seed, player.ToString(CultureInfo.InvariantCulture));
            if (stagedDamage || unknownOptional) score = double.NegativeInfinity;
            if (!cost && request.Frame.Semantics.OperationId is { } operation) {
                var assessment = CasualActionAssessment.Target(state, request.Frame.Semantics.OperationGraph, operation,
                    new("player:" + player, SemanticEntityKind.Player, PlayerId: player), localWork,
                    CardViews.Source(state, state.Decision!), Options.AttachmentEvaluation);
                if (assessment.Status == CasualAssessmentStatus.BudgetExceeded) return AiProposal.Unavailable.FromWorkLimit(localWork);
                if (assessment.Status == CasualAssessmentStatus.SearchLimited) { score = double.NegativeInfinity; limited = true; }
                if (assessment.Status == CasualAssessmentStatus.Estimated
                    || !stagedDamage && assessment.Status == CasualAssessmentStatus.EstimatedPartial) {
                    assessed = true;
                    score = assessment.Value
                        + (assessment.Value > 0 && opponent ? Math.Clamp(CasualTableAssessment.OpponentScore(request, player) * .01, 0, .25) : 0);
                }
            }
            if (!cost && benefit == 0 && score == 0) score = -1;
            options.Add((new SelectPlayer(state.Id, state.Decision!.Id, player), score,
                CasualTableAssessment.Tie(request.Seed, player.ToString(CultureInfo.InvariantCulture)), false, assessed));
        }
        if (!cost && !complete.Enabled && cancel.Enabled && options.Count == 0 && (intent == DecisionIntent.Unknown || attachment))
            return Answer(request, new CancelSelection(state.Id, state.Decision!.Id), "selection-no-current-candidate");
        if (options.Count == 0 && !complete.Enabled) {
            if (cards.OrderBy(item => CardViews.Identity(item.Card), StringComparer.Ordinal).FirstOrDefault().Card is { } fallbackCard)
                return Answer(request, new SelectCard(state.Id, state.Decision!.Id, fallbackCard.Key), "selection-required-bounded-candidate");
            if (players.Where(player => !request.Frame.Semantics.SelectedPlayers.Contains(player)).Order().Select(player => (int?)player).FirstOrDefault() is { } fallbackPlayer)
                return Answer(request, new SelectPlayer(state.Id, state.Decision!.Id, fallbackPlayer), "selection-required-bounded-candidate");
        }
        // A known useful attachment recipient outranks unassessed seeded or
        // legacy-intent scores. Unknown recipients retain no invented utility;
        // the ordinary legal fallback remains when no assessed benefit exists.
        var best = options.OrderByDescending(option => option.PreservesFunding)
            .ThenByDescending(option => !cost && attachment && option.Assessed && option.Score > 0)
            .ThenByDescending(option => option.Score)
            .ThenBy(option => option.Tie).FirstOrDefault();
        if (!cost && !complete.Enabled && cancel.Enabled && best.Command != null
            && (!best.Assessed && (intent == DecisionIntent.Unknown || attachment) || attachment && best.Score <= 0))
            return Answer(request, new CancelSelection(state.Id, state.Decision!.Id),
                best.Assessed ? "selection-decline-nonpositive-attachment" : "selection-cancel-unassessed-effect");
        if (best.Command != null && (((damage || unknownOptional) && !cost ? best.Score > 0 : best.Score >= 0) || !complete.Enabled)) return Answer(request, best.Command,
            best.PreservesFunding ? "selection-preserve-current-cost-funding"
                : limited ? "selection-bounded-known-candidate" : cost ? "selection-pay-lowest-opportunity-cost" : "selection-public-effect-recipient");
        if (complete.Enabled) return Answer(request, new CompleteSelection(state.Id, state.Decision!.Id), "selection-decline-optional-target");
        return cancel.Enabled ? Answer(request, new CancelSelection(state.Id, state.Decision!.Id), "selection-no-current-candidate") : Missing("required-selection");

        // Unknown damage carries no invented removal value. Keep the same small
        // social preference for card and player recipients, on the same scale
        // as the nudge used alongside known effect estimates.
        double DamageThreat(int player) => Math.Clamp(CasualTableAssessment.OpponentScore(request, player) * .01, 0, .25);
    }

    private AiProposal Confirmation(AiDecisionRequest request, ConfirmationPayload confirmation)
    {
        var state = request.Frame.State;
        if (confirmation.Decline == null) return Answer(request, new AcknowledgeDecision(state.Id, state.Decision!.Id), "acknowledge-required-step");
        bool decline = request.Frame.Semantics.SelectionIsCost && request.Frame.Semantics.Intent == DecisionIntent.Unknown;
        string declineReason = "decline-optional-cost";
        // This is parent context, not an affirmative-branch graph. A payment
        // confirmation can prevent its parent's harmful consequence; rejecting
        // Yes based on that consequence would invert the actual choice.
        if (!request.Frame.Semantics.SelectionIsCost) {
            var assessment = CasualActionAssessment.Evaluate(state, request.Frame.Semantics.OperationGraph,
                request.Work.CreateSlice(256, 4), CardViews.Source(state, state.Decision!), Options.AttachmentEvaluation);
            if (assessment.Status == CasualAssessmentStatus.Estimated && assessment.Value <= 0) {
                decline = true; declineReason = "decline-known-nonpositive-effect";
            } else if (assessment.Status is CasualAssessmentStatus.BudgetExceeded or CasualAssessmentStatus.SearchLimited
                || request.Frame.Semantics.OptionalTrigger && assessment.Status != CasualAssessmentStatus.Estimated
                && !CasualActionAssessment.IsConservativeOwnBenefit(state, request.Frame.Semantics.OperationGraph, request.Work)) {
                decline = true; declineReason = "decline-unassessed-effect";
            }
        }
        if (!decline && confirmation.Accept.Enabled) return Answer(request, new AcceptConfirmation(state.Id, state.Decision!.Id), "accept-offered-effect");
        if (confirmation.Decline.Enabled) return Answer(request, new DeclineConfirmation(state.Id, state.Decision!.Id), declineReason);
        return confirmation.Accept.Enabled ? Answer(request, new AcceptConfirmation(state.Id, state.Decision!.Id), "accept-required-effect") : Missing("confirmation-answer");
    }

    private AiProposal OptionsChoice(AiDecisionRequest request, OptionsPayload options)
    {
        if (options.CounterPayment is { } counter) return CounterChoice(request, counter);
        if (options.HandReduction is { } reduction) return ReduceHand(request, options.Selection, reduction);
        if (Options.UncertainLifeRiskEvaluation) {
            if (CasualUncertainLifeRisk.TryChoose(request, options, out int drawIndex))
                return Answer(request, new ChooseOptions(request.Frame.State.Id, request.Frame.State.Decision!.Id, [drawIndex]),
                    "choose-bounded-opponent-draw-under-own-life-exposure");
            if (request.Work.WasExceeded) return AiProposal.Unavailable.FromWorkLimit(request.Work);
        }
        if (Options.LibraryAcquisitionEvaluation && CasualLibraryAcquisition.TryChoose(request, options, out var indices))
            return Answer(request, new ChooseOptions(request.Frame.State.Id, request.Frame.State.Decision!.Id, indices),
                "choose-certified-library-basic-lands");
        return Choices(request, options.Selection, false);
    }

    private AiProposal Choices(AiDecisionRequest request, ChoiceSelection selection, bool ordering)
    {
        var state = request.Frame.State;
        if (ordering && request.Frame.Semantics.OrderingPurpose == DecisionOrderingPurpose.CostPayment) {
            var defaults = request.Frame.Semantics.DefaultOrder;
            if (!request.Work.TrySpend(defaults.Length)) return AiProposal.Unavailable.FromWorkLimit(request.Work);
            return Answer(request, new OrderOptions(state.Id, state.Decision!.Id, defaults), "order-engine-cost-payment-sequence");
        }
        bool lose = request.Frame.Semantics.SelectionIsCost || request.Frame.Semantics.Intent is DecisionIntent.Discard or DecisionIntent.Sacrifice;
        var scored = new List<(Choice Choice, double Score, bool Modeled)>();
        foreach (var choice in selection.Choices.OrderBy(choice => choice.Index)) {
            if (request.Work.Remaining <= 4) { scored.Add((choice, double.NegativeInfinity, false)); continue; }
            var local = request with { Work = request.Work.CreateSlice(256, 4) };
            double score = ChoiceScore(local, choice, lose, out bool modeled);
            scored.Add((choice, local.Work.WasExceeded ? double.NegativeInfinity : score, modeled));
        }
        var ordered = scored.OrderByDescending(item => !lose && item.Modeled && item.Score > 0)
            .ThenByDescending(item => item.Score).ThenBy(item => item.Choice.Index).ToArray();
        if (request.Work.WasExceeded) return AiProposal.Unavailable.FromWorkLimit(request.Work);
        int count = ordering ? selection.Range.Max : lose ? selection.Range.Min
            : Math.Clamp(ordered.Count(item => item.Score > 0 && (item.Modeled
                || item.Choice.Card != null && (IsBenefit(request.Frame.Semantics.Intent) || request.Frame.Semantics.Intent == DecisionIntent.Search))),
                selection.Range.Min, selection.Range.Max);
        var indices = ordered.Take(count).Select(item => item.Choice.Index).ToImmutableArray();
        DecisionCommand command = ordering ? new OrderOptions(state.Id, state.Decision!.Id, indices) : new ChooseOptions(state.Id, state.Decision!.Id, indices);
        return Answer(request, command, ordering ? "order-public-card-values" : "choose-offered-effect");
    }
    private static AiProposal ReduceHand(AiDecisionRequest request, ChoiceSelection selection, HandReductionContext reduction)
    {
        // Cleanup always submits discarded indices. Rank the smaller side of
        // the partition, updating existing opportunity costs as resources leave
        // the hypothetical hand. No future draws or resolutions are invented.
        bool keeping = reduction.MaximumHandSize < selection.Range.Min;
        int count = keeping ? reduction.MaximumHandSize : selection.Range.Min;
        var remaining = selection.Choices.OrderBy(choice => choice.Index).ToList();
        var selected = new HashSet<int>();
        var retained = new List<Card>();
        var faces = request.Frame.State.Viewer!.Zone("Hand").Cards.ToDictionary(CardViews.Identity, StringComparer.Ordinal);
        GameSnapshot WithHand(ImmutableArray<Card> hand) => request.Frame.State with {
            Players = request.Frame.State.Players.Select(player => player.Id != reduction.PlayerId ? player
                : player with { Zones = player.Zones.Select(zone => zone.Name != "Hand" ? zone : zone with {
                    Count = hand.Length, Cards = hand, TopCard = null }).ToImmutableArray() }).ToImmutableArray()
        };
        bool limited = false;
        while (selected.Count < count) {
            Choice? best = null; double bestScore = double.NegativeInfinity;
            var current = keeping ? null : WithHand(remaining.Select(choice => faces[choice.CardId]).ToImmutableArray());
            foreach (var choice in remaining) {
                if (request.Work.Remaining <= 4 || !request.Work.TrySpend()) { limited = true; break; }
                var face = faces[choice.CardId];
                var state = current ?? WithHand(retained.Append(face).ToImmutableArray());
                double score = CasualTableAssessment.OpportunityCost(state, face, "Hand") * (keeping ? 1 : -1)
                    + CasualTableAssessment.Tie(request.Seed, choice.CardId) * .1;
                if (best == null || score > bestScore) { best = choice; bestScore = score; }
            }
            // Optimization may stop early, but a required input still receives
            // a complete legal answer using its current offered indices.
            best ??= remaining[0];
            selected.Add(best.Index); retained.Add(faces[best.CardId]); remaining.Remove(best);
            if (limited) {
                foreach (var choice in remaining.Take(count - selected.Count)) selected.Add(choice.Index);
                break;
            }
        }
        return Answer(request, new ChooseOptions(request.Frame.State.Id, request.Frame.State.Decision!.Id,
            selection.Choices.Where(choice => keeping != selected.Contains(choice.Index)).Select(choice => choice.Index).ToImmutableArray()),
            limited ? "cleanup-required-bounded-candidate" : "cleanup-retain-current-hand-resources");
    }
    private double ChoiceScore(AiDecisionRequest request, Choice choice, bool lose, out bool modeled)
    {
        modeled = false;
        if (!request.Work.TrySpend()) return double.NegativeInfinity;
        var option = request.Frame.Semantics.Options.FirstOrDefault(option => option.Index == choice.Index);
        if (!lose && !AiTerminalRisk.CanInitiate(request.Frame.State, option?.OperationGraph ?? ActionOperationGraph.Unknown, request.Work))
            return double.NegativeInfinity;
        if (!lose && option is { Effect: ActionEffectKind.LoseGame, OperationGraph.Operations.IsEmpty: true })
            return double.NegativeInfinity;
        if (option?.Target is { Kind: SemanticEntityKind.Spell } target) {
            var semantics = request.Frame.Semantics;
            bool counter = semantics.Intent == DecisionIntent.Counter
                || semantics.OperationId is { } active && semantics.OperationGraph.Operations.Any(node =>
                    node.Id == active && node.Knowledge == SemanticKnowledge.Known && node.Effect == ActionEffectKind.CounterSpell);
            // A stack occurrence identifies the recipient, not why it is being
            // chosen. Copying or redirecting it does not prevent its effect.
            // Unknown optional purposes stay unvalued; required choices still
            // use the ordinary legal minimum rather than inventing avoidance.
            if (!counter) return double.NegativeInfinity;
            var avoided = CasualActionAssessment.CounterTarget(request.Frame.State, target, request.Work, Options.AttachmentEvaluation);
            modeled = avoided.Status == CasualAssessmentStatus.Estimated;
            return modeled ? avoided.Value : double.NegativeInfinity;
        }
        var assessment = CasualActionAssessment.Evaluate(request.Frame.State, option?.OperationGraph ?? ActionOperationGraph.Unknown,
            request.Work, CardViews.Source(request.Frame.State, request.Frame.State.Decision!), Options.AttachmentEvaluation);
        if (assessment.Status is CasualAssessmentStatus.BudgetExceeded or CasualAssessmentStatus.SearchLimited) return double.NegativeInfinity;
        if (assessment.Status is CasualAssessmentStatus.Estimated or CasualAssessmentStatus.EstimatedPartial) { modeled = true; return assessment.Value; }
        // An incomplete effect headline has no established recipient or net
        // benefit. Required fallbacks can still rank disclosed cards and mana;
        // they cannot outrank a completed favorable effect via a flat bonus.
        var face = CardViews.Choice(request.Frame.State, choice);
        string zone = face == null ? "" : CardViews.FindZoneOccurrence(request.Frame.State, CardViews.Identity(face))?.Zone
            ?? (request.Frame.Semantics.Intent == DecisionIntent.Discard ? "Hand" : "Battlefield");
        double card = face == null ? 0 : lose ? CasualTableAssessment.OpportunityCost(request.Frame.State, face, zone)
            : CasualTableAssessment.CardValue(face);
        double mana = choice.Mana.Length == 0 ? 0 : request.Frame.State.Decision?.Payload is OptionsPayload { ManaPaymentContext: { } payment }
            ? ManaFit(payment.UnpaidManaParts, choice.Mana) * 10 : ManaFit(request.Frame.Semantics.UnpaidMana, [choice.Mana]) * 10;
        return mana + (lose ? -card : card) + CasualTableAssessment.Tie(request.Seed, choice.Index.ToString(CultureInfo.InvariantCulture)) * .1;
    }

    private static AiProposal CounterChoice(AiDecisionRequest request, CounterPaymentChoice payment)
    {
        var option = payment.Options.OrderByDescending(option => option.Available - payment.Amount)
            .ThenBy(option => CasualTableAssessment.Tie(request.Seed, option.Type)).First();
        return Answer(request, new ChooseOptions(request.Frame.State.Id, request.Frame.State.Decision!.Id, [option.Index]), "payment-use-offered-counter-surplus");
    }

    private static AiProposal Number(AiDecisionRequest request, NumberPayload number, CancellationToken cancellation)
    {
        int initial = int.TryParse(number.Initial, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : number.Range?.Min ?? 0;
        int value = number.Range is { } range ? Math.Clamp(initial, range.Min, range.Max) : initial;
        if (number.Range is { } bounds && request.Frame.Semantics.Numeric is { Purpose: NumericDecisionPurpose.AnnounceX } numeric) {
            int copies = numeric.Costs.Where(cost => cost.Kind == ActionCostKind.Mana)
                .SelectMany(cost => cost.ManaSymbols).Count(symbol => symbol.Trim('{', '}') == "X");
            if (copies > 0) {
                // A modest nominal investment, preserving one mana where a
                // positive investment remains possible. This is a baseline
                // heuristic, not a valuation of arbitrary X-dependent effects.
                int maximum = Math.Min(bounds.Max, 6 / copies), minimum = Math.Max(1, bounds.Min);
                var work = request.Work.CreateSlice(512, reserve: 4);
                var bounded = request with { Work = work };
                int? completed = null;
                for (int reserve = 1; reserve >= 0 && completed == null && !work.WasExceeded; reserve--)
                    for (int x = minimum; x <= maximum; x++) {
                        var assessment = AiManaPlanner.ForNumericInvestment(bounded, x, reserve, cancellation);
                        if (assessment.Status == AiManaPlanStatus.Funded) completed = x;
                        if (assessment.Status is AiManaPlanStatus.BudgetExceeded or AiManaPlanStatus.Shortfall) break;
                    }
                if (completed is { } investment)
                    return Answer(request, new ChooseNumber(request.Frame.State.Id, request.Frame.State.Decision!.Id, investment),
                        "announce-x-nominal-investment");
            }
        }
        return Answer(request, new ChooseNumber(request.Frame.State.Id, request.Frame.State.Decision!.Id, value), "choose-published-number-bound");
    }
    private static AiProposal Text(AiDecisionRequest request)
    {
        var candidates = request.Frame.Semantics.LegalTextValues;
        if (candidates.IsDefaultOrEmpty) return Missing("legal-text-domain");
        string value = candidates.OrderBy(value => CasualTableAssessment.Tie(request.Seed, value)).First();
        return Answer(request, new EnterText(request.Frame.State.Id, request.Frame.State.Decision!.Id, value), "choose-published-text-domain");
    }

    private static AiProposal Allocate(AiDecisionRequest request, AllocationPayload allocation)
    {
        var state = request.Frame.State;
        int[] amounts = allocation.Recipients.Select(recipient => recipient.Minimum).ToArray();
        long remaining = allocation.Amount - amounts.Sum(amount => (long)amount);
        if (remaining < 0) return Missing("satisfiable-allocation");
        var ordered = allocation.Recipients.Select((recipient, index) => (Recipient: recipient, Index: index))
            .OrderBy(item => allocation.Kind == AllocationKind.Combat && item.Recipient.IsDefender ? 1 : 0)
            .ThenByDescending(item => Value(item.Recipient)).ToArray();
        if (allocation.Kind == AllocationKind.Combat) {
            foreach (var item in ordered.Where(item => !item.Recipient.IsDefender && item.Recipient.Lethal.HasValue)) {
                int add = (int)Math.Min(remaining, Math.Max(0, Math.Min(item.Recipient.Maximum, item.Recipient.Lethal!.Value) - amounts[item.Index]));
                amounts[item.Index] += add; remaining -= add;
            }
        }
        foreach (var item in ordered.OrderBy(item => allocation.Kind == AllocationKind.Combat && item.Recipient.IsDefender ? 0 : 1)) {
            if (item.Recipient.IsDefender && allocation.Kind == AllocationKind.Combat
                && allocation.Recipients.Where((recipient, index) => !recipient.IsDefender && recipient.Lethal is { } lethal && amounts[index] < lethal).Any()) continue;
            int add = (int)Math.Min(remaining, item.Recipient.Maximum - amounts[item.Index]);
            amounts[item.Index] += add; remaining -= add;
        }
        if (remaining != 0 || AllocationConstraints.Check(allocation, amounts) != null)
            return allocation.MaySkip ? Answer(request, new SkipAllocation(state.Id, state.Decision!.Id), "allocation-no-legal-distribution") : Missing("satisfiable-allocation");
        return Answer(request, new AllocateAmounts(state.Id, state.Decision!.Id, amounts.ToImmutableArray()), "allocate-with-authoritative-bounds");

        double Value(AllocationRecipient recipient)
        {
            var intent = EffectiveIntent(request.Frame.Semantics);
            int? controller = recipient.PlayerId ?? recipient.ControllerId
                ?? CardViews.FindZoneOccurrence(state, recipient.CardId)?.PlayerId;
            if (controller is { } player && (IsBenefit(intent) || IsHarm(intent) || allocation.Kind == AllocationKind.Combat)) {
                double benefit = AiPlayerRelations.Benefit(state, player);
                double worth = recipient.Card is { } card ? CasualTableAssessment.CardValue(card) : 1;
                return worth * benefit * (IsBenefit(intent) ? 1 : -1);
            }
            return recipient.PlayerId is { } target ? CasualTableAssessment.OpponentScore(request, target)
                : recipient.Card is { } face ? CasualTableAssessment.CardValue(face) : 0;
        }
    }

    private static AiProposal Attackers(AiDecisionRequest request, AttackPayload payload)
    {
        var state = request.Frame.State;
        var combat = state.Combat!;
        if (!combat.AttackValid) return RepairAttackers(request);
        if (request.History.Decisions.Any(record => record.EpisodeId == request.Frame.EpisodeId
                && record.Outcome == AiDecisionOutcome.Accepted && record.ReasonCode is "combat-repair-remove" or "combat-repair-add"))
            return payload.Complete.Enabled ? Answer(request, new CompleteAttackers(state.Id, state.Decision!.Id), "combat-complete-repaired-plan") : Missing("combat-repair-completion");
        var assigned = combat.Attackers.Select(attack => attack.CardId).ToHashSet();
        var defense = new Dictionary<string, bool>(StringComparer.Ordinal);
        var prunedDefense = new HashSet<string>(StringComparer.Ordinal);
        var options = new List<(DecisionCommand Command, double Score, double Tie, bool StagedFinish)>();
        // Comparisons are optional optimization. Preserve enough shared work
        // for the remaining staged declarations and the engine's joint repair
        // witness instead of faulting an otherwise answerable large combat.
        int retained = (int)Math.Min(int.MaxValue, Math.Max(64L,
            2L * combat.AttackOptions.Length + combat.Attackers.Length + combat.AttackRepair.Length + 1));
        if (AiSwarmCombat.TryFinish(request, payload, retained) is { } finishing)
            return Answer(request, finishing, finishing is CompleteAttackers ? "combat-complete-swarm-finish" : "combat-stage-swarm-finish");
        var work = request.Work.CreateSlice(256, retained);
        var staged = new CasualStagedAttackAssessment(state, request.Plan, work);
        var defensiveRequest = request with { Work = work };
        bool Retain(Card card)
        {
            string id = CardViews.Identity(card);
            // Defensive comparisons share this combat's optional allowance.
            // Neither the candidate loop nor the final held-blocker scan may
            // spend the mechanical reserve needed by later joint repairs.
            if (!defense.TryGetValue(id, out bool needed)) defense[id] = needed = AiTurnPlanner.NeededBlocker(defensiveRequest, card);
            return needed;
        }
        DecisionCommand? fallback = null;
        bool limited = false;
        foreach (var attack in combat.AttackOptions.Where(attack => !assigned.Contains(attack.CardId)).OrderBy(attack => attack.CardId, StringComparer.Ordinal)) {
            var attacker = CardViews.FindZoneOccurrence(state, attack.CardId)?.Card;
            if (attacker == null || attacker.Key.Length == 0) continue;
            foreach (var defender in attack.Defenders.OrderBy(defender => defender.Kind, StringComparer.Ordinal).ThenBy(defender => defender.Id, StringComparer.Ordinal)) {
                DecisionCommand? command = defender.Kind == "player"
                    ? new ToggleAttackPlayer(state.Id, state.Decision!.Id, attacker.Key, defender.PlayerId)
                    : CardViews.FindZoneOccurrence(state, defender.Id)?.Card is { Key.Length: > 0 } permanent
                        ? new ToggleAttackPermanent(state.Id, state.Decision!.Id, attacker.Key, permanent.Key) : null;
                if (command == null || !request.Frame.Allows(command)) continue;
                fallback ??= command;
                if (!work.TrySpend()) { limited = true; break; }
                // Allies and uncertain relations are not discretionary attack
                // opportunities. Required declarations still use current offers.
                if (!AiPlayerRelations.Opponent(state, defender.PlayerId)) continue;
                var enemy = state.Players.FirstOrDefault(player => player.Id == defender.PlayerId);
                if (enemy == null) continue;
                var blockers = enemy.Zone("Battlefield").Cards.Where(card => !card.Tapped && !card.PhasedOut && CasualTableAssessment.IsCreature(card)
                    && (!CasualTableAssessment.HasKeyword(attacker, "flying") || CasualTableAssessment.HasKeyword(card, "flying") || CasualTableAssessment.HasKeyword(card, "reach")))
                    .OrderBy(card => card.VisualId, StringComparer.Ordinal).ToArray();
                long damage = CasualTableAssessment.UnblockedDamage(attacker);
                double score = damage;
                // Estimate the defender's best single-creature exchange. Do
                // not donate a body merely because a trade is technically legal.
                foreach (var blocker in blockers) {
                    if (!work.TrySpend()) { limited = true; break; }
                    var exchange = CasualTableAssessment.Exchange(attacker, blocker);
                    double trade = (exchange.BlockerDies ? CasualTableAssessment.CardValue(blocker) : 0)
                        - (exchange.AttackerDies ? CasualTableAssessment.OpportunityCost(state, attacker, "Battlefield") + .75 : 0)
                        + exchange.DamageToDefender * .6 - .4;
                    score = Math.Min(score, trade);
                    damage = Math.Min(damage, exchange.DamageToDefender);
                }
                // A partially inspected defender must not look artificially
                // safe merely because its dangerous blocker was beyond the cap.
                if (limited) break;
                bool lethal = defender.Kind == "player" && enemy.Life <= damage && damage > 0;
                bool stagedFinish = !lethal && defender.Kind == "player" && staged.CrossesLife(enemy, attacker);
                lethal |= stagedFinish;
                if (lethal) score += 10;
                double social = Math.Clamp(CasualTableAssessment.OpponentScore(request, defender.PlayerId) * .025, 0, .3);
                // Retaining a defender can only lower this completed score.
                // An optional nonpositive attack cannot beat abstention, so
                // preserve its defensive work for other current legal offers.
                if (payload.Complete.Enabled && score + social <= 0) {
                    prunedDefense.Add(CardViews.Identity(attacker));
                    continue;
                }
                bool wins = lethal && AiPlayerRelations.FinalOpponent(state, defender.PlayerId);
                if (!wins && Retain(attacker)) score = Math.Min(score, -100);
                score += social;
                double tie = CasualTableAssessment.Tie(request.Seed, attacker.VisualId + ":" + defender.Kind + ":" + defender.Id);
                options.Add((command, score, tie, stagedFinish));
            }
            if (limited) break;
        }
        var best = options.OrderByDescending(item => item.Score).ThenBy(item => item.Tie).FirstOrDefault();
        if (best.Command != null && (best.Score > 0 || !payload.Complete.Enabled)) {
            // Skipping an optional comparison does not refute an existing
            // holding. A later fresh assessment, including false, overrides it.
            var heldAtChoice = (request.Plan?.RetainedBlockerIds ?? []).Where(id => prunedDefense.Contains(id) && !defense.ContainsKey(id))
                .Concat(defense.Where(pair => pair.Value).Select(pair => pair.Key))
                .Distinct(StringComparer.Ordinal).Take(64).ToImmutableArray();
            return AiTurnPlanner.Remember(request, Answer(request, best.Command,
                    best.StagedFinish ? "combat-staged-damage-finish" : "combat-public-attack-opportunity"),
                heldAtChoice.IsEmpty ? request.Plan?.Purpose ?? AiPlanPurpose.Develop : AiPlanPurpose.Defend,
                request.Plan?.Reservations.FirstOrDefault(), heldAtChoice);
        }
        if (!payload.Complete.Enabled && fallback != null) return Answer(request, fallback, "combat-required-offered-attack");
        if (!payload.Complete.Enabled) return Missing("required-attacker");
        var held = combat.AttackOptions.Where(option => !assigned.Contains(option.CardId))
            .Select(option => CardViews.FindZoneOccurrence(state, option.CardId)?.Card).Where(card => card != null)
            .Where(card => Retain(card!)).Select(card => CardViews.Identity(card!)).Take(64).ToImmutableArray();
        return AiTurnPlanner.Remember(request,
            Answer(request, new CompleteAttackers(state.Id, state.Decision!.Id), "combat-complete-attackers"),
            held.IsEmpty ? request.Plan?.Purpose ?? AiPlanPurpose.Develop : AiPlanPurpose.Defend,
            request.Plan?.Reservations.FirstOrDefault(), held);
    }

    private static AiProposal Blockers(AiDecisionRequest request, BlockPayload payload)
    {
        var state = request.Frame.State;
        var combat = state.Combat!;
        if (!string.IsNullOrEmpty(combat.BlockProblem) && combat.BlockRepair is { } repair)
            return RepairBlockers(request, repair);
        // The rules witness repairs this declaration, not another opportunity
        // to rebuild the same invalid tactical plan. Prompt UUIDs can refresh
        // after each toggle; the provider's combat episode remains the owner.
        if (string.IsNullOrEmpty(combat.BlockProblem) && request.History.Decisions.Any(record =>
                record.EpisodeId == request.Frame.EpisodeId && record.Outcome == AiDecisionOutcome.Accepted
                && record.Command == nameof(ToggleBlock) && record.ReasonCode == "combat-block-repair-remove"))
            return payload.Complete.Enabled
                ? Answer(request, new CompleteBlockers(state.Id, state.Decision!.Id), "combat-complete-repaired-blocks")
                : Missing("combat-block-repair-completion");
        var assigned = combat.Attackers.SelectMany(attack => attack.BlockerIds).ToHashSet();
        var incomingByDefender = new Dictionary<int, AiCombatSurvival?>();
        var options = new List<(DecisionCommand Command, AiCombatSurvivalRank Survival, double Score, double Tie)>();
        int retained = (int)Math.Min(int.MaxValue, Math.Max(64L,
            2L * combat.Attackers.SelectMany(attack => attack.EligibleBlockerIds).Distinct(StringComparer.Ordinal).Count() + combat.Attackers.Length + 1));
        var work = request.Work.CreateSlice(256, retained);
        DecisionCommand? fallback = null;
        bool limited = false;
        foreach (var attack in combat.Attackers.Where(attack => AiPlayerRelations.Friendly(state, attack.DefendingPlayerId)).OrderBy(attack => attack.CardId, StringComparer.Ordinal)) {
            if (attack.BlockerIds.Length > 0 && string.IsNullOrEmpty(combat.BlockProblem)) continue;
            var defended = state.Players.First(player => player.Id == attack.DefendingPlayerId);
            if (!incomingByDefender.TryGetValue(defended.Id, out var incoming))
                incomingByDefender[defended.Id] = incoming = AiCombatSurvival.Current(state, defended);
            var attacker = CardViews.FindZoneOccurrence(state, attack.CardId)?.Card;
            if (attacker == null || attacker.Key.Length == 0) continue;
            foreach (string id in attack.EligibleBlockerIds.Where(id => !assigned.Contains(id)).Order(StringComparer.Ordinal)) {
                var blocker = CardViews.FindZoneOccurrence(state, id)?.Card;
                if (blocker == null || blocker.Key.Length == 0) continue;
                var command = new ToggleBlock(state.Id, state.Decision!.Id, attacker.Key, blocker.Key);
                if (!request.Frame.Allows(command)) continue;
                fallback ??= command;
                if (!work.TrySpend()) { limited = true; break; }
                var exchange = CasualTableAssessment.Exchange(attacker, blocker);
                long prevented = attack.HasDefender && (attack.Defender == null || attack.Defender.Kind == "player")
                    ? Math.Max(0, CasualTableAssessment.UnblockedDamage(attacker) - exchange.DamageToDefender) : 0;
                double score = (exchange.BlockerDies ? -CasualTableAssessment.OpportunityCost(state, blocker, "Battlefield") : .5)
                    + (exchange.AttackerDies ? CasualTableAssessment.CardValue(attacker) : 0);
                var survival = incoming == null ? AiCombatSurvivalRank.None
                    : AiCombatSurvival.Improvement(incoming.Risk, incoming.AfterBlock(attacker, exchange.DamageToDefender));
                if (survival == AiCombatSurvivalRank.None && incoming?.ModelsLife == true && defended.Life < 10) score += prevented * .4;
                if (attack.BlockerIds.Length > 0) score -= 10;
                if (!string.IsNullOrEmpty(combat.BlockProblem)) score += attack.BlockerIds.Length > 0 ? 20 : 1;
                options.Add((command, survival, score,
                    CasualTableAssessment.Tie(request.Seed, attacker.VisualId + ":" + blocker.VisualId)));
            }
            if (limited) break;
        }
        var best = options.OrderByDescending(item => item.Survival).ThenByDescending(item => item.Score).ThenBy(item => item.Tie).FirstOrDefault();
        if (best.Command != null && (best.Survival != AiCombatSurvivalRank.None || best.Score > 0
            || !payload.Complete.Enabled || !string.IsNullOrEmpty(combat.BlockProblem)))
            return Answer(request, best.Command, best.Survival != AiCombatSurvivalRank.None
                ? "combat-reduce-modeled-defeat" : "combat-public-defensive-trade");
        if ((!payload.Complete.Enabled || !string.IsNullOrEmpty(combat.BlockProblem)) && fallback != null)
            return Answer(request, fallback, "combat-required-offered-block");
        return payload.Complete.Enabled && string.IsNullOrEmpty(combat.BlockProblem)
            ? Answer(request, new CompleteBlockers(state.Id, state.Decision!.Id), "combat-complete-blockers") : Missing("required-block-assignment");
    }

    private static AiProposal RepairBlockers(AiDecisionRequest request, ImmutableArray<BlockAssignment> repair)
    {
        var state = request.Frame.State;
        var desired = repair.Select(pair => (pair.AttackerId, pair.BlockerId)).ToHashSet();
        foreach (var attack in state.Combat!.Attackers.OrderBy(attack => attack.CardId, StringComparer.Ordinal))
        foreach (string id in attack.BlockerIds.Order(StringComparer.Ordinal)) {
            if (!request.Work.TrySpend()) return AiProposal.Unavailable.FromWorkLimit(request.Work);
            var blocker = CardViews.FindZoneOccurrence(state, id);
            if (blocker?.PlayerId != state.ViewerId || desired.Contains((attack.CardId, id))) continue;
            var attacker = CardViews.FindZoneOccurrence(state, attack.CardId)?.Card;
            if (attacker is not { Key.Length: > 0 } || blocker?.Card is not { Key.Length: > 0 } card)
                return Missing("combat-block-repair-occurrence");
            var command = new ToggleBlock(state.Id, state.Decision!.Id, attacker.Key, card.Key);
            return request.Frame.Allows(command) ? Answer(request, command, "combat-block-repair-remove")
                : Missing("combat-block-repair-current-pair");
        }
        return Missing("combat-block-repair-difference");
    }

    private static AiProposal RepairAttackers(AiDecisionRequest request)
    {
        var state = request.Frame.State;
        var combat = state.Combat!;
        foreach (var attack in combat.Attackers) {
            if (!attack.HasDefender) continue;
            var desired = combat.AttackRepair.FirstOrDefault(assignment => assignment.CardId == attack.CardId);
            var current = attack.Defender ?? new Defender("player", attack.DefendingPlayerId.ToString(CultureInfo.InvariantCulture), attack.DefendingPlayerId, "");
            if (desired != null && SameDefender(current, desired.Defender)) continue;
            return AttackAssignment(request, attack.CardId, current, "combat-repair-remove");
        }
        foreach (var desired in combat.AttackRepair) {
            var current = combat.Attackers.FirstOrDefault(attack => attack.CardId == desired.CardId);
            if (current is { HasDefender: true } && SameDefender(current.Defender ?? new("player", current.DefendingPlayerId.ToString(CultureInfo.InvariantCulture), current.DefendingPlayerId, ""), desired.Defender)) continue;
            return AttackAssignment(request, desired.CardId, desired.Defender, "combat-repair-add");
        }
        return Missing("satisfiable-attack-repair");
    }
    private static bool SameDefender(Defender first, Defender second) => first.Kind == second.Kind && first.PlayerId == second.PlayerId
        && (first.Kind == "player" || first.Id == second.Id);
    private static AiProposal AttackAssignment(AiDecisionRequest request, string attackerId, Defender defender, string reason)
    {
        var state = request.Frame.State;
        var attacker = CardViews.FindZoneOccurrence(state, attackerId)?.Card;
        if (attacker is not { Key.Length: > 0 }) return Missing("attack-repair-occurrence");
        if (defender.Kind == "player")
            return Answer(request, new ToggleAttackPlayer(state.Id, state.Decision!.Id, attacker.Key, defender.PlayerId), reason);
        var permanent = CardViews.FindZoneOccurrence(state, defender.Id)?.Card;
        return permanent is { Key.Length: > 0 }
            ? Answer(request, new ToggleAttackPermanent(state.Id, state.Decision!.Id, attacker.Key, permanent.Key), reason) : Missing("attack-repair-defender");
    }

    private sealed record Offered(SourceActionSet Set, SourceAction Action, Card Source, ActionSemantics Semantics);
    private static IEnumerable<Offered> Offers(AiDecisionRequest request)
    {
        var metadata = request.Frame.Domain.Actions.ToDictionary(semantic => semantic.ActionId, StringComparer.Ordinal);
        foreach (var set in request.Frame.SourceActions) {
            var source = CardViews.FindActionSource(request.Frame.State, set.SourceCardKey)?.Card;
            if (source == null) continue;
            foreach (var action in set.Actions) {
                if (metadata.TryGetValue(action.Id, out var semantics)) yield return new(set, action, action.Card ?? source, semantics);
            }
        }
    }
    private static DecisionIntent EffectiveIntent(DecisionSemantics semantic)
    {
        bool positive = semantic.CounterType is "P1P1" or "+1/+1";
        bool negative = semantic.CounterType is "M1M1" or "-1/-1" or "POISON" or "Poison";
        return semantic.Intent switch {
            DecisionIntent.AddCounters when positive => DecisionIntent.Benefit,
            DecisionIntent.AddCounters when negative => DecisionIntent.Harm,
            DecisionIntent.RemoveCounters when positive => DecisionIntent.Harm,
            DecisionIntent.RemoveCounters when negative => DecisionIntent.Benefit,
            _ => semantic.Intent
        };
    }
    private static bool IsBenefit(DecisionIntent intent) => intent is DecisionIntent.Benefit or DecisionIntent.Untap;
    private static bool IsHarm(DecisionIntent intent) => intent is DecisionIntent.Harm or DecisionIntent.Damage or DecisionIntent.Destroy
        or DecisionIntent.Exile or DecisionIntent.Bounce or DecisionIntent.Counter or DecisionIntent.Tap;
    private static string AttemptReason(int turn, string stable) => "route-t" + turn.ToString(CultureInfo.InvariantCulture) + "-" + CasualTableAssessment.IdentityCode(stable);
    private static AiProposal Answer(AiDecisionRequest request, DecisionCommand command, string reason)
        => request.Frame.Allows(command) ? new AiProposal.Answer(command, reason) : Missing("current-command-authority");
    private static AiProposal Missing(string capability) => new AiProposal.Unavailable(capability, "The current rules domain does not offer a supported continuation.");
}
