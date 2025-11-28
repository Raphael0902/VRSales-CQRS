using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;
using API.Ml.Trainer.Services;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace API.Ml.Trainer.Tests
{
    public class ConfigurationTests
    {
        [Theory]
        [InlineData("invalid-uri")] // Not a valid URI format
        [InlineData("ftp://not-http-or-https")] // Invalid scheme
        public void CreateHostBuilder_ShouldThrowException_WhenMlflowTrackingUriIsInvalid(string invalidUri)
        {
            // Arrange
            var host = Program.CreateHostBuilder(new string[0])
                .ConfigureAppConfiguration(config =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string>
                    {
                        { "MLFLOW_TRACKING_URI", invalidUri }
                    });
                }).Build();

            // Act & Assert
            var exception = Assert.Throws<UriFormatException>(() => host.Services.GetRequiredService<IMlflowService>());
            Assert.Contains("Invalid URI", exception.Message);
        }

        [Theory]
        [InlineData("not_a_uri")]
        [InlineData(" ")]
        public void CreateHostBuilder_ShouldThrowException_WhenMinioEndpointIsInvalid(string invalidUri)
        {
            // Arrange
            var host = Program.CreateHostBuilder(new string[0])
                .ConfigureAppConfiguration(config =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string>
                    {
                        { "MLFLOW_S3_ENDPOINT_URL", invalidUri }
                    });
                }).Build();

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => host.Services.GetRequiredService<IMinioService>());
            Assert.Contains("not a valid URI", exception.Message);
        }
    }
}
