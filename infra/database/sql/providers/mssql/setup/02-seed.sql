-- =================================================================
--  Seed Data for Storia-LITE on MS SQL Server
--  Version: 1.0
--  Description: This script populates the database with essential
--               data for the application to function correctly.
-- =================================================================

USE [Storia-LITE];
GO

-- =============================================
--  Default Tenant
-- =============================================
-- Create a default tenant for single-tenant deployments or as the first tenant.
DECLARE @default_tenant_id UNIQUEIDENTIFIER = 'a1b2c3d4-e5f6-7890-1234-567890abcdef';

IF NOT EXISTS (SELECT 1 FROM [Tenants] WHERE [Id] = @default_tenant_id)
BEGIN
    INSERT INTO [Tenants] ([Id], [Name], [HomeRegion])
    VALUES (@default_tenant_id, 'Default Tenant', 'us-east-1');
END;
GO


-- =============================================
--  System Permissions
-- =============================================
-- These permissions correspond to actions within the system.
MERGE INTO [Permissions] AS Target
USING (VALUES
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
) AS Source ([Id], [Name])
ON Target.[Name] = Source.[Name]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Id], [Name])
    VALUES (Source.[Id], Source.[Name]);
GO


-- =============================================
--  System Roles and Role-Permission Mappings
-- =============================================
BEGIN TRANSACTION;

DECLARE @default_tenant_id UNIQUEIDENTIFIER = 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
DECLARE @admin_role_id UNIQUEIDENTIFIER;
DECLARE @user_role_id UNIQUEIDENTIFIER;

-- Create "Admin" role
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Name] = 'Admin' AND [TenantId] = @default_tenant_id)
BEGIN
    INSERT INTO [Roles] ([TenantId], [Name], [IsImmutable]) VALUES (@default_tenant_id, 'Admin', 1);
END;

-- Create "User" role
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Name] = 'User' AND [TenantId] = @default_tenant_id)
BEGIN
    INSERT INTO [Roles] ([TenantId], [Name], [IsImmutable]) VALUES (@default_tenant_id, 'User', 1);
END;

-- Assign ALL permissions to the "Admin" role
SELECT @admin_role_id = [Id] FROM [Roles] WHERE [Name] = 'Admin' AND [TenantId] = @default_tenant_id;
IF @admin_role_id IS NOT NULL
BEGIN
    INSERT INTO [RolePermissions] ([RoleId], [PermissionId])
    SELECT @admin_role_id, [Id] FROM [Permissions] p
    WHERE NOT EXISTS (
        SELECT 1 FROM [RolePermissions] rp WHERE rp.[RoleId] = @admin_role_id AND rp.[PermissionId] = p.[Id]
    );
END;

-- Assign basic permissions to the "User" role
SELECT @user_role_id = [Id] FROM [Roles] WHERE [Name] = 'User' AND [TenantId] = @default_tenant_id;
IF @user_role_id IS NOT NULL
BEGIN
    INSERT INTO [RolePermissions] ([RoleId], [PermissionId])
    SELECT @user_role_id, p.[Id] FROM [Permissions] p
    WHERE p.[Name] IN ('items:read', 'items:write')
    AND NOT EXISTS (
        SELECT 1 FROM [RolePermissions] rp WHERE rp.[RoleId] = @user_role_id AND rp.[PermissionId] = p.[Id]
    );
END;

COMMIT TRANSACTION;
GO

-- =============================================
--  Default Admin User
-- =============================================
BEGIN TRANSACTION;

DECLARE @default_tenant_id UNIQUEIDENTIFIER = 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
DECLARE @admin_user_id UNIQUEIDENTIFIER;
DECLARE @admin_role_id UNIQUEIDENTIFIER;

IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Email] = 'admin@storia.dev' AND [TenantId] = @default_tenant_id)
BEGIN
    INSERT INTO [Users] ([TenantId], [FullName], [Email], [PasswordHash])
    VALUES (@default_tenant_id, 'Default Admin', 'admin@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u');

    SELECT @admin_user_id = [Id] FROM [Users] WHERE [Email] = 'admin@storia.dev' AND [TenantId] = @default_tenant_id;
    SELECT @admin_role_id = [Id] FROM [Roles] WHERE [Name] = 'Admin' AND [TenantId] = @default_tenant_id;

    IF @admin_user_id IS NOT NULL AND @admin_role_id IS NOT NULL
    BEGIN
        INSERT INTO [UserRoles] ([UserId], [RoleId])
        VALUES (@admin_user_id, @admin_role_id);
    END;
END;

COMMIT TRANSACTION;
GO


-- =================================================================
--  End of Seed Data
-- =================================================================
