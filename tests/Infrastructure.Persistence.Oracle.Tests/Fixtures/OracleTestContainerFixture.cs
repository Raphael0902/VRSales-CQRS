using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Xunit;

namespace StorIA.Infrastructure.Persistence.Oracle.Tests.Fixtures
{
    public class OracleTestContainerFixture : IAsyncLifetime
    {
        public IContainer Container { get; }

        public OracleTestContainerFixture()
        {
            Container = new ContainerBuilder()
                .WithImage("gvenzl/oracle-free")
                .WithEnvironment("ORACLE_PASSWORD", "storia_test")
                .WithPortBinding(1521, true)
                .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(1521))
                .Build();
        }

        public async Task InitializeAsync()
        {
            await Container.StartAsync();
        }

        public async Task DisposeAsync()
        {
            await Container.DisposeAsync();
        }
    }
}
