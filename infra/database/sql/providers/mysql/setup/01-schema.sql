-- =================================================================
--  Schema for Storia-LITE on MySQL
--  Version: 1.0
--  Description: This script creates the complete database schema
--               including tables, relationships, and indexes.
-- =================================================================

-- =============================================
--  Core Tenancy and Identity Tables
-- =============================================

-- Tenants Table
CREATE TABLE IF NOT EXISTS `Tenants` (
    `Id` BINARY(16) PRIMARY KEY,
    `Name` VARCHAR(255) NOT NULL,
    `HomeRegion` VARCHAR(100) NULL,
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAt` DATETIME(6) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Users Table
CREATE TABLE IF NOT EXISTS `Users` (
    `Id` BINARY(16) PRIMARY KEY,
    `TenantId` BINARY(16) NOT NULL,
    `FullName` VARCHAR(255) NOT NULL,
    `Email` VARCHAR(255) NOT NULL,
    `PasswordHash` TEXT NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT TRUE,
    `ExternalId` VARCHAR(255) NULL,
    `AuthenticationType` VARCHAR(50) NULL,
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAt` DATETIME(6) NULL,
    UNIQUE KEY `UK_Users_Email_TenantId` (`Email`, `TenantId`),
    INDEX `IX_Users_TenantId` (`TenantId`),
    INDEX `IX_Users_ExternalId` (`ExternalId`),
    FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Roles Table
CREATE TABLE IF NOT EXISTS `Roles` (
    `Id` BINARY(16) PRIMARY KEY,
    `TenantId` BINARY(16) NOT NULL,
    `Name` VARCHAR(100) NOT NULL,
    `IsImmutable` BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE KEY `UK_Roles_Name_TenantId` (`Name`, `TenantId`),
    INDEX `IX_Roles_TenantId` (`TenantId`),
    FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- UserRoles Junction Table
CREATE TABLE IF NOT EXISTS `UserRoles` (
    `UserId` BINARY(16) NOT NULL,
    `RoleId` BINARY(16) NOT NULL,
    PRIMARY KEY (`UserId`, `RoleId`),
    INDEX `IX_UserRoles_RoleId` (`RoleId`),
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`RoleId`) REFERENCES `Roles`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Permissions Table
CREATE TABLE IF NOT EXISTS `Permissions` (
    `Id` BINARY(16) PRIMARY KEY,
    `Name` VARCHAR(255) NOT NULL UNIQUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- RolePermissions Junction Table
CREATE TABLE IF NOT EXISTS `RolePermissions` (
    `RoleId` BINARY(16) NOT NULL,
    `PermissionId` BINARY(16) NOT NULL,
    PRIMARY KEY (`RoleId`, `PermissionId`),
    INDEX `IX_RolePermissions_PermissionId` (`PermissionId`),
    FOREIGN KEY (`RoleId`) REFERENCES `Roles`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`PermissionId`) REFERENCES `Permissions`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- UserPermissions Junction Table
CREATE TABLE IF NOT EXISTS `UserPermissions` (
    `Id` BINARY(16) PRIMARY KEY,
    `UserId` BINARY(16) NOT NULL,
    `PermissionId` BINARY(16) NOT NULL,
    UNIQUE KEY `UK_UserPermissions_UserId_PermissionId` (`UserId`, `PermissionId`),
    INDEX `IX_UserPermissions_PermissionId` (`PermissionId`),
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`PermissionId`) REFERENCES `Permissions`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- RefreshTokens Table
CREATE TABLE IF NOT EXISTS `RefreshTokens` (
    `Id` BINARY(16) PRIMARY KEY,
    `UserId` BINARY(16) NOT NULL,
    `Token` TEXT NOT NULL,
    `Expires` DATETIME(6) NOT NULL,
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `RevokedAt` DATETIME(6) NULL,
    INDEX `IX_RefreshTokens_UserId` (`UserId`),
    FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
--  Event Sourcing and Messaging Tables
-- =============================================

-- EventStore Table
CREATE TABLE IF NOT EXISTS `EventStore` (
    `Id` BINARY(16) PRIMARY KEY,
    `AggregateId` BINARY(16) NOT NULL,
    `AggregateType` VARCHAR(255) NOT NULL,
    `Version` INT NOT NULL,
    `EventType` VARCHAR(255) NOT NULL,
    `Data` JSON NOT NULL,
    `Metadata` JSON NULL,
    `OccurredOn` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    UNIQUE KEY `UK_EventStore_AggregateId_Version` (`AggregateId`, `Version`),
    INDEX `IX_EventStore_AggregateId` (`AggregateId`),
    INDEX `IX_EventStore_AggregateType` (`AggregateType`),
    INDEX `IX_EventStore_EventType` (`EventType`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Snapshots Table
CREATE TABLE IF NOT EXISTS `Snapshots` (
    `Id` BINARY(16) PRIMARY KEY,
    `AggregateId` BINARY(16) NOT NULL UNIQUE,
    `AggregateType` VARCHAR(255) NOT NULL,
    `Version` INT NOT NULL,
    `State` JSON NOT NULL,
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    INDEX `IX_Snapshots_AggregateType` (`AggregateType`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- OutboxMessages Table
CREATE TABLE IF NOT EXISTS `OutboxMessages` (
    `Id` BINARY(16) PRIMARY KEY,
    `EventType` VARCHAR(255) NOT NULL,
    `Data` JSON NOT NULL,
    `OccurredOn` DATETIME(6) NOT NULL,
    `ProcessedAt` DATETIME(6) NULL,
    `Error` TEXT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
--  Business and Domain-Specific Tables
-- =============================================

-- Items Read Model Table
CREATE TABLE IF NOT EXISTS `Items` (
    `Id` BINARY(16) PRIMARY KEY,
    `TenantId` BINARY(16) NOT NULL,
    `Name` VARCHAR(255) NOT NULL,
    `Sku` VARCHAR(100) NOT NULL,
    `Quantity` INT NOT NULL,
    `IsDeleted` BOOLEAN NOT NULL DEFAULT FALSE,
    `CreatedAt` DATETIME(6) NOT NULL,
    `UpdatedAt` DATETIME(6) NULL,
    UNIQUE KEY `UK_Items_Sku_TenantId` (`Sku`, `TenantId`),
    INDEX `IX_Items_TenantId` (`TenantId`),
    FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- WebhookSubscriptions Table
CREATE TABLE IF NOT EXISTS `WebhookSubscriptions` (
    `Id` BINARY(16) PRIMARY KEY,
    `TenantId` BINARY(16) NOT NULL,
    `Url` TEXT NOT NULL,
    `Secret` TEXT NOT NULL, -- This should be encrypted
    `IsActive` BOOLEAN NOT NULL,
    `CreatedAt` DATETIME(6) NOT NULL,
    INDEX `IX_WebhookSubscriptions_TenantId` (`TenantId`),
    FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- WebhookDeliveryLogs Table
CREATE TABLE IF NOT EXISTS `WebhookDeliveryLogs` (
    `Id` BINARY(16) PRIMARY KEY,
    `SubscriptionId` BINARY(16) NOT NULL,
    `Timestamp` DATETIME(6) NOT NULL,
    `StatusCode` INT NOT NULL,
    `Request` JSON NOT NULL,
    `Response` TEXT NULL,
    `Success` BOOLEAN NOT NULL,
    INDEX `IX_WebhookDeliveryLogs_SubscriptionId` (`SubscriptionId`),
    FOREIGN KEY (`SubscriptionId`) REFERENCES `WebhookSubscriptions`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
--  Dynamic Schema and Extensibility
-- =============================================

CREATE TABLE IF NOT EXISTS `EntitySchemas` (
    `Id` BINARY(16) PRIMARY KEY,
    `TenantId` BINARY(16) NOT NULL,
    `Name` VARCHAR(255) NOT NULL,
    `Version` INT NOT NULL,
    `IsActive` BOOLEAN NOT NULL,
    UNIQUE KEY `UK_EntitySchemas_TenantId_Name_Version` (`TenantId`, `Name`, `Version`),
    FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `FieldDefinitions` (
    `Id` BINARY(16) PRIMARY KEY,
    `SchemaId` BINARY(16) NOT NULL,
    `ParentId` BINARY(16) NULL,
    `Name` VARCHAR(255) NOT NULL,
    `DataType` INT NOT NULL,
    `IsRequired` BOOLEAN NOT NULL,
    `IsArray` BOOLEAN NOT NULL,
    FOREIGN KEY (`SchemaId`) REFERENCES `EntitySchemas`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`ParentId`) REFERENCES `FieldDefinitions`(`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS `FieldValues` (
    `Id` BINARY(16) PRIMARY KEY,
    `EntityId` BINARY(16) NOT NULL,
    `FieldDefinitionId` BINARY(16) NOT NULL,
    `Value` TEXT NULL,
    INDEX `IX_FieldValues_EntityId` (`EntityId`),
    INDEX `IX_FieldValues_FieldDefinitionId` (`FieldDefinitionId`),
    FOREIGN KEY (`FieldDefinitionId`) REFERENCES `FieldDefinitions`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =================================================================
--  End of Schema
-- =================================================================
