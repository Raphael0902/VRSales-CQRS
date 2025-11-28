-- =================================================================
--  Schema for Storia-LITE on Oracle
--  Version: 1.0
--  Description: This script creates the complete database schema for Oracle.
-- =================================================================

-- =============================================
--  Helper procedure to drop tables if they exist
-- =============================================
CREATE OR REPLACE PROCEDURE drop_if_exists(p_table_name IN VARCHAR2)
IS
    v_count INTEGER;
BEGIN
    SELECT COUNT(*) INTO v_count FROM user_tables WHERE table_name = UPPER(p_table_name);
    IF v_count > 0 THEN
        EXECUTE IMMEDIATE 'DROP TABLE ' || p_table_name || ' CASCADE CONSTRAINTS';
    END IF;
END;
/

-- =============================================
--  Dropping tables in reverse order of creation
-- =============================================
BEGIN
    drop_if_exists('FieldValues');
    drop_if_exists('FieldDefinitions');
    drop_if_exists('EntitySchemas');
    drop_if_exists('WebhookDeliveryLogs');
    drop_if_exists('WebhookSubscriptions');
    drop_if_exists('Items');
    drop_if_exists('OutboxMessages');
    drop_if_exists('Snapshots');
    drop_if_exists('EventStore');
    drop_if_exists('RefreshTokens');
    drop_if_exists('UserPermissions');
    drop_if_exists('RolePermissions');
    drop_if_exists('Permissions');
    drop_if_exists('UserRoles');
    drop_if_exists('Roles');
    drop_if_exists('Users');
    drop_if_exists('Tenants');
END;
/

-- =============================================
--  Core Tenancy and Identity Tables
-- =============================================

-- Tenants Table
CREATE TABLE Tenants (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    Name VARCHAR2(255) NOT NULL,
    HomeRegion VARCHAR2(100),
    CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    UpdatedAt TIMESTAMP WITH TIME ZONE
);

-- Users Table
CREATE TABLE Users (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    TenantId RAW(16) NOT NULL,
    FullName VARCHAR2(255) NOT NULL,
    Email VARCHAR2(255) NOT NULL,
    PasswordHash CLOB NOT NULL,
    IsActive NUMBER(1,0) DEFAULT 1 NOT NULL,
    ExternalId VARCHAR2(255),
    AuthenticationType VARCHAR2(50),
    CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    UpdatedAt TIMESTAMP WITH TIME ZONE,
    CONSTRAINT fk_users_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE,
    CONSTRAINT uk_users_email_tenant UNIQUE (Email, TenantId)
);
CREATE INDEX ix_users_tenant_id ON Users(TenantId);
CREATE INDEX ix_users_external_id ON Users(ExternalId);

-- Roles Table
CREATE TABLE Roles (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    TenantId RAW(16) NOT NULL,
    Name VARCHAR2(100) NOT NULL,
    IsImmutable NUMBER(1,0) DEFAULT 0 NOT NULL,
    CONSTRAINT fk_roles_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE,
    CONSTRAINT uk_roles_name_tenant UNIQUE (Name, TenantId)
);
CREATE INDEX ix_roles_tenant_id ON Roles(TenantId);

-- UserRoles Junction Table
CREATE TABLE UserRoles (
    UserId RAW(16) NOT NULL,
    RoleId RAW(16) NOT NULL,
    PRIMARY KEY (UserId, RoleId),
    CONSTRAINT fk_userroles_user FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT fk_userroles_role FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE
);
CREATE INDEX ix_userroles_role_id ON UserRoles(RoleId);

-- Permissions Table
CREATE TABLE Permissions (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    Name VARCHAR2(255) NOT NULL UNIQUE
);

-- RolePermissions Junction Table
CREATE TABLE RolePermissions (
    RoleId RAW(16) NOT NULL,
    PermissionId RAW(16) NOT NULL,
    PRIMARY KEY (RoleId, PermissionId),
    CONSTRAINT fk_roleperms_role FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE,
    CONSTRAINT fk_roleperms_perm FOREIGN KEY (PermissionId) REFERENCES Permissions(Id) ON DELETE CASCADE
);
CREATE INDEX ix_roleperms_perm_id ON RolePermissions(PermissionId);

-- UserPermissions Junction Table
CREATE TABLE UserPermissions (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    UserId RAW(16) NOT NULL,
    PermissionId RAW(16) NOT NULL,
    CONSTRAINT fk_userperms_user FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT fk_userperms_perm FOREIGN KEY (PermissionId) REFERENCES Permissions(Id) ON DELETE CASCADE,
    CONSTRAINT uk_userperms_user_perm UNIQUE (UserId, PermissionId)
);
CREATE INDEX ix_userperms_perm_id ON UserPermissions(PermissionId);

