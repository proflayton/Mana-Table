namespace Mana.Runtime;

/// <summary>Bounds the owner's wait independently of provider cooperation.
/// Provider cancellation callbacks never run on the owner or deadline path.</summary>
public static class ProviderWork
{
    public static async Task<T> RunAsync<T>(Func<CancellationToken, Task<T>> begin, TimeSpan limit,
        TimeProvider time, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(begin); ArgumentNullException.ThrowIfNull(time);
        if (limit <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(limit));
        cancellation.ThrowIfCancellationRequested();
        using var deadline = new CancellationTokenSource(limit, time);
        using var waiting = CancellationTokenSource.CreateLinkedTokenSource(cancellation, deadline.Token);
        var provider = new CancellationTokenSource();
        var token = provider.Token;
        var pending = Task.Run(() => { token.ThrowIfCancellationRequested(); return begin(token); });
        ObserveFault(pending);
        try {
            var value = await pending.WaitAsync(waiting.Token).ConfigureAwait(false);
            waiting.Token.ThrowIfCancellationRequested();
            return value;
        } catch (OperationCanceledException error) when (deadline.IsCancellationRequested && !cancellation.IsCancellationRequested) {
            throw new TimeoutException("The gameplay provider did not complete its operation in time.", error);
        } finally {
            // Cancellation is a request, never proof that an action did not run.
            // A blocking provider callback may outlive this operation, but it
            // cannot block publication, retirement, or the next owner's deadline.
            if (pending.IsCompleted) provider.Dispose();
            else {
                var stopping = provider.CancelAsync();
                _ = stopping.ContinueWith(done => { _ = done.Exception; provider.Dispose(); }, CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            }
        }
    }

    public static async Task RunAsync(Func<CancellationToken, Task> begin, TimeSpan limit,
        TimeProvider time, CancellationToken cancellation = default)
        => await RunAsync(async token => { await begin(token).ConfigureAwait(false); return true; }, limit, time, cancellation).ConfigureAwait(false);

    private static void ObserveFault(Task task) => _ = task.ContinueWith(done => { _ = done.Exception; }, CancellationToken.None,
        TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
}
