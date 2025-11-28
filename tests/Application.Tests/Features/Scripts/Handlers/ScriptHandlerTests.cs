using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Features.Scripts.Commands;
using StorIA.Core.Application.Features.Scripts.Handlers;
using StorIA.Core.Application.Features.Scripts.Queries;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Enums;
using Xunit;

namespace StorIA.Application.Tests.Features.Scripts.Handlers
{
    public class ScriptHandlerTests
    {
        private readonly Mock<IScriptRepository> _repositoryMock;
        private readonly Mock<IUserResolverService> _userResolverMock;
        private readonly ScriptHandler _handler;

        public ScriptHandlerTests()
        {
            _repositoryMock = new Mock<IScriptRepository>();
            _userResolverMock = new Mock<IUserResolverService>();
            _handler = new ScriptHandler(_repositoryMock.Object, _userResolverMock.Object);
        }

        // Testes para UpdateScriptCommand
        [Fact]
        public async Task Handle_UpdateScript_ShouldUpdateScript_WhenFound()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var scriptId = Guid.NewGuid();
            var command = new UpdateScriptCommand
            {
                Id = scriptId,
                Name = "Updated Name",
                Content = "console.log('updated');",
                Language = ScriptLanguage.JavaScript
            };
            var existingScript = new Script { Id = scriptId, TenantId = tenantId, Name = "Old Name" };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetScriptByIdAsync(scriptId, tenantId)).ReturnsAsync(existingScript);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            existingScript.Name.Should().Be(command.Name);
            existingScript.Content.Should().Be(command.Content);
            existingScript.Language.Should().Be(command.Language);
            _repositoryMock.Verify(r => r.UpdateScriptAsync(existingScript), Times.Once);
        }

        [Fact]
        public async Task Handle_UpdateScript_ShouldDoNothing_WhenNotFound()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var scriptId = Guid.NewGuid();
            var command = new UpdateScriptCommand { Id = scriptId };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetScriptByIdAsync(scriptId, tenantId)).ReturnsAsync((Script)null);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _repositoryMock.Verify(r => r.UpdateScriptAsync(It.IsAny<Script>()), Times.Never);
        }

        // Testes para DeleteScriptCommand
        [Fact]
        public async Task Handle_DeleteScript_ShouldCallRepositoryWithCorrectParameters()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var scriptId = Guid.NewGuid();
            var command = new DeleteScriptCommand { Id = scriptId };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.DeleteScriptAsync(scriptId, tenantId)).Returns(Task.CompletedTask);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _repositoryMock.Verify(r => r.DeleteScriptAsync(scriptId, tenantId), Times.Once);
        }

        // Testes para GetScriptByIdQuery
        [Fact]
        public async Task Handle_GetScriptById_ShouldReturnScript_WhenFound()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var scriptId = Guid.NewGuid();
            var query = new GetScriptByIdQuery { Id = scriptId };
            var expectedScript = new Script { Id = scriptId, TenantId = tenantId };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetScriptByIdAsync(scriptId, tenantId)).ReturnsAsync(expectedScript);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().Be(expectedScript);
        }

        [Fact]
        public async Task Handle_GetScriptById_ShouldThrowNotFoundException_WhenNotFound()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var scriptId = Guid.NewGuid();
            var query = new GetScriptByIdQuery { Id = scriptId };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetScriptByIdAsync(scriptId, tenantId)).ReturnsAsync((Script)null);

            // Act
            Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
        }

        // Testes para GetAllScriptsQuery
        [Fact]
        public async Task Handle_GetAllScripts_ShouldReturnListOfScripts()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var query = new GetAllScriptsQuery();
            var expectedScripts = new List<Script>
            {
                new Script { Id = Guid.NewGuid(), TenantId = tenantId },
                new Script { Id = Guid.NewGuid(), TenantId = tenantId }
            };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetAllScriptsAsync(tenantId)).ReturnsAsync(expectedScripts);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().BeEquivalentTo(expectedScripts);
        }

        [Fact]
        public async Task Handle_GetAllScripts_ShouldReturnEmptyList_WhenNoScriptsFound()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var query = new GetAllScriptsQuery();
            var expectedScripts = new List<Script>();

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetAllScriptsAsync(tenantId)).ReturnsAsync(expectedScripts);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
    }
}
