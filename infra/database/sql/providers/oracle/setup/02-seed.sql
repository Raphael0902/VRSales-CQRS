-- =================================================================
--  Seed Data for Storia-LITE on Oracle
--  Version: 1.0
--  Description: This script populates the database with essential data.
-- =================================================================

-- =============================================
--  Default Tenant
-- =============================================
DECLARE
    v_tenant_id RAW(16) := HEXTORAW('A1B2C3D4E5F678901234567890ABCDEF');
BEGIN
    MERGE INTO Tenants d
    USING (SELECT v_tenant_id AS Id, 'Default Tenant' AS Name, 'us-east-1' AS HomeRegion FROM dual) s
    ON (d.Id = s.Id)
    WHEN NOT MATCHED THEN
        INSERT (Id, Name, HomeRegion)
        VALUES (s.Id, s.Name, s.HomeRegion);
END;
/


-- =============================================
--  System Permissions
-- =============================================
BEGIN
    MERGE INTO Permissions d USING (SELECT HEXTORAW('C1F7F418B2184C129B2F3A2E37E9668E'), 'permissions:read' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('C1F7F418B2184C129B2F3A2E37E9668E')", s."'PERMISSIONS:READ'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('D2E3B4A5C6D78E9FA1B2C3D4E5F6A7B8'), 'permissions:write' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('D2E3B4A5C6D78E9FA1B2C3D4E5F6A7B8')", s."'PERMISSIONS:WRITE'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('A1B2C3D4E5F678901234567890ABCDE0'), 'users:read' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('A1B2C3D4E5F678901234567890ABCDE0')", s."'USERS:READ'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('B2C3D4E5F6A78901234567890ABCDEF1'), 'users:write' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('B2C3D4E5F6A78901234567890ABCDEF1')", s."'USERS:WRITE'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('C3D4E5F6A7B8901234567890ABCDEF12'), 'users:delete' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('C3D4E5F6A7B8901234567890ABCDEF12')", s."'USERS:DELETE'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('D4E5F6A7B8C901234567890ABCDEF123'), 'roles:read' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('D4E5F6A7B8C901234567890ABCDEF123')", s."'ROLES:READ'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('E5F6A7B8C9D01234567890ABCDEF1234'), 'roles:write' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('E5F6A7B8C9D01234567890ABCDEF1234')", s."'ROLES:WRITE'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('F6A7B8C9D0E1234567890ABCDEF12345'), 'items:read' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('F6A7B8C9D0E1234567890ABCDEF12345')", s."'ITEMS:READ'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('A7B8C9D0E1F234567890BCDEF1234567'), 'items:write' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('A7B8C9D0E1F234567890BCDEF1234567')", s."'ITEMS:WRITE'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('B8C9D0E1F2A345678901CDEF12345678'), 'items:delete' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('B8C9D0E1F2A345678901CDEF12345678')", s."'ITEMS:DELETE'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('C9D0E1F2A3B456789012DEF123456789'), 'webhooks:manage' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('C9D0E1F2A3B456789012DEF123456789')", s."'WEBHOOKS:MANAGE'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('D0E1F2A3B4C567890123EF1234567890'), 'audit:read' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('D0E1F2A3B4C567890123EF1234567890')", s."'AUDIT:READ'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('E1F2A3B4C5D678901234F12345678901'), 'schemas:manage' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('E1F2A3B4C5D678901234F12345678901')", s."'SCHEMAS:MANAGE'");
END;
/

-- =============================================
--  System Roles and Role-Permission Mappings
-- =============================================
DECLARE
    v_tenant_id RAW(16) := HEXTORAW('A1B2C3D4E5F678901234567890ABCDEF');
    v_admin_role_id RAW(16);
    v_user_role_id RAW(16);
BEGIN
    -- Create "Admin" and "User" roles
    MERGE INTO Roles d USING (SELECT v_tenant_id AS TenantId, 'Admin' AS Name, 1 AS IsImmutable FROM dual) s ON (d.TenantId = s.TenantId AND d.Name = s.Name) WHEN NOT MATCHED THEN INSERT (TenantId, Name, IsImmutable) VALUES (s.TenantId, s.Name, s.IsImmutable);
    MERGE INTO Roles d USING (SELECT v_tenant_id AS TenantId, 'User' AS Name, 1 AS IsImmutable FROM dual) s ON (d.TenantId = s.TenantId AND d.Name = s.Name) WHEN NOT MATCHED THEN INSERT (TenantId, Name, IsImmutable) VALUES (s.TenantId, s.Name, s.IsImmutable);

    SELECT Id INTO v_admin_role_id FROM Roles WHERE Name = 'Admin' AND TenantId = v_tenant_id;
    SELECT Id INTO v_user_role_id FROM Roles WHERE Name = 'User' AND TenantId = v_tenant_id;

    -- Assign ALL permissions to "Admin"
    INSERT INTO RolePermissions (RoleId, PermissionId)
    SELECT v_admin_role_id, p.Id FROM Permissions p
    WHERE NOT EXISTS (SELECT 1 FROM RolePermissions WHERE RoleId = v_admin_role_id AND PermissionId = p.Id);

    -- Assign basic permissions to "User"
    INSERT INTO RolePermissions (RoleId, PermissionId)
    SELECT v_user_role_id, p.Id FROM Permissions p
    WHERE p.Name IN ('items:read', 'items:write')
    AND NOT EXISTS (SELECT 1 FROM RolePermissions WHERE RoleId = v_user_role_id AND PermissionId = p.Id);
END;
/

-- =============================================
--  Default Admin User
-- =============================================
DECLARE
    v_tenant_id RAW(16) := HEXTORAW('A1B2C3D4E5F678901234567890ABCDEF');
    v_user_id RAW(16);
    v_role_id RAW(16);
    v_count INTEGER;
BEGIN
    SELECT COUNT(*) INTO v_count FROM Users WHERE Email = 'admin@storia.dev' AND TenantId = v_tenant_id;
    IF v_count = 0 THEN
        INSERT INTO Users (TenantId, FullName, Email, PasswordHash)
        VALUES (v_tenant_id, 'Default Admin', 'admin@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u')
        RETURNING Id INTO v_user_id;

        SELECT Id INTO v_role_id FROM Roles WHERE Name = 'Admin' AND TenantId = v_tenant_id;

        INSERT INTO UserRoles (UserId, RoleId) VALUES (v_user_id, v_role_id);
    END IF;
END;
/

COMMIT;
/
-- =================================================================
--  End of Seed Data
-- =================================================================
