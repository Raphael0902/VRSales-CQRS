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
using Xunit;

namespace StorIA.Application.Tests.Features.Scripts.Handlers
{
    public class HookHandlerTests
    {
        private readonly Mock<IScriptRepository> _repositoryMock;
        private readonly Mock<IUserResolverService> _userResolverMock;
        private readonly HookHandler _handler;

        public HookHandlerTests()
        {
            _repositoryMock = new Mock<IScriptRepository>();
            _userResolverMock = new Mock<IUserResolverService>();
            _handler = new HookHandler(_repositoryMock.Object, _userResolverMock.Object);
        }

        // Update
        [Fact]
        public async Task Handle_UpdateHook_ShouldUpdateHook_WhenFound()
        {
            var tenantId = Guid.NewGuid();
            var hookId = Guid.NewGuid();
            var command = new UpdateHookCommand { Id = hookId, HookName = "after:update_item", ScriptId = Guid.NewGuid() };
            var existingHook = new Hook { Id = hookId, TenantId = tenantId };
            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetHookByIdAsync(hookId, tenantId)).ReturnsAsync(existingHook);
            await _handler.Handle(command, CancellationToken.None);
            existingHook.HookName.Should().Be(command.HookName);
            existingHook.ScriptId.Should().Be(command.ScriptId);
            _repositoryMock.Verify(r => r.UpdateHookAsync(existingHook), Times.Once);
        }

        // Delete
        [Fact]
        public async Task Handle_DeleteHook_ShouldCallRepository()
        {
            var tenantId = Guid.NewGuid();
            var hookId = Guid.NewGuid();
            var command = new DeleteHookCommand { Id = hookId };
            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            await _handler.Handle(command, CancellationToken.None);
            _repositoryMock.Verify(r => r.DeleteHookAsync(hookId, tenantId), Times.Once);
        }

        // GetById
        [Fact]
        public async Task Handle_GetHookById_ShouldReturnHook_WhenFound()
        {
            var tenantId = Guid.NewGuid();
            var hookId = Guid.NewGuid();
            var query = new GetHookByIdQuery { Id = hookId };
            var expectedHook = new Hook { Id = hookId, TenantId = tenantId };
            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetHookByIdAsync(hookId, tenantId)).ReturnsAsync(expectedHook);
            var result = await _handler.Handle(query, CancellationToken.None);
            result.Should().Be(expectedHook);
        }

        [Fact]
        public async Task Handle_GetHookById_ShouldThrowNotFoundException_WhenNotFound()
        {
            var tenantId = Guid.NewGuid();
            var hookId = Guid.NewGuid();
            var query = new GetHookByIdQuery { Id = hookId };
            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetHookByIdAsync(hookId, tenantId)).ReturnsAsync((Hook)null);
            Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);
            await act.Should().ThrowAsync<NotFoundException>();
        }

        // GetAll
        [Fact]
        public async Task Handle_GetAllHooks_ShouldReturnListOfHooks()
        {
            var tenantId = Guid.NewGuid();
            var query = new GetAllHooksQuery();
            var expectedHooks = new List<Hook> { new Hook(), new Hook() };
            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _repositoryMock.Setup(r => r.GetAllHooksAsync(tenantId)).ReturnsAsync(expectedHooks);
            var result = await _handler.Handle(query, CancellationToken.None);
            result.Should().BeEquivalentTo(expectedHooks);
        }
    }
}
