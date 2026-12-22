namespace TestHelpers.Specs;

public abstract class AsyncSpec<TSubject> : IAsyncLifetime
{
    ValueTask IAsyncLifetime.InitializeAsync()
    {
        return InitializeAsync();
    }

    protected virtual async ValueTask InitializeAsync()
    {
        await GivenAsync();
        Subject = await CreateSubjectAsync();
    }

    protected TSubject Subject { get; private set; } = default!;

    async ValueTask IAsyncDisposable.DisposeAsync()
    {
        await DisposeAsync();
        GC.SuppressFinalize(this);
    }

    protected virtual ValueTask DisposeAsync()
    {
#if NETFRAMEWORK
        return default;
#else
        return ValueTask.CompletedTask;
#endif
    }

    protected abstract Task GivenAsync();

    protected abstract Task<TSubject> CreateSubjectAsync();
}
