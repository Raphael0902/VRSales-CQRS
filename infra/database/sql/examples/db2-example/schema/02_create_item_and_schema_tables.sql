-- File: 02_create_item_and_schema_tables.sql
-- Description: Creates tables for items, dynamic schemas, and field values for DB2.

-- Items table
CREATE TABLE "Items" (
    "Id" VARCHAR(36) FOR BIT DATA NOT NULL PRIMARY KEY,
    "TenantId" VARCHAR(36) FOR BIT DATA NOT NULL,
    "Name" VARCHAR(255) NOT NULL,
    "Sku" VARCHAR(100) NOT NULL,
    "Quantity" INTEGER NOT NULL DEFAULT 0,
    "IsDeleted" SMALLINT NOT NULL DEFAULT 0,
    "Version" INTEGER NOT NULL DEFAULT 1,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    CONSTRAINT "FK_Items_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_Items_Sku_TenantId" UNIQUE ("Sku", "TenantId")
);

-- EntitySchemas table
CREATE TABLE "EntitySchemas" (
    "Id" VARCHAR(36) FOR BIT DATA NOT NULL PRIMARY KEY,
    "TenantId" VARCHAR(36) FOR BIT DATA NOT NULL,
    "Name" VARCHAR(100) NOT NULL,
    "Description" CLOB(1M),
    "Version" INTEGER NOT NULL DEFAULT 1,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    CONSTRAINT "FK_EntitySchemas_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_EntitySchemas_Name_TenantId" UNIQUE ("Name", "TenantId")
);

-- FieldDefinitions table
CREATE TABLE "FieldDefinitions" (
    "Id" VARCHAR(36) FOR BIT DATA NOT NULL PRIMARY KEY,
    "TenantId" VARCHAR(36) FOR BIT DATA NOT NULL,
    "EntitySchemaId" VARCHAR(36) FOR BIT DATA NOT NULL,
    "ParentId" VARCHAR(36) FOR BIT DATA,
    "Name" VARCHAR(100) NOT NULL,
    "Type" INTEGER NOT NULL, -- Corresponds to the DataType enum
    "IsRequired" SMALLINT NOT NULL DEFAULT 0,
    "OptionsJson" CLOB(1M),
    "ValidationRegex" VARCHAR(512),
    "DefaultValue" VARCHAR(255),
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    CONSTRAINT "FK_FieldDef_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_FieldDef_EntitySchemaId" FOREIGN KEY ("EntitySchemaId") REFERENCES "EntitySchemas"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_FieldDef_ParentId" FOREIGN KEY ("ParentId") REFERENCES "FieldDefinitions"("Id") ON DELETE SET NULL
);

-- FieldValues table
CREATE TABLE "FieldValues" (
    "Id" VARCHAR(36) FOR BIT DATA NOT NULL PRIMARY KEY,
    "TenantId" VARCHAR(36) FOR BIT DATA NOT NULL,
    "EntityId" VARCHAR(36) FOR BIT DATA NOT NULL,
    "FieldDefinitionId" VARCHAR(36) FOR BIT DATA NOT NULL,
    "Value" CLOB(1M),
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    CONSTRAINT "FK_FieldValues_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_FieldValues_FieldDefId" FOREIGN KEY ("FieldDefinitionId") REFERENCES "FieldDefinitions"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_FieldValues_Entity_Field" UNIQUE ("EntityId", "FieldDefinitionId")
);

-- Indexes for performance
CREATE INDEX "IX_Items_TenantId" ON "Items"("TenantId");
CREATE INDEX "IX_EntitySchemas_TenantId" ON "EntitySchemas"("TenantId");
CREATE INDEX "IX_FieldDef_EntitySchemaId" ON "FieldDefinitions"("EntitySchemaId");
CREATE INDEX "IX_FieldValues_EntityId" ON "FieldValues"("EntityId");
