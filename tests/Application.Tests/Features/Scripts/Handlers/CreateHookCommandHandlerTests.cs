using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Features.Scripts.Commands;
using StorIA.Core.Application.Features.Scripts.Handlers;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.Application.Tests.Features.Scripts.Handlers
{
    public class CreateHookCommandHandlerTests
    {
        private readonly Mock<IScriptRepository> _repositoryMock;
        private readonly Mock<IUserResolverService> _userResolverMock;
        private readonly CreateHookCommandHandler _handler;

        public CreateHookCommandHandlerTests()
        {
            _repositoryMock = new Mock<IScriptRepository>();
            _userResolverMock = new Mock<IUserResolverService>();
            _handler = new CreateHookCommandHandler(_repositoryMock.Object, _userResolverMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldCreateAndReturnHookId_WhenRequestIsValid()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var command = new CreateHookCommand
            {
                HookName = "before:create_item",
                ScriptId = Guid.NewGuid()
            };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);

            Hook createdHook = null;
            _repositoryMock.Setup(r => r.CreateHookAsync(It.IsAny<Hook>()))
                .Callback<Hook>(h => createdHook = h)
                .Returns(Task.CompletedTask);

            // Act
            var resultId = await _handler.Handle(command, CancellationToken.None);

            // Assert
            createdHook.Should().NotBeNull();
            createdHook.TenantId.Should().Be(tenantId);
            createdHook.HookName.Should().Be(command.HookName);
            createdHook.ScriptId.Should().Be(command.ScriptId);

            resultId.Should().Be(createdHook.Id);
        }
    }
}
