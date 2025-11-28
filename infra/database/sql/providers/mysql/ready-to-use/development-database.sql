-- =================================================================
--  Ready-to-Use Development Database for Storia-LITE on MySQL
--  Version: 1.0
--  Description: This script creates the entire schema, seeds it
--               with essential data, and populates it with rich
--               sample data for development purposes.
--
--  Usage: Run this single file on a clean database.
-- =================================================================

-- =================================================================
--  Step 1: Create the database schema.
-- =================================================================
CREATE TABLE IF NOT EXISTS `Tenants` (`Id` BINARY(16) PRIMARY KEY, `Name` VARCHAR(255) NOT NULL, `HomeRegion` VARCHAR(100) NULL, `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6), `UpdatedAt` DATETIME(6) NULL) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `Users` (`Id` BINARY(16) PRIMARY KEY, `TenantId` BINARY(16) NOT NULL, `FullName` VARCHAR(255) NOT NULL, `Email` VARCHAR(255) NOT NULL, `PasswordHash` TEXT NOT NULL, `IsActive` BOOLEAN NOT NULL DEFAULT TRUE, `ExternalId` VARCHAR(255) NULL, `AuthenticationType` VARCHAR(50) NULL, `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6), `UpdatedAt` DATETIME(6) NULL, UNIQUE KEY (`Email`, `TenantId`), INDEX (`TenantId`), FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `Roles` (`Id` BINARY(16) PRIMARY KEY, `TenantId` BINARY(16) NOT NULL, `Name` VARCHAR(100) NOT NULL, `IsImmutable` BOOLEAN NOT NULL DEFAULT FALSE, UNIQUE KEY (`Name`, `TenantId`), INDEX (`TenantId`), FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `UserRoles` (`UserId` BINARY(16) NOT NULL, `RoleId` BINARY(16) NOT NULL, PRIMARY KEY (`UserId`, `RoleId`), FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE, FOREIGN KEY (`RoleId`) REFERENCES `Roles`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `Permissions` (`Id` BINARY(16) PRIMARY KEY, `Name` VARCHAR(255) NOT NULL UNIQUE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `RolePermissions` (`RoleId` BINARY(16) NOT NULL, `PermissionId` BINARY(16) NOT NULL, PRIMARY KEY (`RoleId`, `PermissionId`), FOREIGN KEY (`RoleId`) REFERENCES `Roles`(`Id`) ON DELETE CASCADE, FOREIGN KEY (`PermissionId`) REFERENCES `Permissions`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `UserPermissions` (`Id` BINARY(16) PRIMARY KEY, `UserId` BINARY(16) NOT NULL, `PermissionId` BINARY(16) NOT NULL, UNIQUE KEY (`UserId`, `PermissionId`), FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE, FOREIGN KEY (`PermissionId`) REFERENCES `Permissions`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `RefreshTokens` (`Id` BINARY(16) PRIMARY KEY, `UserId` BINARY(16) NOT NULL, `Token` TEXT NOT NULL, `Expires` DATETIME(6) NOT NULL, `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6), `RevokedAt` DATETIME(6) NULL, FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `EventStore` (`Id` BINARY(16) PRIMARY KEY, `AggregateId` BINARY(16) NOT NULL, `AggregateType` VARCHAR(255) NOT NULL, `Version` INT NOT NULL, `EventType` VARCHAR(255) NOT NULL, `Data` JSON NOT NULL, `Metadata` JSON NULL, `OccurredOn` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6), UNIQUE KEY (`AggregateId`, `Version`), INDEX (`AggregateId`)) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `Snapshots` (`Id` BINARY(16) PRIMARY KEY, `AggregateId` BINARY(16) NOT NULL UNIQUE, `AggregateType` VARCHAR(255) NOT NULL, `Version` INT NOT NULL, `State` JSON NOT NULL, `CreatedAt` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `OutboxMessages` (`Id` BINARY(16) PRIMARY KEY, `EventType` VARCHAR(255) NOT NULL, `Data` JSON NOT NULL, `OccurredOn` DATETIME(6) NOT NULL, `ProcessedAt` DATETIME(6) NULL, `Error` TEXT NULL) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `Items` (`Id` BINARY(16) PRIMARY KEY, `TenantId` BINARY(16) NOT NULL, `Name` VARCHAR(255) NOT NULL, `Sku` VARCHAR(100) NOT NULL, `Quantity` INT NOT NULL, `IsDeleted` BOOLEAN NOT NULL DEFAULT FALSE, `CreatedAt` DATETIME(6) NOT NULL, `UpdatedAt` DATETIME(6) NULL, UNIQUE KEY (`Sku`, `TenantId`), INDEX (`TenantId`), FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `WebhookSubscriptions` (`Id` BINARY(16) PRIMARY KEY, `TenantId` BINARY(16) NOT NULL, `Url` TEXT NOT NULL, `Secret` TEXT NOT NULL, `IsActive` BOOLEAN NOT NULL, `CreatedAt` DATETIME(6) NOT NULL, FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `WebhookDeliveryLogs` (`Id` BINARY(16) PRIMARY KEY, `SubscriptionId` BINARY(16) NOT NULL, `Timestamp` DATETIME(6) NOT NULL, `StatusCode` INT NOT NULL, `Request` JSON NOT NULL, `Response` TEXT NULL, `Success` BOOLEAN NOT NULL, FOREIGN KEY (`SubscriptionId`) REFERENCES `WebhookSubscriptions`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `EntitySchemas` (`Id` BINARY(16) PRIMARY KEY, `TenantId` BINARY(16) NOT NULL, `Name` VARCHAR(255) NOT NULL, `Version` INT NOT NULL, `IsActive` BOOLEAN NOT NULL, UNIQUE KEY (`TenantId`, `Name`, `Version`), FOREIGN KEY (`TenantId`) REFERENCES `Tenants`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `FieldDefinitions` (`Id` BINARY(16) PRIMARY KEY, `SchemaId` BINARY(16) NOT NULL, `ParentId` BINARY(16) NULL, `Name` VARCHAR(255) NOT NULL, `DataType` INT NOT NULL, `IsRequired` BOOLEAN NOT NULL, `IsArray` BOOLEAN NOT NULL, FOREIGN KEY (`SchemaId`) REFERENCES `EntitySchemas`(`Id`) ON DELETE CASCADE, FOREIGN KEY (`ParentId`) REFERENCES `FieldDefinitions`(`Id`)) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS `FieldValues` (`Id` BINARY(16) PRIMARY KEY, `EntityId` BINARY(16) NOT NULL, `FieldDefinitionId` BINARY(16) NOT NULL, `Value` TEXT NULL, FOREIGN KEY (`FieldDefinitionId`) REFERENCES `FieldDefinitions`(`Id`) ON DELETE CASCADE) ENGINE=InnoDB;

-- =================================================================
--  Step 2: Include the essential seed data.
-- =================================================================
SET @default_tenant_id = UUID_TO_BIN('a1b2c3d4-e5f6-7890-1234-567890abcdef');
INSERT IGNORE INTO `Tenants` (`Id`, `Name`, `HomeRegion`) VALUES (@default_tenant_id, 'Default Tenant', 'us-east-1');
INSERT IGNORE INTO `Permissions` (`Id`, `Name`) VALUES (UUID_TO_BIN('c1f7f418-b218-4c12-9b2f-3a2e37e9668e'), 'permissions:read'), (UUID_TO_BIN('d2e3b4a5-c6d7-8e9f-a1b2-c3d4e5f6a7b8'), 'permissions:write'), (UUID_TO_BIN('a1b2c3d4-e5f6-7890-1234-567890abcde0'), 'users:read'), (UUID_TO_BIN('b2c3d4e5-f6a7-8901-2345-67890abcdef1'), 'users:write'), (UUID_TO_BIN('c3d4e5f6-a7b8-9012-3456-7890abcdef12'), 'users:delete'), (UUID_TO_BIN('d4e5f6a7-b8c9-0123-4567-890abcdef123'), 'roles:read'), (UUID_TO_BIN('e5f6a7b8-c9d0-1234-5678-90abcdef1234'), 'roles:write'), (UUID_TO_BIN('f6a7b8c9-d0e1-2345-6789-0abcdef12345'), 'items:read'), (UUID_TO_BIN('a7b8c9d0-e1f2-3456-7890-bcdef1234567'), 'items:write'), (UUID_TO_BIN('b8c9d0e1-f2a3-4567-8901-cdef12345678'), 'items:delete'), (UUID_TO_BIN('c9d0e1f2-a3b4-5678-9012-def123456789'), 'webhooks:manage'), (UUID_TO_BIN('d0e1f2a3-b4c5-6789-0123-ef1234567890'), 'audit:read'), (UUID_TO_BIN('e1f2a3b4-c5d6-7890-1234-f12345678901'), 'schemas:manage');

SET @admin_role_id = UUID_TO_BIN(UUID()); SET @user_role_id = UUID_TO_BIN(UUID());
INSERT IGNORE INTO `Roles` (`Id`, `TenantId`, `Name`, `IsImmutable`) VALUES (@admin_role_id, @default_tenant_id, 'Admin', TRUE), (@user_role_id, @default_tenant_id, 'User', TRUE);
SELECT Id INTO @admin_role_id FROM `Roles` WHERE `Name` = 'Admin'; SELECT Id INTO @user_role_id FROM `Roles` WHERE `Name` = 'User';
INSERT IGNORE INTO `RolePermissions` (`RoleId`, `PermissionId`) SELECT @admin_role_id, `Id` FROM `Permissions`;
INSERT IGNORE INTO `RolePermissions` (`RoleId`, `PermissionId`) SELECT @user_role_id, p.`Id` FROM `Permissions` p WHERE p.`Name` IN ('items:read', 'items:write');

SET @admin_user_id = UUID_TO_BIN(UUID());
INSERT IGNORE INTO `Users` (`Id`, `TenantId`, `FullName`, `Email`, `PasswordHash`) VALUES (@admin_user_id, @default_tenant_id, 'Default Admin', 'admin@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u');
SELECT Id INTO @admin_user_id FROM `Users` WHERE `Email` = 'admin@storia.dev';
IF @admin_user_id IS NOT NULL AND @admin_role_id IS NOT NULL THEN INSERT IGNORE INTO `UserRoles` (`UserId`, `RoleId`) VALUES (@admin_user_id, @admin_role_id); END IF;

-- =================================================================
--  Step 3: Populate with rich sample data for development.
-- =================================================================
SET @dev_user_id = UUID_TO_BIN(UUID());
INSERT IGNORE INTO `Users` (`Id`, `TenantId`, `FullName`, `Email`, `PasswordHash`) VALUES (@dev_user_id, @default_tenant_id, 'Dev User', 'dev@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u');
IF @dev_user_id IS NOT NULL AND @user_role_id IS NOT NULL THEN INSERT IGNORE INTO `UserRoles` (`UserId`, `RoleId`) VALUES (@dev_user_id, @user_role_id); END IF;

SET @item_1_id = UUID_TO_BIN('11111111-1111-1111-1111-111111111111');
SET @item_2_id = UUID_TO_BIN('22222222-2222-2222-2222-222222222222');
SET @item_3_id = UUID_TO_BIN('33333333-3333-3333-3333-333333333333');
INSERT IGNORE INTO `Items` (`Id`, `TenantId`, `Name`, `Sku`, `Quantity`, `CreatedAt`) VALUES (@item_1_id, @default_tenant_id, 'Laptop Pro 15"', 'LP15-2025', 50, NOW(6)), (@item_2_id, @default_tenant_id, 'Wireless Mechanical Keyboard', 'WMK-RGB-01', 120, NOW(6)), (@item_3_id, @default_tenant_id, '4K UltraWide Monitor', 'UWM-4K-27', 75, NOW(6));

INSERT IGNORE INTO `EventStore` (`Id`, `AggregateId`, `AggregateType`, `Version`, `EventType`, `Data`) VALUES (UUID_TO_BIN(UUID()), @item_1_id, 'Item', 1, 'ItemCreatedEvent', '{"Name": "Laptop Pro 15\\"","Sku":"LP15-2025","InitialQuantity":40}'), (UUID_TO_BIN(UUID()), @item_1_id, 'Item', 2, 'StockIncreasedEvent', '{"Quantity":10,"UserId":"00000000-0000-0000-0000-000000000000"}'), (UUID_TO_BIN(UUID()), @item_2_id, 'Item', 1, 'ItemCreatedEvent', '{"Name":"Wireless Mechanical Keyboard","Sku":"WMK-RGB-01","InitialQuantity":120}'), (UUID_TO_BIN(UUID()), @item_3_id, 'Item', 1, 'ItemCreatedEvent', '{"Name":"4K UltraWide Monitor","Sku":"UWM-4K-27","InitialQuantity":100}'), (UUID_TO_BIN(UUID()), @item_3_id, 'Item', 2, 'StockDecreasedEvent', '{"Quantity":25,"UserId":"00000000-0000-0000-0000-000000000000"}');

INSERT IGNORE INTO `WebhookSubscriptions` (`Id`, `TenantId`, `Url`, `Secret`, `IsActive`, `CreatedAt`) VALUES (UUID_TO_BIN(UUID()), @default_tenant_id, 'https://webhook.site/sample-endpoint', 'super-secret-key-123', true, NOW(6));

-- =================================================================
--  End of Script
-- =================================================================
