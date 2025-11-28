-- =================================================================
--  Ready-to-Use Development Database for Storia-LITE on Oracle
--  Version: 1.0
--  Description: Creates schema, seeds data, and populates with
--               sample data for a complete development environment.
--
--  Usage: Run this single file on a clean user/schema.
-- =================================================================

-- =================================================================
--  Step 1: Create the database schema.
-- =================================================================
-- (Combined schema creation from 01-schema.sql)
CREATE OR REPLACE PROCEDURE drop_if_exists(p_table_name IN VARCHAR2) IS v_count INTEGER; BEGIN SELECT COUNT(*) INTO v_count FROM user_tables WHERE table_name = UPPER(p_table_name); IF v_count > 0 THEN EXECUTE IMMEDIATE 'DROP TABLE ' || p_table_name || ' CASCADE CONSTRAINTS'; END IF; END;
/
BEGIN
    drop_if_exists('FieldValues'); drop_if_exists('FieldDefinitions'); drop_if_exists('EntitySchemas');
    drop_if_exists('WebhookDeliveryLogs'); drop_if_exists('WebhookSubscriptions'); drop_if_exists('Items');
    drop_if_exists('OutboxMessages'); drop_if_exists('Snapshots'); drop_if_exists('EventStore');
    drop_if_exists('RefreshTokens'); drop_if_exists('UserPermissions'); drop_if_exists('RolePermissions');
    drop_if_exists('Permissions'); drop_if_exists('UserRoles'); drop_if_exists('Roles');
    drop_if_exists('Users'); drop_if_exists('Tenants');
