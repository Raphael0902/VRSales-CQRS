-- =================================================================
--  Schema for Storia-LITE on PostgreSQL
--  Version: 1.0
--  Description: This script creates the complete database schema
--               including tables, relationships, and indexes.
-- =================================================================

-- Enable UUID extension if not already enabled
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- =============================================
--  Core Tenancy and Identity Tables
-- =============================================

-- Tenants Table: Represents a tenant in the multi-tenant system.
CREATE TABLE "Tenants" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "Name" VARCHAR(255) NOT NULL,
    "HomeRegion" VARCHAR(100), -- For data residency
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ
);

-- Users Table: Stores user accounts.
CREATE TABLE "Users" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "TenantId" UUID NOT NULL REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    "FullName" VARCHAR(255) NOT NULL,
    "Email" VARCHAR(255) NOT NULL,
    "PasswordHash" TEXT NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "ExternalId" VARCHAR(255),
    "AuthenticationType" VARCHAR(50),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    UNIQUE("Email", "TenantId")
);
CREATE INDEX "IX_Users_TenantId" ON "Users"("TenantId");
CREATE INDEX "IX_Users_ExternalId" ON "Users"("ExternalId");

-- Roles Table: Defines user roles for authorization.
CREATE TABLE "Roles" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "TenantId" UUID NOT NULL REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    "Name" VARCHAR(100) NOT NULL,
    "IsImmutable" BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE("Name", "TenantId")
);
CREATE INDEX "IX_Roles_TenantId" ON "Roles"("TenantId");

-- UserRoles Junction Table: Maps users to roles (many-to-many).
CREATE TABLE "UserRoles" (
    "UserId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "RoleId" UUID NOT NULL REFERENCES "Roles"("Id") ON DELETE CASCADE,
    PRIMARY KEY ("UserId", "RoleId")
);
CREATE INDEX "IX_UserRoles_RoleId" ON "UserRoles"("RoleId");

-- Permissions Table: Stores granular permissions.
CREATE TABLE "Permissions" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "Name" VARCHAR(255) NOT NULL UNIQUE
);

-- RolePermissions Junction Table: Maps roles to permissions (many-to-many).
CREATE TABLE "RolePermissions" (
    "RoleId" UUID NOT NULL REFERENCES "Roles"("Id") ON DELETE CASCADE,
    "PermissionId" UUID NOT NULL REFERENCES "Permissions"("Id") ON DELETE CASCADE,
    PRIMARY KEY ("RoleId", "PermissionId")
);
CREATE INDEX "IX_RolePermissions_PermissionId" ON "RolePermissions"("PermissionId");

-- UserPermissions Junction Table: Maps users to specific permissions (overrides roles).
CREATE TABLE "UserPermissions" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "UserId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "PermissionId" UUID NOT NULL REFERENCES "Permissions"("Id") ON DELETE CASCADE,
    UNIQUE("UserId", "PermissionId")
);
CREATE INDEX "IX_UserPermissions_PermissionId" ON "UserPermissions"("PermissionId");

-- RefreshTokens Table: Stores refresh tokens for session management.
CREATE TABLE "RefreshTokens" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "UserId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "Token" TEXT NOT NULL,
    "Expires" TIMESTAMPTZ NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "RevokedAt" TIMESTAMPTZ
);
CREATE INDEX "IX_RefreshTokens_UserId" ON "RefreshTokens"("UserId");


-- =============================================
--  Event Sourcing and Messaging Tables
-- =============================================

-- EventStore Table: The core of the Event Sourcing pattern.
CREATE TABLE "EventStore" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "AggregateId" UUID NOT NULL,
    "AggregateType" VARCHAR(255) NOT NULL,
    "Version" INT NOT NULL,
    "EventType" VARCHAR(255) NOT NULL,
    "Data" JSONB NOT NULL,
    "Metadata" JSONB,
    "OccurredOn" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE("AggregateId", "Version")
);
CREATE INDEX "IX_EventStore_AggregateId" ON "EventStore"("AggregateId");
CREATE INDEX "IX_EventStore_AggregateType" ON "EventStore"("AggregateType");
CREATE INDEX "IX_EventStore_EventType" ON "EventStore"("EventType");


