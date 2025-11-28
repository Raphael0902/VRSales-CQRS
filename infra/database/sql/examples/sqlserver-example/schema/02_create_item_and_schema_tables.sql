-- File: 02_create_item_and_schema_tables.sql
-- Description: Creates tables for items, dynamic schemas, and field values for SQL Server.

-- Items table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Items' and xtype='U')
BEGIN
    CREATE TABLE Items (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        TenantId UNIQUEIDENTIFIER NOT NULL,
        Name NVARCHAR(255) NOT NULL,
        Sku NVARCHAR(100) NOT NULL,
        Quantity INT NOT NULL DEFAULT 0,
        IsDeleted BIT NOT NULL DEFAULT 0,
        Version INT NOT NULL DEFAULT 1,
        CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        UpdatedAt DATETIMEOFFSET,
        CONSTRAINT FK_Items_TenantId FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_Items_Sku_TenantId UNIQUE (Sku, TenantId)
    );
END;

-- EntitySchemas table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EntitySchemas' and xtype='U')
BEGIN
    CREATE TABLE EntitySchemas (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        TenantId UNIQUEIDENTIFIER NOT NULL,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(MAX),
        Version INT NOT NULL DEFAULT 1,
        CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        UpdatedAt DATETIMEOFFSET,
        CONSTRAINT FK_EntitySchemas_TenantId FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_EntitySchemas_Name_TenantId UNIQUE (Name, TenantId)
    );
END;

-- FieldDefinitions table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='FieldDefinitions' and xtype='U')
BEGIN
    CREATE TABLE FieldDefinitions (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        TenantId UNIQUEIDENTIFIER NOT NULL,
        EntitySchemaId UNIQUEIDENTIFIER NOT NULL,
        ParentId UNIQUEIDENTIFIER,
        Name NVARCHAR(100) NOT NULL,
        Type INT NOT NULL, -- Corresponds to the DataType enum
        IsRequired BIT NOT NULL DEFAULT 0,
        OptionsJson NVARCHAR(MAX), -- Storing JSON as string
        ValidationRegex NVARCHAR(512),
        DefaultValue NVARCHAR(255),
        CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        UpdatedAt DATETIMEOFFSET,
        CONSTRAINT FK_FieldDefinitions_TenantId FOREIGN KEY (TenantId) REFERENCES Tenants(Id), -- No ON DELETE CASCADE here, manual cleanup might be safer
        CONSTRAINT FK_FieldDefinitions_EntitySchemaId FOREIGN KEY (EntitySchemaId) REFERENCES EntitySchemas(Id) ON DELETE CASCADE,
        CONSTRAINT FK_FieldDefinitions_ParentId FOREIGN KEY (ParentId) REFERENCES FieldDefinitions(Id) ON DELETE NO ACTION
    );
END;

-- FieldValues table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='FieldValues' and xtype='U')
BEGIN
    CREATE TABLE FieldValues (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        TenantId UNIQUEIDENTIFIER NOT NULL,
        EntityId UNIQUEIDENTIFIER NOT NULL, -- The ID of the item, customer, etc.
        FieldDefinitionId UNIQUEIDENTIFIER NOT NULL,
        Value NVARCHAR(MAX),
        CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        UpdatedAt DATETIMEOFFSET,
        CONSTRAINT FK_FieldValues_TenantId FOREIGN KEY (TenantId) REFERENCES Tenants(Id), -- No ON DELETE CASCADE here
        CONSTRAINT FK_FieldValues_FieldDefinitionId FOREIGN KEY (FieldDefinitionId) REFERENCES FieldDefinitions(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_FieldValues_EntityId_FieldDefinitionId UNIQUE (EntityId, FieldDefinitionId)
    );
END;

-- Indexes for performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Items_TenantId' AND object_id = OBJECT_ID('Items'))
BEGIN
    CREATE INDEX IX_Items_TenantId ON Items(TenantId);
END;

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_EntitySchemas_TenantId' AND object_id = OBJECT_ID('EntitySchemas'))
BEGIN
    CREATE INDEX IX_EntitySchemas_TenantId ON EntitySchemas(TenantId);
END;

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_FieldDefinitions_EntitySchemaId' AND object_id = OBJECT_ID('FieldDefinitions'))
BEGIN
    CREATE INDEX IX_FieldDefinitions_EntitySchemaId ON FieldDefinitions(EntitySchemaId);
END;

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_FieldValues_EntityId' AND object_id = OBJECT_ID('FieldValues'))
BEGIN
    CREATE INDEX IX_FieldValues_EntityId ON FieldValues(EntityId);
END;