-- RefreshTokens Table
CREATE TABLE RefreshTokens (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    UserId RAW(16) NOT NULL,
    Token CLOB NOT NULL,
    Expires TIMESTAMP WITH TIME ZONE NOT NULL,
    CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    RevokedAt TIMESTAMP WITH TIME ZONE,
    CONSTRAINT fk_reftokens_user FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
CREATE INDEX ix_reftokens_user_id ON RefreshTokens(UserId);

-- =============================================
--  Event Sourcing and Messaging Tables
-- =============================================

-- EventStore Table
CREATE TABLE EventStore (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    AggregateId RAW(16) NOT NULL,
    AggregateType VARCHAR2(255) NOT NULL,
    "Version" NUMBER(10,0) NOT NULL,
    EventType VARCHAR2(255) NOT NULL,
    Data CLOB,
    Metadata CLOB,
    OccurredOn TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    CONSTRAINT uk_eventstore_agg_ver UNIQUE (AggregateId, "Version"),
    CONSTRAINT chk_eventstore_data CHECK (Data IS JSON),
    CONSTRAINT chk_eventstore_meta CHECK (Metadata IS JSON)
);
CREATE INDEX ix_eventstore_agg_id ON EventStore(AggregateId);
CREATE INDEX ix_eventstore_agg_type ON EventStore(AggregateType);
CREATE INDEX ix_eventstore_event_type ON EventStore(EventType);

-- Snapshots Table
CREATE TABLE Snapshots (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    AggregateId RAW(16) NOT NULL UNIQUE,
    AggregateType VARCHAR2(255) NOT NULL,
    "Version" NUMBER(10,0) NOT NULL,
    State CLOB,
    CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    CONSTRAINT chk_snapshots_state CHECK (State IS JSON)
);
CREATE INDEX ix_snapshots_agg_type ON Snapshots(AggregateType);

-- OutboxMessages Table
CREATE TABLE OutboxMessages (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    EventType VARCHAR2(255) NOT NULL,
    Data CLOB,
    OccurredOn TIMESTAMP WITH TIME ZONE NOT NULL,
    ProcessedAt TIMESTAMP WITH TIME ZONE,
    Error CLOB,
    CONSTRAINT chk_outbox_data CHECK (Data IS JSON)
);

-- =============================================
--  Business and Domain-Specific Tables
-- =============================================

-- Items Read Model Table
CREATE TABLE Items (
    Id RAW(16) PRIMARY KEY,
    TenantId RAW(16) NOT NULL,
    Name VARCHAR2(255) NOT NULL,
    Sku VARCHAR2(100) NOT NULL,
    Quantity NUMBER(10,0) NOT NULL,
    IsDeleted NUMBER(1,0) DEFAULT 0 NOT NULL,
    CreatedAt TIMESTAMP WITH TIME ZONE NOT NULL,
    UpdatedAt TIMESTAMP WITH TIME ZONE,
    CONSTRAINT fk_items_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE,
    CONSTRAINT uk_items_sku_tenant UNIQUE (Sku, TenantId)
);
CREATE INDEX ix_items_tenant_id ON Items(TenantId);

-- WebhookSubscriptions Table
CREATE TABLE WebhookSubscriptions (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    TenantId RAW(16) NOT NULL,
    Url CLOB NOT NULL,
    Secret CLOB NOT NULL,
    IsActive NUMBER(1,0) NOT NULL,
    CreatedAt TIMESTAMP WITH TIME ZONE NOT NULL,
    CONSTRAINT fk_webhooksubs_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE
);
CREATE INDEX ix_webhooksubs_tenant_id ON WebhookSubscriptions(TenantId);

-- WebhookDeliveryLogs Table
CREATE TABLE WebhookDeliveryLogs (
    Id RAW(16) DEFAULT SYS_GUID() PRIMARY KEY,
    SubscriptionId RAW(16) NOT NULL,
    "Timestamp" TIMESTAMP WITH TIME ZONE NOT NULL,
    StatusCode NUMBER(10,0) NOT NULL,
    Request CLOB,
    Response CLOB,
    Success NUMBER(1,0) NOT NULL,
    CONSTRAINT fk_webhooklogs_sub FOREIGN KEY (SubscriptionId) REFERENCES WebhookSubscriptions(Id) ON DELETE CASCADE,
    CONSTRAINT chk_webhooklogs_req CHECK (Request IS JSON)
);
CREATE INDEX ix_webhooklogs_sub_id ON WebhookDeliveryLogs(SubscriptionId);

-- =============================================
--  Dynamic Schema and Extensibility
-- =============================================
CREATE TABLE EntitySchemas (
    Id RAW(16) PRIMARY KEY,
    TenantId RAW(16) NOT NULL,
    Name VARCHAR2(255) NOT NULL,
    "Version" NUMBER(10,0) NOT NULL,
    IsActive NUMBER(1,0) NOT NULL,
    CONSTRAINT fk_schemas_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE,
    CONSTRAINT uk_schemas_tenant_name_ver UNIQUE (TenantId, Name, "Version")
);

CREATE TABLE FieldDefinitions (
    Id RAW(16) PRIMARY KEY,
    SchemaId RAW(16) NOT NULL,
    ParentId RAW(16),
    Name VARCHAR2(255) NOT NULL,
    DataType NUMBER(10,0) NOT NULL,
    IsRequired NUMBER(1,0) NOT NULL,
    IsArray NUMBER(1,0) NOT NULL,
    CONSTRAINT fk_fielddefs_schema FOREIGN KEY (SchemaId) REFERENCES EntitySchemas(Id) ON DELETE CASCADE,
    CONSTRAINT fk_fielddefs_self FOREIGN KEY (ParentId) REFERENCES FieldDefinitions(Id)
);

CREATE TABLE FieldValues (
    Id RAW(16) PRIMARY KEY,
    EntityId RAW(16) NOT NULL,
    FieldDefinitionId RAW(16) NOT NULL,
    "Value" CLOB,
    CONSTRAINT fk_fieldvals_fielddef FOREIGN KEY (FieldDefinitionId) REFERENCES FieldDefinitions(Id) ON DELETE CASCADE
);
CREATE INDEX ix_fieldvals_entity_id ON FieldValues(EntityId);
CREATE INDEX ix_fieldvals_fielddef_id ON FieldValues(FieldDefinitionId);

-- =================================================================
--  End of Schema
-- =================================================================
/
