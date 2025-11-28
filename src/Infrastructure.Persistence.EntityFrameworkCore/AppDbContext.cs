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
using System.Reflection;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.DTOs.ReadModels;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.ReadModels;
using StorIA.Core.Domain.Events;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore
{
    /// <summary>
    /// Represents the central Entity Framework Core context for the application.
    /// Manages entity configuration, database connectivity, and the transaction lifecycle.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This context acts as the bridge between the domain model and the persistence layer.
    /// It is responsible for:
    /// 1. Configuring the schema mapping via the Fluent API in <see cref="OnModelCreating"/>.
    /// 2. Enforcing global query filters for multi-tenancy isolation.
    /// 3. Integrating cross-cutting concerns like encryption via <see cref="EncryptableEntityInterceptor"/>.
    /// </para>
    /// <para>
    /// Being an abstract class, it is designed to be extended by provider-specific implementations
    /// (e.g., SqlServerDbContext, PostgreSqlDbContext) which may provide database-specific type mappings.
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// This class is <b>not</b> thread-safe. Instance members are not guaranteed to be thread safe.
    /// A new instance should be created for each unit of work or HTTP request.
    /// </threadsafety>
    public abstract class AppDbContext : DbContext
    {
        private readonly IUserResolverService _userResolverService;

        // --- Standard DbSets ---

        /// <summary>
        /// Gets or sets the set of <see cref="Item"/> entities.
        /// </summary>
        public DbSet<Item> Items { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="User"/> entities.
        /// </summary>
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="RefreshToken"/> entities.
        /// </summary>
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="Tenant"/> entities.
        /// </summary>
        public DbSet<Tenant> Tenants { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="WebhookDeliveryLog"/> entities.
        /// </summary>
        public DbSet<WebhookDeliveryLog> WebhookDeliveryLogs { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="Workflow"/> entities.
        /// </summary>
        public DbSet<Workflow> Workflows { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="Policy"/> entities used for ABAC authorization.
        /// </summary>
        public DbSet<Policy> Policies { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="IdentityProvider"/> entities for federated authentication.
        /// </summary>
        public DbSet<IdentityProvider> IdentityProviders { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="AuditLog"/> entities for the Audit Trail.
        /// </summary>
        public DbSet<AuditLog> AuditLogs { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="AttributeMapping"/> entities for mapping IdP claims to user attributes.
        /// </summary>
        public DbSet<AttributeMapping> AttributeMappings { get; set; }

        // --- Dynamic Entity DbSets ---

        /// <summary>
        /// Gets or sets the set of <see cref="EntitySchema"/> definitions for dynamic entities.
        /// </summary>
        public DbSet<EntitySchema> EntitySchemas { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="FieldDefinition"/> metadata for dynamic fields.
        /// </summary>
        public DbSet<FieldDefinition> FieldDefinitions { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="FieldValue"/> instances storing dynamic data.
        /// </summary>
        public DbSet<FieldValue> FieldValues { get; set; }

        // --- Security & Permissions DbSets ---

        /// <summary>
        /// Gets or sets the set of <see cref="Permission"/> definitions.
        /// </summary>
        public DbSet<Permission> Permissions { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="Role"/> definitions.
        /// </summary>
        public DbSet<Role> Roles { get; set; }

        /// <summary>
        /// Gets or sets the join entities linking <see cref="Role"/> and <see cref="Permission"/>.
        /// </summary>
        public DbSet<RolePermission> RolePermissions { get; set; }

        /// <summary>
        /// Gets or sets the join entities linking <see cref="User"/> and custom <see cref="Permission"/>.
        /// </summary>
        public DbSet<UserPermission> UserPermissions { get; set; }

        // --- Event Sourcing DbSet ---

        /// <summary>
        /// Gets or sets the store for immutable domain events.
        /// </summary>
        public DbSet<StoredEvent> StoredEvents { get; set; }

        /// <summary>
        /// Gets or sets the archive for older domain events.
        /// </summary>
        public DbSet<ArchivedEvent> ArchivedEvents { get; set; }

        /// <summary>
        /// Gets or sets the snapshot store for aggregate states.
        /// </summary>
        public DbSet<SnapshotData> Snapshots { get; set; }

        /// <summary>
        /// Gets or sets the outbox messages for reliable event publishing.
        /// </summary>
        public DbSet<OutboxMessage> OutboxMessages { get; set; }

        /// <summary>
        /// Gets or sets the record of processed events for idempotency.
        /// </summary>
        public DbSet<ProcessedEvent> ProcessedEvents { get; set; }

        // --- CQRS Read Models DbSets ---

        /// <summary>
        /// Gets or sets the read model for <see cref="Item"/>.
        /// </summary>
        public DbSet<ItemReadModel> ItemReadModels { get; set; }

        /// <summary>
        /// Gets or sets the read model for stock movements.
        /// </summary>
        public DbSet<MovementReadModel> MovementReadModels { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="Script"/> definitions for the scripting engine.
        /// </summary>
        public DbSet<Script> Scripts { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="Hook"/> definitions linking events to scripts.
        /// </summary>
        public DbSet<Hook> Hooks { get; set; }

        /// <summary>
        /// Gets or sets the read model for accounts.
        /// </summary>
        public DbSet<AccountReadModel> AccountReadModels { get; set; }

        /// <summary>
        /// Gets or sets the read model for journal entries.
        /// </summary>
        public DbSet<JournalEntryReadModel> JournalEntryReadModels { get; set; }

        /// <summary>
        /// Gets or sets the read model for the general ledger.
        /// </summary>
        public DbSet<GeneralLedgerReadModel> GeneralLedgerReadModels { get; set; }

        /// <summary>
        /// Gets or sets the read model for customers.
        /// </summary>
        public DbSet<CustomerReadModel> CustomerReadModels { get; set; }

        /// <summary>
        /// Gets or sets the read model for quotes.
        /// </summary>
        public DbSet<QuoteReadModel> QuoteReadModels { get; set; }

        /// <summary>
        /// Gets or sets the read model for quote line items.
        /// </summary>
        public DbSet<QuoteLineItemReadModel> QuoteLineItemReadModels { get; set; }

        /// <summary>
        /// Gets or sets the read model for users.
        /// </summary>
        public DbSet<UserReadModel> UserReadModels { get; set; }

        /// <summary>
        /// Gets or sets the set of <see cref="WebhookSubscription"/> entities.
        /// </summary>
        public DbSet<WebhookSubscription> WebhookSubscriptions { get; set; }

        private readonly EncryptableEntityInterceptor _encryptableEntityInterceptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppDbContext"/> class.
        /// </summary>
        /// <param name="options">The options for this context.</param>
        /// <param name="userResolverService">The service used to resolve the current user's tenant context.</param>
        /// <param name="encryptableEntityInterceptor">The interceptor responsible for handling entity encryption/decryption.</param>
        protected AppDbContext(
            DbContextOptions options,
            IUserResolverService userResolverService,
            EncryptableEntityInterceptor encryptableEntityInterceptor) : base(options)
        {
            _userResolverService = userResolverService;
            _encryptableEntityInterceptor = encryptableEntityInterceptor;
        }

        /// <summary>
        /// Configures the database context options.
        /// </summary>
        /// <param name="optionsBuilder">The builder used to configure the context.</param>
        /// <remarks>
        /// This method registers the <see cref="_encryptableEntityInterceptor"/> to handle automatic
        /// encryption of properties marked with <see cref="EncryptableAttribute"/>.
        /// </remarks>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_encryptableEntityInterceptor);
            base.OnConfiguring(optionsBuilder);
        }

        /// <summary>
        /// Configures the model schema, relationships, constraints, and query filters.
        /// </summary>
        /// <param name="modelBuilder">The builder used to construct the model for this context.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("storia");

            // --- Item Configuration ---
            modelBuilder.Entity<Item>(entity =>
            {
                entity.ToTable("items");
                entity.HasKey(i => i.Id);
                entity.HasIndex(i => i.Sku).IsUnique();
                entity.Property(i => i.Name).IsRequired().HasMaxLength(200);
                entity.Property(i => i.Sku).IsRequired().HasMaxLength(50);
                entity.HasMany(i => i.FieldValues)
                      .WithOne()
                      .HasForeignKey(fv => fv.EntityId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // --- User Configuration ---
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(250);
                entity.Property(u => u.Email).IsRequired();
                entity.Property(u => u.PasswordHash).IsRequired();

                // Many-to-many relationship between User and Role
                entity.HasMany(u => u.Roles)
                      .WithMany(r => r.Users)
                      .UsingEntity(j => j.ToTable("user_roles"));

                // One-to-many relationship between User and UserPermission
                entity.HasMany(u => u.CustomPermissions)
                      .WithOne(up => up.User)
                      .HasForeignKey(up => up.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // --- Permission Configuration ---
            modelBuilder.Entity<Permission>(entity =>
            {
                entity.ToTable("permissions");
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => p.Name).IsUnique();
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Description).HasMaxLength(255);
            });

            // --- Role Configuration ---
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("roles");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name).IsRequired().HasMaxLength(100);
                entity.HasOne<Tenant>()
                      .WithMany()
                      .HasForeignKey(r => r.TenantId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // --- RolePermission (Many-to-Many Join) Configuration ---
            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.ToTable("role_permissions");
                entity.HasKey(rp => new { rp.RoleId, rp.PermissionId });

                entity.HasOne(rp => rp.Role)
                      .WithMany(r => r.Permissions)
                      .HasForeignKey(rp => rp.RoleId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(rp => rp.Permission)
                      .WithMany()
                      .HasForeignKey(rp => rp.PermissionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // --- UserPermission Configuration ---
            modelBuilder.Entity<UserPermission>(entity =>
            {
                entity.ToTable("user_permissions");
                entity.HasKey(up => up.Id);

                entity.HasOne(up => up.Permission)
                      .WithMany()
                      .HasForeignKey(up => up.PermissionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // --- Other Configurations (Movement, RefreshToken, etc.) ---
            ConfigureRefreshTokens(modelBuilder);
            ConfigureTenants(modelBuilder);
            ConfigureDynamicEntities(modelBuilder);
            ConfigureWorkflows(modelBuilder);
            ConfigureStoredEvents(modelBuilder);
            ConfigureSnapshots(modelBuilder);
            ConfigureReadModels(modelBuilder);

            modelBuilder.Entity<OutboxMessage>(builder =>
            {
                builder.ToTable("outbox_messages"); // Explicit table name
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Content).IsRequired();
                builder.Property(x => x.EventType).IsRequired();
                builder.HasIndex(x => x.ProcessedOnUtc); // Index for querying unprocessed messages
            });

            modelBuilder.Entity<ProcessedEvent>(builder =>
            {
                builder.ToTable("processed_events");
                builder.HasKey(x => x.Id);
            });

            // --- Global Query Filters for Multi-Tenancy ---
            // These filters ensure that queries automatically filter results by the current tenant ID.
            modelBuilder.Entity<Script>(entity =>
            {
                entity.ToTable("scripts");
                entity.HasKey(s => s.Id);
                entity.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Hook>(entity =>
            {
                entity.ToTable("hooks");
                entity.HasKey(h => h.Id);
                entity.HasOne<Tenant>().WithMany().HasForeignKey(h => h.TenantId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<Script>().WithMany().HasForeignKey(h => h.ScriptId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Item>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<User>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<FieldDefinition>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<EntitySchema>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<Workflow>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<Role>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<ItemReadModel>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<MovementReadModel>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<AccountReadModel>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<JournalEntryReadModel>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<GeneralLedgerReadModel>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<CustomerReadModel>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<QuoteReadModel>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<UserReadModel>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<Script>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<Hook>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());
            modelBuilder.Entity<WebhookSubscription>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());

            modelBuilder.Entity<WebhookSubscription>(entity =>
            {
                entity.ToTable("webhook_subscriptions");
                entity.HasKey(s => s.Id);
                entity.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Policy>(entity =>
            {
                entity.ToTable("policies");
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => new { p.TenantId, p.Name, p.Version }).IsUnique();
                entity.Property(p => p.Name).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Content).IsRequired();
                entity.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<IdentityProvider>(entity =>
            {
                entity.ToTable("identity_providers");
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => new { p.TenantId, p.Name }).IsUnique();
                entity.Property(p => p.Name).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Protocol).IsRequired().HasConversion<string>().HasMaxLength(50);
                entity.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<IdentityProvider>().HasQueryFilter(p => p.TenantId == _userResolverService.GetTenantId());

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("audit_logs");
                entity.HasKey(al => al.Id);
                entity.HasIndex(al => al.Timestamp);
                entity.HasIndex(al => al.UserId);
                entity.HasIndex(al => al.TenantId);
                // Provider-specific configuration for JSON column types is handled
                // in the respective provider's DbContext implementation.
            });

            modelBuilder.Entity<AttributeMapping>(entity =>
            {
                entity.ToTable("attribute_mappings");
                entity.HasKey(am => am.Id);
                entity.HasIndex(am => am.IdentityProviderId);
                entity.HasOne<IdentityProvider>()
                      .WithMany()
                      .HasForeignKey(am => am.IdentityProviderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureRefreshTokens(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.ToTable("refresh_tokens");
                entity.HasKey(rt => rt.Token);
                entity.HasOne(rt => rt.User).WithMany(u => u.RefreshTokens).HasForeignKey(rt => rt.UserId).OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigureTenants(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.ToTable("tenants");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Name).IsRequired().HasMaxLength(150);
            });
        }

        private void ConfigureDynamicEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EntitySchema>(entity =>
            {
                entity.ToTable("entity_schemas");
                entity.HasKey(es => es.Id);
                entity.Property(es => es.Name).IsRequired().HasMaxLength(100);
                entity.HasOne<Tenant>().WithMany().HasForeignKey(es => es.TenantId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<FieldDefinition>(entity =>
            {
                entity.ToTable("field_definitions");
                entity.HasKey(fd => fd.Id);
                entity.Property(fd => fd.Name).IsRequired().HasMaxLength(100);
                entity.Property(fd => fd.Type).IsRequired().HasConversion<string>().HasMaxLength(50);
                entity.HasOne(fd => fd.EntitySchema).WithMany(es => es.FieldDefinitions).HasForeignKey(fd => fd.EntitySchemaId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<FieldValue>(entity =>
            {
                entity.ToTable("field_values");
                entity.HasKey(fv => fv.Id);
                entity.Property(fv => fv.Value).IsRequired();
                entity.HasIndex(fv => fv.EntityId);
                entity.HasOne(fv => fv.FieldDefinition).WithMany().HasForeignKey(fv => fv.FieldDefinitionId).OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureWorkflows(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Workflow>(entity =>
            {
                entity.ToTable("workflows");
                entity.HasKey(w => w.Id);
                entity.Property(w => w.Name).IsRequired().HasMaxLength(150);
                entity.Property(w => w.TriggerEvent).IsRequired().HasMaxLength(255);
            });
        }

        private void ConfigureStoredEvents(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StoredEvent>(entity =>
            {
                entity.ToTable("stored_events");
                entity.HasKey(e => e.Id);
                // Index for fetching events for an aggregate, and for fetching events since a snapshot version.
                entity.HasIndex(e => new { e.AggregateId, e.Version });
                entity.Property(e => e.EventType).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Data).IsRequired();
                entity.Property(e => e.Timestamp).IsRequired();
                entity.Property(e => e.Version).IsRequired();
            });

            modelBuilder.Entity<ArchivedEvent>(entity =>
            {
                entity.ToTable("archived_events");
                entity.HasKey(e => e.Id);
                // Index for fetching events for an aggregate, primarily for historical queries or full rebuilds.
                entity.HasIndex(e => new { e.AggregateId, e.Version });
                entity.Property(e => e.EventType).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Data).IsRequired();
                entity.Property(e => e.Timestamp).IsRequired();
                entity.Property(e => e.Version).IsRequired();
            });
        }

        private void ConfigureReadModels(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ItemReadModel>(entity =>
            {
                entity.ToTable("item_read_models");
                entity.HasKey(rm => rm.Id);
                entity.HasIndex(rm => rm.Sku).IsUnique();
                entity.Property(rm => rm.Name).IsRequired();
                entity.Property(rm => rm.StockQuantity).IsRequired();
            });

            modelBuilder.Entity<MovementReadModel>(entity =>
            {
                entity.ToTable("movement_read_models");
                entity.HasKey(m => m.Id);
                entity.HasIndex(m => m.ItemId);
                entity.HasIndex(m => m.UserId);
                entity.Property(m => m.ItemName).IsRequired();
                entity.Property(m => m.ItemSku).IsRequired();
                entity.Property(m => m.UserFullName).IsRequired();
                entity.Property(m => m.Type).IsRequired().HasConversion<string>().HasMaxLength(50);
                entity.Property(m => m.Quantity).IsRequired();
                entity.Property(m => m.MovementDate).IsRequired();
            });

            modelBuilder.Entity<AccountReadModel>(entity =>
            {
                entity.ToTable("account_read_models");
                entity.HasKey(a => a.Id);
                entity.HasIndex(a => a.TenantId);
                entity.Property(a => a.Name).IsRequired();
                entity.Property(a => a.Code).IsRequired();
            });

            modelBuilder.Entity<JournalEntryReadModel>(entity =>
            {
                entity.ToTable("journal_entry_read_models");
                entity.HasKey(je => je.Id);
                entity.HasIndex(je => je.TenantId);
            });

            modelBuilder.Entity<GeneralLedgerReadModel>(entity =>
            {
                entity.ToTable("general_ledger_read_models");
                entity.HasKey(gl => gl.TransactionId);
                entity.HasIndex(gl => gl.JournalEntryId);
                entity.HasIndex(gl => gl.AccountId);
            });

            modelBuilder.Entity<CustomerReadModel>(entity =>
            {
                entity.ToTable("customer_read_models");
                entity.HasKey(c => c.Id);
                entity.HasIndex(c => c.TenantId);
                entity.Property(c => c.Name).IsRequired();
            });

            modelBuilder.Entity<QuoteReadModel>(entity =>
            {
                entity.ToTable("quote_read_models");
                entity.HasKey(q => q.Id);
                entity.HasIndex(q => q.TenantId);
                entity.HasIndex(q => q.CustomerId);
                entity.Property(q => q.CustomerName).IsRequired();
                entity.HasMany(q => q.LineItems)
                      .WithOne(li => li.Quote)
                      .HasForeignKey(li => li.QuoteId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<QuoteLineItemReadModel>(entity =>
            {
                entity.ToTable("quote_line_item_read_models");
                entity.HasKey(li => li.Id);
                entity.HasIndex(li => li.QuoteId);
            });

            modelBuilder.Entity<UserReadModel>(entity =>
            {
                entity.ToTable("user_read_models");
                entity.HasKey(rm => rm.Id);
                entity.HasIndex(rm => rm.Email).IsUnique();
            });
        }

        private void ConfigureSnapshots(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SnapshotData>(entity =>
            {
                entity.ToTable("snapshots");
                entity.HasKey(s => s.Id);
                // Index for quickly finding the latest snapshot for an aggregate
                entity.HasIndex(s => new { s.AggregateId, s.Version });
                entity.Property(s => s.AggregateType).IsRequired().HasMaxLength(255);
                entity.Property(s => s.Data).IsRequired();
                entity.Property(s => s.Timestamp).IsRequired();
            });
        }

    }
}
