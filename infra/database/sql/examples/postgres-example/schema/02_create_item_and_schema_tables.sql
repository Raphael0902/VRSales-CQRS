-- File: 02_create_item_and_schema_tables.sql
-- Description: Creates tables for items, dynamic schemas, and field values.

-- Items table
-- Stores the core inventory items for each tenant.
CREATE TABLE IF NOT EXISTS "Items" (
    "Id" UUID PRIMARY KEY,
    "TenantId" UUID NOT NULL,
    "Name" VARCHAR(255) NOT NULL,
    "Sku" VARCHAR(100) NOT NULL,
    "Quantity" INTEGER NOT NULL DEFAULT 0,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "Version" INTEGER NOT NULL DEFAULT 1,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    CONSTRAINT "FK_Items_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_Items_Sku_TenantId" UNIQUE ("Sku", "TenantId")
);

-- EntitySchemas table
-- Defines the types of entities that can have custom fields (e.g., "Item", "Customer").
CREATE TABLE IF NOT EXISTS "EntitySchemas" (
    "Id" UUID PRIMARY KEY,
    "TenantId" UUID NOT NULL,
    "Name" VARCHAR(100) NOT NULL,
    "Description" TEXT,
    "Version" INTEGER NOT NULL DEFAULT 1,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    CONSTRAINT "FK_EntitySchemas_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_EntitySchemas_Name_TenantId" UNIQUE ("Name", "TenantId")
);

-- FieldDefinitions table
-- Defines the custom fields for a given EntitySchema.
CREATE TABLE IF NOT EXISTS "FieldDefinitions" (
    "Id" UUID PRIMARY KEY,
    "TenantId" UUID NOT NULL,
    "EntitySchemaId" UUID NOT NULL,
    "ParentId" UUID,
    "Name" VARCHAR(100) NOT NULL,
    "Type" INTEGER NOT NULL, -- Corresponds to the DataType enum
    "IsRequired" BOOLEAN NOT NULL DEFAULT FALSE,
    "OptionsJson" JSONB,
    "ValidationRegex" VARCHAR(512),
    "DefaultValue" VARCHAR(255),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    CONSTRAINT "FK_FieldDefinitions_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_FieldDefinitions_EntitySchemaId" FOREIGN KEY ("EntitySchemaId") REFERENCES "EntitySchemas"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_FieldDefinitions_ParentId" FOREIGN KEY ("ParentId") REFERENCES "FieldDefinitions"("Id") ON DELETE SET NULL
);

-- FieldValues table
-- Stores the actual values for the custom fields on an entity instance (e.g., a specific Item).
CREATE TABLE IF NOT EXISTS "FieldValues" (
    "Id" UUID PRIMARY KEY,
    "TenantId" UUID NOT NULL,
    "EntityId" UUID NOT NULL, -- The ID of the item, customer, etc.
    "FieldDefinitionId" UUID NOT NULL,
    "Value" TEXT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    CONSTRAINT "FK_FieldValues_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_FieldValues_FieldDefinitionId" FOREIGN KEY ("FieldDefinitionId") REFERENCES "FieldDefinitions"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_FieldValues_EntityId_FieldDefinitionId" UNIQUE ("EntityId", "FieldDefinitionId")
);

-- Indexes for performance
CREATE INDEX IF NOT EXISTS "IX_Items_TenantId" ON "Items"("TenantId");
CREATE INDEX IF NOT EXISTS "IX_EntitySchemas_TenantId" ON "EntitySchemas"("TenantId");
CREATE INDEX IF NOT EXISTS "IX_FieldDefinitions_EntitySchemaId" ON "FieldDefinitions"("EntitySchemaId");
CREATE INDEX IF NOT EXISTS "IX_FieldValues_EntityId" ON "FieldValues"("EntityId");
