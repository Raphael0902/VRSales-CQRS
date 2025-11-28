-- =================================================================
--  Ready-to-Use Development Database for Storia-LITE on PostgreSQL
--  Version: 1.0
--  Description: This script creates the entire schema, seeds it
--               with essential data, and populates it with a
--               rich set of sample data for development and
--               demonstration purposes.
--
--  Usage: Run this single file on a clean database.
-- =================================================================

--  Step 1: Include the entire schema creation script.
--  (In a real-world scenario, you might use \i `setup/01-schema.sql`
--   but for portability, we'll include the content directly)
-- =================================================================

-- Enable UUID extension if not already enabled
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Core Tenancy and Identity Tables
CREATE TABLE "Tenants" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "Name" VARCHAR(255) NOT NULL,
    "HomeRegion" VARCHAR(100),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ
);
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
CREATE TABLE "Roles" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "TenantId" UUID NOT NULL REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    "Name" VARCHAR(100) NOT NULL,
    "IsImmutable" BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE("Name", "TenantId")
);
CREATE TABLE "UserRoles" (
    "UserId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "RoleId" UUID NOT NULL REFERENCES "Roles"("Id") ON DELETE CASCADE,
    PRIMARY KEY ("UserId", "RoleId")
);
CREATE TABLE "Permissions" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "Name" VARCHAR(255) NOT NULL UNIQUE
);
CREATE TABLE "RolePermissions" (
    "RoleId" UUID NOT NULL REFERENCES "Roles"("Id") ON DELETE CASCADE,
    "PermissionId" UUID NOT NULL REFERENCES "Permissions"("Id") ON DELETE CASCADE,
    PRIMARY KEY ("RoleId", "PermissionId")
);
CREATE TABLE "UserPermissions" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "UserId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "PermissionId" UUID NOT NULL REFERENCES "Permissions"("Id") ON DELETE CASCADE,
    UNIQUE("UserId", "PermissionId")
);
CREATE TABLE "RefreshTokens" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "UserId" UUID NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "Token" TEXT NOT NULL,
    "Expires" TIMESTAMPTZ NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "RevokedAt" TIMESTAMPTZ
);

-- Event Sourcing and Messaging Tables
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
CREATE TABLE "Snapshots" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "AggregateId" UUID NOT NULL UNIQUE,
    "AggregateType" VARCHAR(255) NOT NULL,
    "Version" INT NOT NULL,
    "State" JSONB NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE TABLE "OutboxMessages" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "EventType" VARCHAR(255) NOT NULL,
    "Data" JSONB NOT NULL,
    "OccurredOn" TIMESTAMPTZ NOT NULL,
    "ProcessedAt" TIMESTAMPTZ,
    "Error" TEXT
);

-- Business and Domain-Specific Tables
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
CREATE TABLE "WebhookSubscriptions" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "TenantId" UUID NOT NULL REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    "Url" TEXT NOT NULL,
    "Secret" TEXT NOT NULL,
    "IsActive" BOOLEAN NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL
);
CREATE TABLE "WebhookDeliveryLogs" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "SubscriptionId" UUID NOT NULL REFERENCES "WebhookSubscriptions"("Id") ON DELETE CASCADE,
    "Timestamp" TIMESTAMPTZ NOT NULL,
    "StatusCode" INT NOT NULL,
    "Request" JSONB NOT NULL,
    "Response" TEXT,
    "Success" BOOLEAN NOT NULL
);

-- Dynamic Schema and Extensibility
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
    "DataType" INT NOT NULL,
    "IsRequired" BOOLEAN NOT NULL,
    "IsArray" BOOLEAN NOT NULL
);
CREATE TABLE "FieldValues" (
    "Id" UUID PRIMARY KEY,
    "EntityId" UUID NOT NULL,
    "FieldDefinitionId" UUID NOT NULL REFERENCES "FieldDefinitions"("Id") ON DELETE CASCADE,
    "Value" TEXT
);

