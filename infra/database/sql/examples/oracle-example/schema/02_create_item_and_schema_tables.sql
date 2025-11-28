-- File: 02_create_item_and_schema_tables.sql
-- Description: Creates tables for items, dynamic schemas, and field values for Oracle.

-- Each statement needs to be run separately.

-- Items table
CREATE TABLE "Items" (
    "Id" RAW(16) DEFAULT SYS_GUID() NOT NULL PRIMARY KEY,
    "TenantId" RAW(16) NOT NULL,
    "Name" NVARCHAR2(255) NOT NULL,
    "Sku" NVARCHAR2(100) NOT NULL,
    "Quantity" NUMBER(10) DEFAULT 0 NOT NULL,
    "IsDeleted" NUMBER(1) DEFAULT 0 NOT NULL,
    "Version" NUMBER(10) DEFAULT 1 NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE,
    CONSTRAINT "FK_Items_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_Items_Sku_TenantId" UNIQUE ("Sku", "TenantId")
);
/

-- EntitySchemas table
CREATE TABLE "EntitySchemas" (
    "Id" RAW(16) DEFAULT SYS_GUID() NOT NULL PRIMARY KEY,
    "TenantId" RAW(16) NOT NULL,
    "Name" NVARCHAR2(100) NOT NULL,
    "Description" NCLOB,
    "Version" NUMBER(10) DEFAULT 1 NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE,
    CONSTRAINT "FK_EntitySchemas_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_EntitySchemas_Name_TenantId" UNIQUE ("Name", "TenantId")
);
/

-- FieldDefinitions table
CREATE TABLE "FieldDefinitions" (
    "Id" RAW(16) DEFAULT SYS_GUID() NOT NULL PRIMARY KEY,
    "TenantId" RAW(16) NOT NULL,
    "EntitySchemaId" RAW(16) NOT NULL,
    "ParentId" RAW(16),
    "Name" NVARCHAR2(100) NOT NULL,
    "Type" NUMBER(10) NOT NULL, -- Corresponds to the DataType enum
    "IsRequired" NUMBER(1) DEFAULT 0 NOT NULL,
    "OptionsJson" NCLOB,
    "ValidationRegex" NVARCHAR2(512),
    "DefaultValue" NVARCHAR2(255),
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE,
    CONSTRAINT "FK_FieldDef_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_FieldDef_EntitySchemaId" FOREIGN KEY ("EntitySchemaId") REFERENCES "EntitySchemas"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_FieldDef_ParentId" FOREIGN KEY ("ParentId") REFERENCES "FieldDefinitions"("Id") ON DELETE SET NULL,
    CONSTRAINT "CHK_FieldDef_OptionsJson" CHECK ("OptionsJson" IS JSON)
);
/

-- FieldValues table
CREATE TABLE "FieldValues" (
    "Id" RAW(16) DEFAULT SYS_GUID() NOT NULL PRIMARY KEY,
    "TenantId" RAW(16) NOT NULL,
    "EntityId" RAW(16) NOT NULL,
    "FieldDefinitionId" RAW(16) NOT NULL,
    "Value" NCLOB,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE,
    CONSTRAINT "FK_FieldValues_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_FieldValues_FieldDefId" FOREIGN KEY ("FieldDefinitionId") REFERENCES "FieldDefinitions"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_FieldValues_Entity_Field" UNIQUE ("EntityId", "FieldDefinitionId")
);
/

-- Indexes for performance
CREATE INDEX "IX_Items_TenantId" ON "Items"("TenantId");
/
CREATE INDEX "IX_EntitySchemas_TenantId" ON "EntitySchemas"("TenantId");
/
CREATE INDEX "IX_FieldDef_EntitySchemaId" ON "FieldDefinitions"("EntitySchemaId");
/
CREATE INDEX "IX_FieldValues_EntityId" ON "FieldValues"("EntityId");
/
