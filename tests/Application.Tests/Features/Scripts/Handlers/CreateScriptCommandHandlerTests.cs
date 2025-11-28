using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Features.Scripts.Commands;
using StorIA.Core.Application.Features.Scripts.Handlers;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Enums;
using Xunit;

namespace StorIA.Application.Tests.Features.Scripts.Handlers
{
    public class CreateScriptCommandHandlerTests
    {
        private readonly Mock<IScriptRepository> _repositoryMock;
        private readonly Mock<IUserResolverService> _userResolverMock;
        private readonly CreateScriptCommandHandler _handler;

        public CreateScriptCommandHandlerTests()
        {
            _repositoryMock = new Mock<IScriptRepository>();
            _userResolverMock = new Mock<IUserResolverService>();
            _handler = new CreateScriptCommandHandler(_repositoryMock.Object, _userResolverMock.Object);
        }

        // Testes para CreateScriptCommand

        [Fact]
        public async Task Handle_ShouldCreateAndReturnScriptId_WhenRequestIsValid()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var command = new CreateScriptCommand
            {
                Name = "My Test Script",
                Content = "console.log('hello');",
                Language = ScriptLanguage.JavaScript
            };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);

            Script createdScript = null;
            _repositoryMock.Setup(r => r.CreateScriptAsync(It.IsAny<Script>()))
                .Callback<Script>(s => createdScript = s)
                .Returns(Task.CompletedTask);

            // Act
            var resultId = await _handler.Handle(command, CancellationToken.None);

            // Assert
            _userResolverMock.Verify(u => u.GetTenantId(), Times.Once);

            createdScript.Should().NotBeNull();
            createdScript.TenantId.Should().Be(tenantId);
            createdScript.Name.Should().Be(command.Name);
            createdScript.Content.Should().Be(command.Content);
            createdScript.Language.Should().Be(command.Language);

            _repositoryMock.Verify(r => r.CreateScriptAsync(createdScript), Times.Once);

            resultId.Should().Be(createdScript.Id);
        }

        [Theory]
        [InlineData("", "content")]
        [InlineData("name", "")]
        [InlineData("", "")]
        [InlineData(null, "content")]
        [InlineData("name", null)]
        [InlineData(null, null)]
        public async Task Handle_ShouldCreateScript_WhenNameOrContentAreEmptyOrNull(string name, string content)
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var command = new CreateScriptCommand
            {
                Name = name,
                Content = content,
                Language = ScriptLanguage.Python
            };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);

            Script createdScript = null;
            _repositoryMock.Setup(r => r.CreateScriptAsync(It.IsAny<Script>()))
                .Callback<Script>(s => createdScript = s)
                .Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            createdScript.Should().NotBeNull();
            createdScript.Name.Should().Be(name);
            createdScript.Content.Should().Be(content);
        }
    }
}