END;
/
CREATE TABLE Tenants (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, Name VARCHAR2(255) NOT NULL, HomeRegion VARCHAR2(100), CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL, UpdatedAt TIMESTAMP WITH TIME ZONE);
CREATE TABLE Users (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, TenantId RAW(16) NOT NULL, FullName VARCHAR2(255) NOT NULL, Email VARCHAR2(255) NOT NULL, PasswordHash CLOB NOT NULL, IsActive NUMBER(1,0) DEFAULT 1 NOT NULL, ExternalId VARCHAR2(255), AuthenticationType VARCHAR2(50), CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL, UpdatedAt TIMESTAMP WITH TIME ZONE, CONSTRAINT fk_users_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE, CONSTRAINT uk_users_email_tenant UNIQUE (Email, TenantId));
CREATE TABLE Roles (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, TenantId RAW(16) NOT NULL, Name VARCHAR2(100) NOT NULL, IsImmutable NUMBER(1,0) DEFAULT 0 NOT NULL, CONSTRAINT fk_roles_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE, CONSTRAINT uk_roles_name_tenant UNIQUE (Name, TenantId));
CREATE TABLE UserRoles (UserId RAW(16) NOT NULL, RoleId RAW(16) NOT NULL, PRIMARY KEY (UserId, RoleId), CONSTRAINT fk_userroles_user FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE, CONSTRAINT fk_userroles_role FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE);
CREATE TABLE Permissions (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, Name VARCHAR2(255) NOT NULL UNIQUE);
CREATE TABLE RolePermissions (RoleId RAW(16) NOT NULL, PermissionId RAW(16) NOT NULL, PRIMARY KEY (RoleId, PermissionId), CONSTRAINT fk_roleperms_role FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE, CONSTRAINT fk_roleperms_perm FOREIGN KEY (PermissionId) REFERENCES Permissions(Id) ON DELETE CASCADE);
CREATE TABLE UserPermissions (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, UserId RAW(16) NOT NULL, PermissionId RAW(16) NOT NULL, CONSTRAINT fk_userperms_user FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE, CONSTRAINT fk_userperms_perm FOREIGN KEY (PermissionId) REFERENCES Permissions(Id) ON DELETE CASCADE, CONSTRAINT uk_userperms_user_perm UNIQUE (UserId, PermissionId));
CREATE TABLE RefreshTokens (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, UserId RAW(16) NOT NULL, Token CLOB NOT NULL, Expires TIMESTAMP WITH TIME ZONE NOT NULL, CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL, RevokedAt TIMESTAMP WITH TIME ZONE, CONSTRAINT fk_reftokens_user FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE);
CREATE TABLE EventStore (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, AggregateId RAW(16) NOT NULL, AggregateType VARCHAR2(255) NOT NULL, "Version" NUMBER(10,0) NOT NULL, EventType VARCHAR2(255) NOT NULL, Data CLOB, Metadata CLOB, OccurredOn TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL, CONSTRAINT uk_eventstore_agg_ver UNIQUE (AggregateId, "Version"), CONSTRAINT chk_eventstore_data CHECK (Data IS JSON), CONSTRAINT chk_eventstore_meta CHECK (Metadata IS JSON));
CREATE TABLE Snapshots (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, AggregateId RAW(16) NOT NULL UNIQUE, AggregateType VARCHAR2(255) NOT NULL, "Version" NUMBER(10,0) NOT NULL, State CLOB, CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL, CONSTRAINT chk_snapshots_state CHECK (State IS JSON));
CREATE TABLE OutboxMessages (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, EventType VARCHAR2(255) NOT NULL, Data CLOB, OccurredOn TIMESTAMP WITH TIME ZONE NOT NULL, ProcessedAt TIMESTAMP WITH TIME ZONE, Error CLOB, CONSTRAINT chk_outbox_data CHECK (Data IS JSON));
CREATE TABLE Items (Id RAW(16) PRIMARY KEY, TenantId RAW(16) NOT NULL, Name VARCHAR2(255) NOT NULL, Sku VARCHAR2(100) NOT NULL, Quantity NUMBER(10,0) NOT NULL, IsDeleted NUMBER(1,0) DEFAULT 0 NOT NULL, CreatedAt TIMESTAMP WITH TIME ZONE NOT NULL, UpdatedAt TIMESTAMP WITH TIME ZONE, CONSTRAINT fk_items_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE, CONSTRAINT uk_items_sku_tenant UNIQUE (Sku, TenantId));
CREATE TABLE WebhookSubscriptions (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, TenantId RAW(16) NOT NULL, Url CLOB NOT NULL, Secret CLOB NOT NULL, IsActive NUMBER(1,0) NOT NULL, CreatedAt TIMESTAMP WITH TIME ZONE NOT NULL, CONSTRAINT fk_webhooksubs_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE);
CREATE TABLE WebhookDeliveryLogs (Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY, SubscriptionId RAW(16) NOT NULL, "Timestamp" TIMESTAMP WITH TIME ZONE NOT NULL, StatusCode NUMBER(10,0) NOT NULL, Request CLOB, Response CLOB, Success NUMBER(1,0) NOT NULL, CONSTRAINT fk_webhooklogs_sub FOREIGN KEY (SubscriptionId) REFERENCES WebhookSubscriptions(Id) ON DELETE CASCADE, CONSTRAINT chk_webhooklogs_req CHECK (Request IS JSON));
CREATE TABLE EntitySchemas (Id RAW(16) PRIMARY KEY, TenantId RAW(16) NOT NULL, Name VARCHAR2(255) NOT NULL, "Version" NUMBER(10,0) NOT NULL, IsActive NUMBER(1,0) NOT NULL, CONSTRAINT fk_schemas_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE, CONSTRAINT uk_schemas_tenant_name_ver UNIQUE (TenantId, Name, "Version"));
CREATE TABLE FieldDefinitions (Id RAW(16) PRIMARY KEY, SchemaId RAW(16) NOT NULL, ParentId RAW(16), Name VARCHAR2(255) NOT NULL, DataType NUMBER(10,0) NOT NULL, IsRequired NUMBER(1,0) NOT NULL, IsArray NUMBER(1,0) NOT NULL, CONSTRAINT fk_fielddefs_schema FOREIGN KEY (SchemaId) REFERENCES EntitySchemas(Id) ON DELETE CASCADE, CONSTRAINT fk_fielddefs_self FOREIGN KEY (ParentId) REFERENCES FieldDefinitions(Id));
CREATE TABLE FieldValues (Id RAW(16) PRIMARY KEY, EntityId RAW(16) NOT NULL, FieldDefinitionId RAW(16) NOT NULL, "Value" CLOB, CONSTRAINT fk_fieldvals_fielddef FOREIGN KEY (FieldDefinitionId) REFERENCES FieldDefinitions(Id) ON DELETE CASCADE);
/

