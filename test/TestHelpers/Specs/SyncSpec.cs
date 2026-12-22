namespace TestHelpers.Specs;

public abstract class SyncSpec<TSubject> : AsyncSpec<TSubject>
{
    protected sealed override ValueTask InitializeAsync()
    {
        Initialize();
        return base.InitializeAsync();
    }

    protected virtual void Initialize()
    {
    }

    protected sealed override Task GivenAsync()
    {
        Given();
        return Task.CompletedTask;
    }

    protected sealed override Task<TSubject> CreateSubjectAsync()
    {
        return Task.FromResult(CreateSubject());
    }

    protected sealed override ValueTask DisposeAsync()
    {
        Dispose();
        return base.DisposeAsync();
    }

    protected virtual void Dispose()
    {
    }

    protected abstract void Given();

    protected abstract TSubject CreateSubject();
}