-- Add Indexes
CREATE INDEX "IX_Users_TenantId" ON "Users"("TenantId");
CREATE INDEX "IX_Roles_TenantId" ON "Roles"("TenantId");
CREATE INDEX "IX_UserRoles_RoleId" ON "UserRoles"("RoleId");
CREATE INDEX "IX_RolePermissions_PermissionId" ON "RolePermissions"("PermissionId");
CREATE INDEX "IX_UserPermissions_PermissionId" ON "UserPermissions"("PermissionId");
CREATE INDEX "IX_RefreshTokens_UserId" ON "RefreshTokens"("UserId");
CREATE INDEX "IX_EventStore_AggregateId" ON "EventStore"("AggregateId");
CREATE INDEX "IX_Items_TenantId" ON "Items"("TenantId");
CREATE INDEX "IX_WebhookSubscriptions_TenantId" ON "WebhookSubscriptions"("TenantId");
CREATE INDEX "IX_WebhookDeliveryLogs_SubscriptionId" ON "WebhookDeliveryLogs"("SubscriptionId");
CREATE INDEX "IX_FieldValues_EntityId" ON "FieldValues"("EntityId");
CREATE INDEX "IX_FieldValues_FieldDefinitionId" ON "FieldValues"("FieldDefinitionId");


-- =================================================================
--  Step 2: Include the essential seed data.
-- =================================================================

DO $$
DECLARE
    default_tenant_id UUID := 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
BEGIN
    INSERT INTO "Tenants" ("Id", "Name", "HomeRegion") VALUES (default_tenant_id, 'Default Tenant', 'us-east-1');
    INSERT INTO "Permissions" ("Id", "Name") VALUES
        ('c1f7f418-b218-4c12-9b2f-3a2e37e9668e', 'permissions:read'),
        ('d2e3b4a5-c6d7-8e9f-a1b2-c3d4e5f6a7b8', 'permissions:write'),
        ('a1b2c3d4-e5f6-7890-1234-567890abcde0', 'users:read'),
        ('b2c3d4e5-f6a7-8901-2345-67890abcdef1', 'users:write'),
        ('c3d4e5f6-a7b8-9012-3456-7890abcdef12', 'users:delete'),
        ('d4e5f6a7-b8c9-0123-4567-890abcdef123', 'roles:read'),
        ('e5f6a7b8-c9d0-1234-5678-90abcdef1234', 'roles:write'),
        ('f6a7b8c9-d0e1-2345-6789-0abcdef12345', 'items:read'),
        ('a7b8c9d0-e1f2-3456-7890-bcdef1234567', 'items:write'),
        ('b8c9d0e1-f2a3-4567-8901-cdef12345678', 'items:delete'),
        ('c9d0e1f2-a3b4-5678-9012-def123456789', 'webhooks:manage'),
        ('d0e1f2a3-b4c5-6789-0123-ef1234567890', 'audit:read'),
        ('e1f2a3b4-c5d6-7890-1234-f12345678901', 'schemas:manage')
    ON CONFLICT ("Name") DO NOTHING;
END $$;
DO $$
DECLARE
    default_tenant_id UUID := 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
    admin_role_id UUID;
    user_role_id UUID;
BEGIN
    INSERT INTO "Roles" ("TenantId", "Name", "IsImmutable") VALUES (default_tenant_id, 'Admin', TRUE) ON CONFLICT ("Name", "TenantId") DO NOTHING;
    INSERT INTO "Roles" ("TenantId", "Name", "IsImmutable") VALUES (default_tenant_id, 'User', TRUE) ON CONFLICT ("Name", "TenantId") DO NOTHING;

    SELECT "Id" INTO admin_role_id FROM "Roles" WHERE "Name" = 'Admin' AND "TenantId" = default_tenant_id;
    IF admin_role_id IS NOT NULL THEN
        INSERT INTO "RolePermissions" ("RoleId", "PermissionId") SELECT admin_role_id, "Id" FROM "Permissions" ON CONFLICT DO NOTHING;
    END IF;

    SELECT "Id" INTO user_role_id FROM "Roles" WHERE "Name" = 'User' AND "TenantId" = default_tenant_id;
    IF user_role_id IS NOT NULL THEN
        INSERT INTO "RolePermissions" ("RoleId", "PermissionId") SELECT user_role_id, p."Id" FROM "Permissions" p WHERE p."Name" IN ('items:read', 'items:write') ON CONFLICT DO NOTHING;
    END IF;
END $$;
DO $$
DECLARE
    default_tenant_id UUID := 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
    admin_user_id UUID;
    admin_role_id UUID;
