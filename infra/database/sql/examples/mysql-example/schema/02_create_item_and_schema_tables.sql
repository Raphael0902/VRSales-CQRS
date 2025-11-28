-- File: 02_create_item_and_schema_tables.sql
-- Description: Creates tables for items, dynamic schemas, and field values for MySQL.

-- Items table
CREATE TABLE IF NOT EXISTS `Items` (
    `Id` CHAR(36) NOT NULL,
    `TenantId` CHAR(36) NOT NULL,
    `Name` VARCHAR(255) NOT NULL,
    `Sku` VARCHAR(100) NOT NULL,
    `Quantity` INT NOT NULL DEFAULT 0,
    `IsDeleted` BIT(1) NOT NULL DEFAULT 0,
    `Version` INT NOT NULL DEFAULT 1,
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAt` DATETIME(6),
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UQ_Items_Sku_TenantId` (`Sku`, `TenantId`),
    KEY `IX_Items_TenantId` (`TenantId`),
    CONSTRAINT `FK_Items_TenantId` FOREIGN KEY (`TenantId`) REFERENCES `Tenants` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- EntitySchemas table
CREATE TABLE IF NOT EXISTS `EntitySchemas` (
    `Id` CHAR(36) NOT NULL,
    `TenantId` CHAR(36) NOT NULL,
    `Name` VARCHAR(100) NOT NULL,
    `Description` TEXT,
    `Version` INT NOT NULL DEFAULT 1,
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAt` DATETIME(6),
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UQ_EntitySchemas_Name_TenantId` (`Name`, `TenantId`),
    KEY `IX_EntitySchemas_TenantId` (`TenantId`),
    CONSTRAINT `FK_EntitySchemas_TenantId` FOREIGN KEY (`TenantId`) REFERENCES `Tenants` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- FieldDefinitions table
CREATE TABLE IF NOT EXISTS `FieldDefinitions` (
    `Id` CHAR(36) NOT NULL,
    `TenantId` CHAR(36) NOT NULL,
    `EntitySchemaId` CHAR(36) NOT NULL,
    `ParentId` CHAR(36),
    `Name` VARCHAR(100) NOT NULL,
    `Type` INT NOT NULL, -- Corresponds to the DataType enum
    `IsRequired` BIT(1) NOT NULL DEFAULT 0,
    `OptionsJson` JSON,
    `ValidationRegex` VARCHAR(512),
    `DefaultValue` VARCHAR(255),
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAt` DATETIME(6),
    PRIMARY KEY (`Id`),
    KEY `IX_FieldDefinitions_EntitySchemaId` (`EntitySchemaId`),
    CONSTRAINT `FK_FieldDefinitions_TenantId` FOREIGN KEY (`TenantId`) REFERENCES `Tenants` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_FieldDefinitions_EntitySchemaId` FOREIGN KEY (`EntitySchemaId`) REFERENCES `EntitySchemas` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_FieldDefinitions_ParentId` FOREIGN KEY (`ParentId`) REFERENCES `FieldDefinitions` (`Id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- FieldValues table
CREATE TABLE IF NOT EXISTS `FieldValues` (
    `Id` CHAR(36) NOT NULL,
    `TenantId` CHAR(36) NOT NULL,
    `EntityId` CHAR(36) NOT NULL, -- The ID of the item, customer, etc.
    `FieldDefinitionId` CHAR(36) NOT NULL,
    `Value` TEXT,
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAt` DATETIME(6),
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UQ_FieldValues_EntityId_FieldDefinitionId` (`EntityId`, `FieldDefinitionId`),
    KEY `IX_FieldValues_EntityId` (`EntityId`),
    CONSTRAINT `FK_FieldValues_TenantId` FOREIGN KEY (`TenantId`) REFERENCES `Tenants` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_FieldValues_FieldDefinitionId` FOREIGN KEY (`FieldDefinitionId`) REFERENCES `FieldDefinitions` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
