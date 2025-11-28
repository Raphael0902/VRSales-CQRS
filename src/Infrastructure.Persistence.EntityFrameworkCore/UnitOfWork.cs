/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language 
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit 
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.Linq;
using System.Threading.Tasks;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Interfaces;
using StorIA.Core.Domain.Interfaces.Repositories;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using ApplicationIUnitOfWork = StorIA.Core.Application.Interfaces.IUnitOfWork;
using DomainIUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore
{
    /// <summary>
    /// Represents the concrete implementation of the Unit of Work pattern.
    /// It manages the DbContext lifecycle and provides access to repositories,
    /// ensuring that all operations within a single business transaction are committed together.
    /// It also dispatches domain events after a successful transaction.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The Unit of Work acts as a facade for the data access layer, ensuring that multiple
    /// repository operations share the same database context. This guarantees atomicity.
    /// </para>
    /// <para>
    /// It also implements the "Outbox" pattern implicitly by ensuring that domain events
    /// are dispatched only after the database transaction is successfully committed.
    /// </para>
    /// </remarks>
    public class UnitOfWork : DomainIUnitOfWork, ApplicationIUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly IDomainEventDispatcher _dispatcher;

        // Repositories are lazily instantiated for optimization purposes.
        private IdentityProviderRepository? _identityProviderRepository;
        private ItemRepository? _itemRepository;
        private UserRepository? _userRepository;
        private RefreshTokenRepository? _refreshTokenRepository;
        private WorkflowRepository? _workflowRepository;
        private FieldDefinitionRepository? _fieldDefinitionRepository;
        private RoleRepository? _roleRepository;
        private PermissionRepository? _permissionRepository;
        private EntitySchemaRepository? _entitySchemaRepository;
        private FieldValueRepository? _fieldValueRepository;
        private PolicyRepository? _policyRepository;
        private TenantRepository? _tenantRepository;
        private AttributeMappingRepository? _attributeMappingRepository;

        /// <inheritdoc />
        public IIdentityProviderRepository IdentityProviders => _identityProviderRepository ??= new IdentityProviderRepository(_context);

        /// <inheritdoc />
        public IItemRepository Items => _itemRepository ??= new ItemRepository(_context);

        /// <inheritdoc />
        public IUserRepository Users => _userRepository ??= new UserRepository(_context);

        /// <inheritdoc />
        public IRefreshTokenRepository RefreshTokens => _refreshTokenRepository ??= new RefreshTokenRepository(_context);

        /// <inheritdoc />
        public IWorkflowRepository Workflows => _workflowRepository ??= new WorkflowRepository(_context);

        /// <inheritdoc />
        public IFieldDefinitionRepository FieldDefinitions => _fieldDefinitionRepository ??= new FieldDefinitionRepository(_context);

        /// <inheritdoc />
        public IRoleRepository Roles => _roleRepository ??= new RoleRepository(_context);

        /// <inheritdoc />
        public IPermissionRepository Permissions => _permissionRepository ??= new PermissionRepository(_context);

        /// <inheritdoc />
        public IEntitySchemaRepository EntitySchemas => _entitySchemaRepository ??= new EntitySchemaRepository(_context);

        /// <inheritdoc />
        public IFieldValueRepository FieldValues => _fieldValueRepository ??= new FieldValueRepository(_context);

        /// <inheritdoc />
        public IPolicyRepository Policies => _policyRepository ??= new PolicyRepository(_context);

        /// <inheritdoc />
        public ITenantRepository Tenants => _tenantRepository ??= new TenantRepository(_context);

        /// <inheritdoc />
        public IAttributeMappingRepository AttributeMappings => _attributeMappingRepository ??= new AttributeMappingRepository(_context);

        /// <summary>
        /// Initializes a new instance of the <see cref="UnitOfWork"/> class.
        /// </summary>
        /// <param name="context">The database context to be used by the unit of work.</param>
        /// <param name="dispatcher">The domain event dispatcher to be used for dispatching events.</param>
        public UnitOfWork(AppDbContext context, IDomainEventDispatcher dispatcher)
        {
            _context = context;
            _dispatcher = dispatcher;
        }

        /// <summary>
        /// Asynchronously saves all pending changes to the database and dispatches any domain events.
        /// This process is atomic: events are only dispatched if the database save is successful.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous save operation. The task result contains 
        /// the number of state entries written to the database.
        /// </returns>
        /// <remarks>
        /// <para>
        /// The commit process follows these steps:
        /// 1. Collects all domain events from tracked entities.
        /// 2. Marks events as committed to prevent duplicate processing.
        /// 3. Saves changes to the database.
        /// 4. Dispatches the collected events using the <see cref="IDomainEventDispatcher"/>.
        /// </para>
        /// </remarks>
        public async Task<int> CommitAsync()
        {
            // 1. Collect all domain events from tracked entities that inherit from BaseEntity.
            var entitiesWithEvents = _context.ChangeTracker
                .Entries<BaseEntity>()
                .Select(e => e.Entity)
                .Where(e => e.DomainEvents.Any())
                .ToArray();

            var domainEvents = entitiesWithEvents
                .SelectMany(e => e.DomainEvents)
                .ToList();

            // 2. It's important to clear events before saving. If SaveChanges fails,
            // the events are not dispatched and won't be present for the next attempt.
            foreach (var entity in entitiesWithEvents)
            {
                entity.MarkEventsAsCommitted();
            }

            // 3. Save all changes to the database as a single transaction.
            var result = await _context.SaveChangesAsync();

            // 4. After the transaction is successfully committed, dispatch the collected events.
            foreach (var domainEvent in domainEvents)
            {
                await _dispatcher.Dispatch(domainEvent);
            }

            return result;
        }

        /// <summary>
        /// Completes the unit of work by calling <see cref="CommitAsync"/>.
        /// This is an alias for <see cref="CommitAsync"/> to satisfy the <see cref="ApplicationIUnitOfWork"/> interface.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public Task<int> CompleteAsync()
        {
            return CommitAsync();
        }

        /// <summary>
        /// Releases the resources managed by the DbContext.
        /// </summary>
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
