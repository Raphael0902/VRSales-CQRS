-- File: 01_create_initial_tables.sql
-- Description: Creates the initial tables for Tenants and Users for MySQL.

-- Tenant table
CREATE TABLE IF NOT EXISTS `Tenants` (
    `Id` CHAR(36) NOT NULL,
    `Name` VARCHAR(255) NOT NULL,
    `IsActive` BIT(1) NOT NULL DEFAULT 1,
    `HomeRegion` VARCHAR(100),
    `Version` INT NOT NULL DEFAULT 1,
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAt` DATETIME(6),
    PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Users table
CREATE TABLE IF NOT EXISTS `Users` (
    `Id` CHAR(36) NOT NULL,
    `TenantId` CHAR(36) NOT NULL,
    `FullName` VARCHAR(255) NOT NULL,
    `Email` VARCHAR(255) NOT NULL,
    `PasswordHash` VARCHAR(512) NOT NULL,
    `IsActive` BIT(1) NOT NULL DEFAULT 1,
    `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAt` DATETIME(6),
    `ExternalId` VARCHAR(255),
    `AuthenticationType` VARCHAR(100),
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UQ_Users_Email_TenantId` (`Email`, `TenantId`),
    KEY `IX_Users_TenantId` (`TenantId`),
    CONSTRAINT `FK_Users_TenantId` FOREIGN KEY (`TenantId`) REFERENCES `Tenants` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
