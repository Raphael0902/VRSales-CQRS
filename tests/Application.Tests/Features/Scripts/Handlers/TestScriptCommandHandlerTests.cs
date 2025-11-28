using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Features.Scripts.Commands;
using StorIA.Core.Application.Features.Scripts.Handlers;
using StorIA.Core.Application.Interfaces;
using Xunit;

namespace StorIA.Application.Tests.Features.Scripts.Handlers
{
    public class TestScriptCommandHandlerTests
    {
        private readonly Mock<IScriptExecutionService> _executionServiceMock;
        private readonly TestScriptCommandHandler _handler;

        public TestScriptCommandHandlerTests()
        {
            _executionServiceMock = new Mock<IScriptExecutionService>();
            _handler = new TestScriptCommandHandler(_executionServiceMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldCallExecutionServiceWithCorrectParametersAndReturnResult()
        {
            // Arrange
            var command = new TestScriptCommand
            {
                ScriptContent = "return context.a + context.b;",
                Context = new Dictionary<string, object> { { "a", 1 }, { "b", 2 } }
            };
            var expectedResult = 3;

            _executionServiceMock.Setup(s => s.ExecuteScriptAsync(command.ScriptContent, command.Context))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedResult);
            _executionServiceMock.Verify(s => s.ExecuteScriptAsync(command.ScriptContent, command.Context), Times.Once);
        }
    }
}
