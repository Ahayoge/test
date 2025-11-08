using AutoFixture;

namespace InpadStoreServer.Application.UnitTests.Base;

public abstract class UnitTestBase
{
    protected static readonly Fixture Fixture;

    static UnitTestBase()
    {
        Fixture = new Fixture();
        ConfigureFixture();
    }

    private static void ConfigureFixture()
    {
        var behaviors = Fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList();
        foreach (var behavior in behaviors)
            Fixture.Behaviors.Remove(behavior);
        Fixture.Behaviors.Add(new OmitOnRecursionBehavior());
    }
}