
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Infrastructure.Scripting.Core;
using Xunit;
using System.Collections.Generic;

namespace StorIA.API.IntegrationTests
{
    public class ScriptsControllerIntegrationTests : BaseIntegrationTests
    {
        public ScriptsControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Execute_WithValidScript_ReturnsOk()
        {
            // Arrange
            var scriptingFactoryMock = new Mock<IScriptingFactory>();
            var scriptingEngineMock = new Mock<IScriptingEngine>();
            var executionResult = new ScriptExecutionResult { Succeeded = true, Result = "Success" };

            scriptingEngineMock.Setup(e => e.ExecuteAsync(It.IsAny<string>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<System.Threading.CancellationToken>()))
                               .ReturnsAsync(executionResult);
            scriptingFactoryMock.Setup(f => f.GetEngine(It.IsAny<ScriptLanguage>())).Returns(scriptingEngineMock.Object);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => {
                    services.AddSingleton(scriptingFactoryMock.Object);
                    services.AddSingleton(Mock.Of<ILogger<Controllers.ScriptsController>>());
                });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new { Language = ScriptLanguage.Jint, Code = "return 'Success';", Context = new Dictionary<string, object>() };

            // Act
            var response = await PostAsync("/api/scripts/execute", request);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Execute_WithEmptyCode_ReturnsBadRequest()
        {
            // Arrange
            var request = new { Language = ScriptLanguage.Jint, Code = "", Context = new Dictionary<string, object>() };

            // Act
            var response = await PostAsync("/api/scripts/execute", request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Infrastructure.Scripting.Core
{
    public interface IScriptingFactory { IScriptingEngine GetEngine(ScriptLanguage language); }
    public interface IScriptingEngine { Task<ScriptExecutionResult> ExecuteAsync(string code, Dictionary<string, object> context, System.Threading.CancellationToken token); }
    public class ScriptExecutionResult { public bool Succeeded { get; set; } public object Result { get; set; } }
}