-- Snapshots Table: Stores snapshots of aggregates for performance.
CREATE TABLE "Snapshots" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "AggregateId" UUID NOT NULL UNIQUE,
    "AggregateType" VARCHAR(255) NOT NULL,
    "Version" INT NOT NULL,
    "State" JSONB NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX "IX_Snapshots_AggregateType" ON "Snapshots"("AggregateType");


-- OutboxMessages Table: For the transactional outbox pattern.
CREATE TABLE "OutboxMessages" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "EventType" VARCHAR(255) NOT NULL,
    "Data" JSONB NOT NULL,
    "OccurredOn" TIMESTAMPTZ NOT NULL,
    "ProcessedAt" TIMESTAMPTZ,
    "Error" TEXT
);

-- =============================================
--  Business and Domain-Specific Tables
-- =============================================

-- Items Read Model Table: A denormalized view of the Item aggregate for querying.
CREATE TABLE "Items" (
    "Id" UUID PRIMARY KEY,
    "TenantId" UUID NOT NULL REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    "Name" VARCHAR(255) NOT NULL,
    "Sku" VARCHAR(100) NOT NULL,
    "Quantity" INT NOT NULL,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "CreatedAt" TIMESTAMPTZ NOT NULL,
    "UpdatedAt" TIMESTAMPTZ,
    UNIQUE("Sku", "TenantId")
);
CREATE INDEX "IX_Items_TenantId" ON "Items"("TenantId");

-- WebhookSubscriptions Table
CREATE TABLE "WebhookSubscriptions" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "TenantId" UUID NOT NULL REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    "Url" TEXT NOT NULL,
    "Secret" TEXT NOT NULL, -- This should be encrypted
    "IsActive" BOOLEAN NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL
);
CREATE INDEX "IX_WebhookSubscriptions_TenantId" ON "WebhookSubscriptions"("TenantId");

-- WebhookDeliveryLogs Table
CREATE TABLE "WebhookDeliveryLogs" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "SubscriptionId" UUID NOT NULL REFERENCES "WebhookSubscriptions"("Id") ON DELETE CASCADE,
    "Timestamp" TIMESTAMPTZ NOT NULL,
    "StatusCode" INT NOT NULL,
    "Request" JSONB NOT NULL,
    "Response" TEXT,
    "Success" BOOLEAN NOT NULL
);
CREATE INDEX "IX_WebhookDeliveryLogs_SubscriptionId" ON "WebhookDeliveryLogs"("SubscriptionId");

-- =============================================
--  Dynamic Schema and Extensibility
-- =============================================

CREATE TABLE "EntitySchemas" (
    "Id" UUID PRIMARY KEY,
    "TenantId" UUID NOT NULL REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    "Name" VARCHAR(255) NOT NULL,
    "Version" INT NOT NULL,
    "IsActive" BOOLEAN NOT NULL,
    UNIQUE("TenantId", "Name", "Version")
);

CREATE TABLE "FieldDefinitions" (
    "Id" UUID PRIMARY KEY,
    "SchemaId" UUID NOT NULL REFERENCES "EntitySchemas"("Id") ON DELETE CASCADE,
    "ParentId" UUID REFERENCES "FieldDefinitions"("Id"),
    "Name" VARCHAR(255) NOT NULL,
    "DataType" INT NOT NULL, -- Enum as integer
    "IsRequired" BOOLEAN NOT NULL,
    "IsArray" BOOLEAN NOT NULL
);

CREATE TABLE "FieldValues" (
    "Id" UUID PRIMARY KEY,
    "EntityId" UUID NOT NULL, -- FK to the entity instance, e.g., "Items.Id"
    "FieldDefinitionId" UUID NOT NULL REFERENCES "FieldDefinitions"("Id") ON DELETE CASCADE,
    "Value" TEXT
);
CREATE INDEX "IX_FieldValues_EntityId" ON "FieldValues"("EntityId");
CREATE INDEX "IX_FieldValues_FieldDefinitionId" ON "FieldValues"("FieldDefinitionId");


-- =================================================================
--  End of Schema
-- =================================================================