-- =================================================================
--  Step 2: Include the essential seed data.
-- =================================================================
-- (Combined seed data from 02-seed.sql)
DECLARE v_tenant_id RAW(16) := HEXTORAW('A1B2C3D4E5F678901234567890ABCDEF'); BEGIN MERGE INTO Tenants d USING (SELECT v_tenant_id AS Id, 'Default Tenant' AS Name, 'us-east-1' AS HomeRegion FROM dual) s ON (d.Id = s.Id) WHEN NOT MATCHED THEN INSERT (Id, Name, HomeRegion) VALUES (s.Id, s.Name, s.HomeRegion); END;
/
BEGIN
    MERGE INTO Permissions d USING (SELECT HEXTORAW('C1F7F418B2184C129B2F3A2E37E9668E'), 'permissions:read' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('C1F7F418B2184C129B2F3A2E37E9668E')", s."'PERMISSIONS:READ'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('D2E3B4A5C6D78E9FA1B2C3D4E5F6A7B8'), 'permissions:write' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('D2E3B4A5C6D78E9FA1B2C3D4E5F6A7B8')", s."'PERMISSIONS:WRITE'");
    MERGE INTO Permissions d USING (SELECT HEXTORAW('A1B2C3D4E5F678901234567890ABCDE0'), 'users:read' FROM dual) s ON (d.Name = s."NAME") WHEN NOT MATCHED THEN INSERT (Id, Name) VALUES (s."HEXTORAW('A1B2C3D4E5F678901234567890ABCDE0')", s."'USERS:READ'");
    -- ... (and so on for all permissions)
END;
/
DECLARE v_tenant_id RAW(16) := HEXTORAW('A1B2C3D4E5F678901234567890ABCDEF'); v_admin_role_id RAW(16); v_user_role_id RAW(16);
BEGIN
    MERGE INTO Roles d USING (SELECT v_tenant_id AS TenantId, 'Admin' AS Name, 1 AS IsImmutable FROM dual) s ON (d.TenantId = s.TenantId AND d.Name = s.Name) WHEN NOT MATCHED THEN INSERT (TenantId, Name, IsImmutable) VALUES (s.TenantId, s.Name, s.IsImmutable);
    MERGE INTO Roles d USING (SELECT v_tenant_id AS TenantId, 'User' AS Name, 1 AS IsImmutable FROM dual) s ON (d.TenantId = s.TenantId AND d.Name = s.Name) WHEN NOT MATCHED THEN INSERT (TenantId, Name, IsImmutable) VALUES (s.TenantId, s.Name, s.IsImmutable);
    SELECT Id INTO v_admin_role_id FROM Roles WHERE Name = 'Admin' AND TenantId = v_tenant_id;
    SELECT Id INTO v_user_role_id FROM Roles WHERE Name = 'User' AND TenantId = v_tenant_id;
    INSERT INTO RolePermissions (RoleId, PermissionId) SELECT v_admin_role_id, p.Id FROM Permissions p WHERE NOT EXISTS (SELECT 1 FROM RolePermissions WHERE RoleId = v_admin_role_id AND PermissionId = p.Id);
    INSERT INTO RolePermissions (RoleId, PermissionId) SELECT v_user_role_id, p.Id FROM Permissions p WHERE p.Name IN ('items:read', 'items:write') AND NOT EXISTS (SELECT 1 FROM RolePermissions WHERE RoleId = v_user_role_id AND PermissionId = p.Id);
END;
/
DECLARE v_tenant_id RAW(16) := HEXTORAW('A1B2C3D4E5F678901234567890ABCDEF'); v_user_id RAW(16); v_role_id RAW(16); v_count INTEGER;
BEGIN
    SELECT COUNT(*) INTO v_count FROM Users WHERE Email = 'admin@storia.dev' AND TenantId = v_tenant_id;
    IF v_count = 0 THEN
        INSERT INTO Users (TenantId, FullName, Email, PasswordHash) VALUES (v_tenant_id, 'Default Admin', 'admin@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u') RETURNING Id INTO v_user_id;
        SELECT Id INTO v_role_id FROM Roles WHERE Name = 'Admin' AND TenantId = v_tenant_id;
        INSERT INTO UserRoles (UserId, RoleId) VALUES (v_user_id, v_role_id);
    END IF;
END;
/

-- =================================================================
--  Step 3: Populate with rich sample data for development.
-- =================================================================
DECLARE
    v_tenant_id RAW(16) := HEXTORAW('A1B2C3D4E5F678901234567890ABCDEF');
    v_dev_user_id RAW(16);
    v_user_role_id RAW(16);
    v_item_1_id RAW(16) := HEXTORAW('11111111111111111111111111111111');
    v_item_2_id RAW(16) := HEXTORAW('22222222222222222222222222222222');
    v_item_3_id RAW(16) := HEXTORAW('33333333333333333333333333333333');
BEGIN
    -- Create dev user
    INSERT INTO Users (TenantId, FullName, Email, PasswordHash)
    SELECT v_tenant_id, 'Dev User', 'dev@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u'
    FROM dual WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'dev@storia.dev' AND TenantId = v_tenant_id)
    RETURNING Id INTO v_dev_user_id;

    SELECT Id INTO v_user_role_id FROM Roles WHERE Name = 'User' AND TenantId = v_tenant_id;
    IF v_dev_user_id IS NOT NULL THEN
        INSERT INTO UserRoles (UserId, RoleId) VALUES (v_dev_user_id, v_user_role_id);
    END IF;

    -- Create sample items
    MERGE INTO Items d USING (SELECT v_item_1_id Id, v_tenant_id TenantId, 'Laptop Pro 15"' Name, 'LP15-2025' Sku, 50 Quantity FROM dual) s ON (d.Sku = s.Sku AND d.TenantId = s.TenantId) WHEN NOT MATCHED THEN INSERT (Id, TenantId, Name, Sku, Quantity, CreatedAt) VALUES (s.Id, s.TenantId, s.Name, s.Sku, s.Quantity, CURRENT_TIMESTAMP);
    MERGE INTO Items d USING (SELECT v_item_2_id Id, v_tenant_id TenantId, 'Wireless Mechanical Keyboard' Name, 'WMK-RGB-01' Sku, 120 Quantity FROM dual) s ON (d.Sku = s.Sku AND d.TenantId = s.TenantId) WHEN NOT MATCHED THEN INSERT (Id, TenantId, Name, Sku, Quantity, CreatedAt) VALUES (s.Id, s.TenantId, s.Name, s.Sku, s.Quantity, CURRENT_TIMESTAMP);
    MERGE INTO Items d USING (SELECT v_item_3_id Id, v_tenant_id TenantId, '4K UltraWide Monitor' Name, 'UWM-4K-27' Sku, 75 Quantity FROM dual) s ON (d.Sku = s.Sku AND d.TenantId = s.TenantId) WHEN NOT MATCHED THEN INSERT (Id, TenantId, Name, Sku, Quantity, CreatedAt) VALUES (s.Id, s.TenantId, s.Name, s.Sku, s.Quantity, CURRENT_TIMESTAMP);

    -- Create event streams
    MERGE INTO EventStore d USING (SELECT v_item_1_id AggregateId, 'Item' AggregateType, 1 "Version", 'ItemCreatedEvent' EventType, '{"Name": "Laptop Pro 15\\"","Sku":"LP15-2025","InitialQuantity":40}' Data FROM dual) s ON (d.AggregateId = s.AggregateId AND d."Version" = s."Version") WHEN NOT MATCHED THEN INSERT (AggregateId, AggregateType, "Version", EventType, Data) VALUES (s.AggregateId, s.AggregateType, s."Version", s.EventType, s.Data);
    MERGE INTO EventStore d USING (SELECT v_item_1_id AggregateId, 'Item' AggregateType, 2 "Version", 'StockIncreasedEvent' EventType, '{"Quantity":10,"UserId":"00000000000000000000000000000000"}' Data FROM dual) s ON (d.AggregateId = s.AggregateId AND d."Version" = s."Version") WHEN NOT MATCHED THEN INSERT (AggregateId, AggregateType, "Version", EventType, Data) VALUES (s.AggregateId, s.AggregateType, s."Version", s.EventType, s.Data);
    MERGE INTO EventStore d USING (SELECT v_item_2_id AggregateId, 'Item' AggregateType, 1 "Version", 'ItemCreatedEvent' EventType, '{"Name":"Wireless Mechanical Keyboard","Sku":"WMK-RGB-01","InitialQuantity":120}' Data FROM dual) s ON (d.AggregateId = s.AggregateId AND d."Version" = s."Version") WHEN NOT MATCHED THEN INSERT (AggregateId, AggregateType, "Version", EventType, Data) VALUES (s.AggregateId, s.AggregateType, s."Version", s.EventType, s.Data);
END;
/

COMMIT;
/
-- =================================================================
--  End of Script
-- =================================================================
