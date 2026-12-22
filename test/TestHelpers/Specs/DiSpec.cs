using TestHelpers.Fixtures;

namespace TestHelpers.Specs;

[Collection(nameof(SetsCurrentRegistry))]
public abstract class DiSpec : SyncSpec<ServiceResolver>
{
    protected DiSpec(IDependencyInjectionFixture fixture)
    {
        Fixture = fixture ?? throw new ArgumentNullException(nameof(fixture));
    }

    protected IDependencyInjectionFixture Fixture { get; }

    protected override void Given()
    {
    }

    protected override ServiceResolver CreateSubject()
    {
        return Fixture.Build();
    }
}