BEGIN
    INSERT INTO "Users" ("TenantId", "FullName", "Email", "PasswordHash")
    VALUES (default_tenant_id, 'Default Admin', 'admin@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u')
    ON CONFLICT ("Email", "TenantId") DO NOTHING
    RETURNING "Id" INTO admin_user_id;

    SELECT "Id" INTO admin_role_id FROM "Roles" WHERE "Name" = 'Admin' AND "TenantId" = default_tenant_id;
    IF admin_user_id IS NOT NULL AND admin_role_id IS NOT NULL THEN
        INSERT INTO "UserRoles" ("UserId", "RoleId") VALUES (admin_user_id, admin_role_id) ON CONFLICT DO NOTHING;
    END IF;
END $$;

-- =================================================================
--  Step 3: Populate with rich sample data for development.
-- =================================================================

DO $$
DECLARE
    default_tenant_id UUID := 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
    dev_user_id UUID;
    user_role_id UUID;
    item_1_id UUID := '11111111-1111-1111-1111-111111111111';
    item_2_id UUID := '22222222-2222-2222-2222-222222222222';
    item_3_id UUID := '33333333-3333-3333-3333-333333333333';
BEGIN
    -- Create a sample developer user
    INSERT INTO "Users" ("TenantId", "FullName", "Email", "PasswordHash")
    VALUES (default_tenant_id, 'Dev User', 'dev@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u') -- password is 'admin'
    ON CONFLICT ("Email", "TenantId") DO NOTHING
    RETURNING "Id" INTO dev_user_id;

    SELECT "Id" INTO user_role_id FROM "Roles" WHERE "Name" = 'User' AND "TenantId" = default_tenant_id;
    IF dev_user_id IS NOT NULL AND user_role_id IS NOT NULL THEN
        INSERT INTO "UserRoles" ("UserId", "RoleId") VALUES (dev_user_id, user_role_id) ON CONFLICT DO NOTHING;
    END IF;

    -- Create sample items in the read model table
    -- In a real CQRS system, this would be populated by a projection,
    -- but for dev setup, we insert directly.
    INSERT INTO "Items" ("Id", "TenantId", "Name", "Sku", "Quantity", "CreatedAt") VALUES
        (item_1_id, default_tenant_id, 'Laptop Pro 15"', 'LP15-2025', 50, NOW()),
        (item_2_id, default_tenant_id, 'Wireless Mechanical Keyboard', 'WMK-RGB-01', 120, NOW()),
        (item_3_id, default_tenant_id, '4K UltraWide Monitor', 'UWM-4K-27', 75, NOW())
    ON CONFLICT ("Sku", "TenantId") DO NOTHING;

    -- Create corresponding event streams for the items
    -- Item 1: Created and stock increased
    INSERT INTO "EventStore" ("AggregateId", "AggregateType", "Version", "EventType", "Data") VALUES
        (item_1_id, 'Item', 1, 'ItemCreatedEvent', '{"Name": "Laptop Pro 15\\"", "Sku": "LP15-2025", "InitialQuantity": 40}'),
        (item_1_id, 'Item', 2, 'StockIncreasedEvent', '{"Quantity": 10, "UserId": "00000000-0000-0000-0000-000000000000"}');

    -- Item 2: Created
    INSERT INTO "EventStore" ("AggregateId", "AggregateType", "Version", "EventType", "Data") VALUES
        (item_2_id, 'Item', 1, 'ItemCreatedEvent', '{"Name": "Wireless Mechanical Keyboard", "Sku": "WMK-RGB-01", "InitialQuantity": 120}');

    -- Item 3: Created and stock decreased
    INSERT INTO "EventStore" ("AggregateId", "AggregateType", "Version", "EventType", "Data") VALUES
        (item_3_id, 'Item', 1, 'ItemCreatedEvent', '{"Name": "4K UltraWide Monitor", "Sku": "UWM-4K-27", "InitialQuantity": 100}'),
        (item_3_id, 'Item', 2, 'StockDecreasedEvent', '{"Quantity": 25, "UserId": "00000000-0000-0000-0000-000000000000"}');

    -- Create a sample webhook subscription
    INSERT INTO "WebhookSubscriptions" ("TenantId", "Url", "Secret", "IsActive", "CreatedAt") VALUES
        (default_tenant_id, 'https://webhook.site/sample-endpoint', 'super-secret-key-123', true, NOW());

END $$;


-- =================================================================
--  End of Script
-- =================================================================
