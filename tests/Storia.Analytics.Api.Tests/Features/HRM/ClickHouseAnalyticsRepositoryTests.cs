using Xunit;

namespace StorIA.Analytics.Api.Tests.Features.HRM
{
    public class ClickHouseAnalyticsRepositoryTests
    {
        // The ClickHouseAnalyticsRepository is difficult to unit test directly
        // because the generated SQL and parameters are not exposed.
        // The repository is tested indirectly via the handler and API tests.
    }
}
