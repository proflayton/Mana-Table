using Mana.Contracts;
using Mana.Runtime;

namespace Mana.Client;

internal enum ObservationAdmission { Validated, Cancelled, Retired }

// Carries the actual failed phase to the session owner. The original exception
// remains the reported cause; its type alone cannot describe a whole exchange.
internal sealed class CommandExchangeException(ClientFailurePhase phase, ClientFailureContext context, Exception cause)
    : IOException("The current command exchange failed.", cause)
{
    internal ClientFailurePhase Phase { get; } = phase;
    internal ClientFailureContext Context { get; } = context;
}

// One serial operation may contain several commands and locally validated
// observations. Until it returns/publishes, an earlier successful dispatch must
// not disappear merely because a later dispatch was definitely rejected.
internal sealed class CommandExchange(IMatchConnection connection, ClientFailureContext context, ClientCommandDiagnostics? diagnostics = null,
    bool commandSubmitted = false)
{
    private readonly GameplayExchange exchange = Create(context, commandSubmitted);
    private static GameplayExchange Create(ClientFailureContext context, bool submitted)
    {
        var operation = context.Exchange ?? new GameplayExchange(new(context.Epoch ?? 0, context.GameId, context.ViewerId));
        if (submitted) operation.RetainAcknowledgement();
        return operation;
    }
    private static ClientFailurePhase Phase(GameplayFailurePhase phase) => phase switch {
        GameplayFailurePhase.DispatchRejected => ClientFailurePhase.DispatchRejected,
        GameplayFailurePhase.DispatchUnknown => ClientFailurePhase.DispatchUnknown,
        GameplayFailurePhase.ReadbackUnknown => ClientFailurePhase.ReadbackUnknown,
        _ => ClientFailurePhase.Observation
    };
    internal ClientFailurePhase ObservationFailurePhase => Phase(exchange.ObservationFailurePhase);

    internal async Task ExecuteAsync(GameCommand command, ClientDiagnosticAttempt? attempt = null)
    {
        try {
            await exchange.ExecuteAsync(command, _ => diagnostics == null ? connection.ExecuteAsync(command)
                : diagnostics.ExecuteAsync(connection, command, attempt));
        } catch (Exception error) {
            throw new CommandExchangeException(Phase(exchange.Failure?.Phase ?? GameplayFailurePhase.DispatchUnknown), context, error);
        }
    }

    internal async Task<GameSnapshot?> ObserveAsync(GameSnapshot? previous = null, ClientDiagnosticAttempt? attempt = null,
        Action<GameSnapshot?>? validate = null)
    {
        try {
            return await exchange.ObserveAsync(_ => diagnostics == null ? connection.ObserveAsync()
                : diagnostics.ObserveAsync(connection, attempt), previous, validate);
        } catch (Exception error) {
            throw new CommandExchangeException(ObservationFailurePhase, context, error);
        }
    }
}
