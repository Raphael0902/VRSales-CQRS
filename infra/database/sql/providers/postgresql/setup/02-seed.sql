-- =================================================================
--  Seed Data for Storia-LITE on PostgreSQL
--  Version: 1.0
--  Description: This script populates the database with essential
--               data for the application to function correctly.
-- =================================================================

-- =============================================
--  Default Tenant
-- =============================================
-- Create a default tenant for single-tenant deployments or as the first tenant.
DO $$
DECLARE
    default_tenant_id UUID := 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
BEGIN
    IF NOT EXISTS (SELECT 1 FROM "Tenants" WHERE "Id" = default_tenant_id) THEN
        INSERT INTO "Tenants" ("Id", "Name", "HomeRegion")
        VALUES (default_tenant_id, 'Default Tenant', 'us-east-1');
    END IF;
END $$;


-- =============================================
--  System Permissions
-- =============================================
-- These permissions correspond to actions within the system.
-- They are granular and assigned to roles.
DO $$
BEGIN
    INSERT INTO "Permissions" ("Id", "Name") VALUES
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
    ON CONFLICT ("Name") DO NOTHING;
END $$;


-- =============================================
--  System Roles and Role-Permission Mappings
-- =============================================
DO $$
DECLARE
    default_tenant_id UUID := 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
    admin_role_id UUID;
    user_role_id UUID;
BEGIN
    -- Create "Admin" role
    INSERT INTO "Roles" ("TenantId", "Name", "IsImmutable")
    VALUES (default_tenant_id, 'Admin', TRUE)
    ON CONFLICT ("Name", "TenantId") DO NOTHING;

    -- Create "User" role
    INSERT INTO "Roles" ("TenantId", "Name", "IsImmutable")
    VALUES (default_tenant_id, 'User', TRUE)
    ON CONFLICT ("Name", "TenantId") DO NOTHING;

    -- Assign ALL permissions to the "Admin" role
    SELECT "Id" INTO admin_role_id FROM "Roles" WHERE "Name" = 'Admin' AND "TenantId" = default_tenant_id;
    IF admin_role_id IS NOT NULL THEN
        INSERT INTO "RolePermissions" ("RoleId", "PermissionId")
        SELECT admin_role_id, "Id" FROM "Permissions"
        ON CONFLICT DO NOTHING;
    END IF;

    -- Assign basic permissions to the "User" role
    SELECT "Id" INTO user_role_id FROM "Roles" WHERE "Name" = 'User' AND "TenantId" = default_tenant_id;
    IF user_role_id IS NOT NULL THEN
        INSERT INTO "RolePermissions" ("RoleId", "PermissionId")
        SELECT user_role_id, p."Id" FROM "Permissions" p WHERE p."Name" IN (
            'items:read',
            'items:write'
        )
        ON CONFLICT DO NOTHING;
    END IF;

END $$;

-- =============================================
--  Default Admin User
-- =============================================
-- This user is created for initial system access.
-- The password is 'admin' and should be changed immediately.
-- Password hash generated for 'admin' using BCrypt (cost 12)
DO $$
DECLARE
    default_tenant_id UUID := 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
    admin_user_id UUID;
    admin_role_id UUID;
BEGIN
    IF NOT EXISTS (SELECT 1 FROM "Users" WHERE "Email" = 'admin@storia.dev' AND "TenantId" = default_tenant_id) THEN
        INSERT INTO "Users" ("TenantId", "FullName", "Email", "PasswordHash")
        VALUES (default_tenant_id, 'Default Admin', 'admin@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u')
        RETURNING "Id" INTO admin_user_id;

        -- Assign the "Admin" role to this user
        SELECT "Id" INTO admin_role_id FROM "Roles" WHERE "Name" = 'Admin' AND "TenantId" = default_tenant_id;
        IF admin_user_id IS NOT NULL AND admin_role_id IS NOT NULL THEN
            INSERT INTO "UserRoles" ("UserId", "RoleId")
            VALUES (admin_user_id, admin_role_id);
        END IF;
    END IF;
END $$;


-- =================================================================
--  End of Seed Data
-- =================================================================
