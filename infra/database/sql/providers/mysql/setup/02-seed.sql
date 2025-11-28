-- =================================================================
--  Seed Data for Storia-LITE on MySQL
--  Version: 1.0
--  Description: This script populates the database with essential
--               data for the application to function correctly.
-- =================================================================

-- =============================================
--  Default Tenant
-- =============================================
SET @default_tenant_id = UUID_TO_BIN('a1b2c3d4-e5f6-7890-1234-567890abcdef');

INSERT IGNORE INTO `Tenants` (`Id`, `Name`, `HomeRegion`)
VALUES (@default_tenant_id, 'Default Tenant', 'us-east-1');


-- =============================================
--  System Permissions
-- =============================================
INSERT IGNORE INTO `Permissions` (`Id`, `Name`) VALUES
    (UUID_TO_BIN('c1f7f418-b218-4c12-9b2f-3a2e37e9668e'), 'permissions:read'),
    (UUID_TO_BIN('d2e3b4a5-c6d7-8e9f-a1b2-c3d4e5f6a7b8'), 'permissions:write'),
    (UUID_TO_BIN('a1b2c3d4-e5f6-7890-1234-567890abcde0'), 'users:read'),
    (UUID_TO_BIN('b2c3d4e5-f6a7-8901-2345-67890abcdef1'), 'users:write'),
    (UUID_TO_BIN('c3d4e5f6-a7b8-9012-3456-7890abcdef12'), 'users:delete'),
    (UUID_TO_BIN('d4e5f6a7-b8c9-0123-4567-890abcdef123'), 'roles:read'),
    (UUID_TO_BIN('e5f6a7b8-c9d0-1234-5678-90abcdef1234'), 'roles:write'),
    (UUID_TO_BIN('f6a7b8c9-d0e1-2345-6789-0abcdef12345'), 'items:read'),
    (UUID_TO_BIN('a7b8c9d0-e1f2-3456-7890-bcdef1234567'), 'items:write'),
    (UUID_TO_BIN('b8c9d0e1-f2a3-4567-8901-cdef12345678'), 'items:delete'),
    (UUID_TO_BIN('c9d0e1f2-a3b4-5678-9012-def123456789'), 'webhooks:manage'),
    (UUID_TO_BIN('d0e1f2a3-b4c5-6789-0123-ef1234567890'), 'audit:read'),
    (UUID_TO_BIN('e1f2a3b4-c5d6-7890-1234-f12345678901'), 'schemas:manage');


-- =============================================
--  System Roles and Role-Permission Mappings
-- =============================================
SET @default_tenant_id = UUID_TO_BIN('a1b2c3d4-e5f6-7890-1234-567890abcdef');
SET @admin_role_id = UUID_TO_BIN(UUID());
SET @user_role_id = UUID_TO_BIN(UUID());

-- Create "Admin" and "User" roles
INSERT IGNORE INTO `Roles` (`Id`, `TenantId`, `Name`, `IsImmutable`) VALUES
    (@admin_role_id, @default_tenant_id, 'Admin', TRUE),
    (@user_role_id, @default_tenant_id, 'User', TRUE);

-- Get the actual IDs in case they already existed
SELECT Id INTO @admin_role_id FROM `Roles` WHERE `Name` = 'Admin' AND `TenantId` = @default_tenant_id;
SELECT Id INTO @user_role_id FROM `Roles` WHERE `Name` = 'User' AND `TenantId` = @default_tenant_id;

-- Assign ALL permissions to the "Admin" role
INSERT IGNORE INTO `RolePermissions` (`RoleId`, `PermissionId`)
SELECT @admin_role_id, `Id` FROM `Permissions`;

-- Assign basic permissions to the "User" role
INSERT IGNORE INTO `RolePermissions` (`RoleId`, `PermissionId`)
SELECT @user_role_id, p.`Id` FROM `Permissions` p WHERE p.`Name` IN ('items:read', 'items:write');


-- =============================================
--  Default Admin User
-- =============================================
SET @default_tenant_id = UUID_TO_BIN('a1b2c3d4-e5f6-7890-1234-567890abcdef');
SET @admin_user_id = UUID_TO_BIN(UUID());

INSERT INTO `Users` (`Id`, `TenantId`, `FullName`, `Email`, `PasswordHash`)
SELECT @admin_user_id, @default_tenant_id, 'Default Admin', 'admin@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u'
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM `Users` WHERE `Email` = 'admin@storia.dev' AND `TenantId` = @default_tenant_id);

-- Assign the "Admin" role to this user
SELECT Id INTO @admin_user_id FROM `Users` WHERE `Email` = 'admin@storia.dev' AND `TenantId` = @default_tenant_id;
SELECT Id INTO @admin_role_id FROM `Roles` WHERE `Name` = 'Admin' AND `TenantId` = @default_tenant_id;

IF @admin_user_id IS NOT NULL AND @admin_role_id IS NOT NULL THEN
    INSERT IGNORE INTO `UserRoles` (`UserId`, `RoleId`)
    VALUES (@admin_user_id, @admin_role_id);
END IF;


-- =================================================================
--  End of Seed Data
-- =================================================================
