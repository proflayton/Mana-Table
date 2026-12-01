using System.Collections.Immutable;
using Number = System.Numerics.BigInteger;

namespace Mana.Rules;

public readonly record struct PlayerId(int Value);
public readonly record struct CardId(int Value);
public readonly record struct ObjectRef(CardId Card, long Incarnation);
public readonly record struct StackId(long Value);
public enum Zone { Library, Hand, Battlefield, Stack, Graveyard, Exile }
public enum CardKind { Land, Creature, Instant, Sorcery }
public enum Color { White, Blue, Black, Red, Green, Colorless }
public enum TargetRule { None, Damageable, NoncreatureSpell }
public enum EffectKind { Damage, Counter }
public enum MatchStatus { Playing, Won, Drawn }
public enum Rejection { None, Finished, StaleRevision, NotYourPriority, StepBoundary, UnknownObject, IllegalTiming, IllegalTarget, IllegalPayment, InvalidManaSource }

public sealed record ManaCost(Number Generic, ImmutableDictionary<Color, Number> Colored)
{
    public static ManaCost Free { get; } = new(0, ImmutableDictionary<Color, Number>.Empty);
}
public sealed record Effect(EffectKind Kind, Number Amount = default);
// These closed definitions are instructions, not inferred natural-language text
// or optional forecasting metadata. The initial kernel supports literal effects.
public sealed record CardRules(string Name, CardKind Kind, ManaCost Cost, TargetRule Target,
    ImmutableArray<Effect> Effects, Color? BasicMana = null, Number Power = default, Number Toughness = default);
public sealed record CardPlacement(CardId Id, CardRules Rules, PlayerId Owner, Zone Zone);
public sealed record PlayerPosition(PlayerId Id, Number Life, ImmutableDictionary<Color, Number> Mana);
public sealed record MainPhasePosition(ImmutableArray<PlayerPosition> Players, ImmutableArray<CardPlacement> Cards, PlayerId Active);

public abstract record Target
{
    private protected Target() { }
    public sealed record Player(PlayerId Id) : Target;
    public sealed record Permanent(ObjectRef Object) : Target;
    public sealed record Spell(StackId Id) : Target;
}
public abstract record Move
{
    private protected Move() { }
    public sealed record Pass : Move;
    public sealed record TapForMana(ObjectRef Source) : Move;
    public sealed record Cast(ObjectRef Card, Target? Target, ImmutableDictionary<Color, Number> Payment) : Move;
    public sealed record Concede : Move;
}
public abstract record RuleEvent
{
    private protected RuleEvent() { }
    public sealed record ManaProduced(ObjectRef Source, PlayerId Player, Color Color) : RuleEvent;
    public sealed record Moved(ObjectRef Before, ObjectRef After, Zone From, Zone To) : RuleEvent;
    public sealed record Cast(StackId Stack, ObjectRef Source, PlayerId Controller, Target? Target) : RuleEvent;
    public sealed record Priority(PlayerId Player) : RuleEvent;
    public sealed record Damage(ObjectRef Source, Target Recipient, Number Amount) : RuleEvent;
    public sealed record Countered(StackId Stack, bool AllTargetsIllegal) : RuleEvent;
    public sealed record Resolved(StackId Stack) : RuleEvent;
    public sealed record Lost(PlayerId Player, bool Conceded) : RuleEvent;
    public sealed record Ended(PlayerId? Winner) : RuleEvent;
    public sealed record StepPassed : RuleEvent;
}
public sealed record CardView(ObjectRef Object, string Name, CardKind Kind, PlayerId Owner, Zone Zone, bool Tapped, Number Damage);
public sealed record PlayerView(PlayerId Id, Number Life, bool Eliminated, int HandCount, int LibraryCount, ImmutableDictionary<Color, Number> Mana);
public sealed record SpellView(StackId Id, ObjectRef Source, PlayerId Controller, Target? Target);
public sealed record GameView(long Revision, MatchStatus Status, PlayerId Active, PlayerId? Priority, PlayerId? Winner,
    ImmutableArray<PlayerView> Players, ImmutableArray<CardView> Cards, ImmutableArray<SpellView> Stack, bool StepPassed);
public sealed record MoveResult(bool Accepted, Rejection Rejection, long Revision, ImmutableArray<RuleEvent> Events);
