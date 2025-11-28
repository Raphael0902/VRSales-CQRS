using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;
using StorIA.Analytics.Api.Application.Abstractions;

namespace StorIA.Analytics.Api.Tests.Common
{
    public class TestHost : WebApplicationFactory<Program>
    {
        public Mock<IAnalyticsRepository> AnalyticsRepositoryMock { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var serviceDescriptor = new ServiceDescriptor(
                    typeof(IAnalyticsRepository),
                    AnalyticsRepositoryMock.Object);
                services.Remove(serviceDescriptor);
                services.AddSingleton(AnalyticsRepositoryMock.Object);
            });
        }
    }
}
