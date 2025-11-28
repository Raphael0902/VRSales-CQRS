-- =================================================================
--  Ready-to-Use Development Database for Storia-LITE on MS SQL Server
--  Version: 1.0
--  Description: This script creates the entire schema, seeds it
--               with essential data, and populates it with a
--               rich set of sample data for development purposes.
--
--  Usage: Run this single file on a clean database.
-- =================================================================

USE master;
GO
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'Storia-LITE')
BEGIN
    CREATE DATABASE [Storia-LITE];
END
GO
USE [Storia-LITE];
GO

-- =================================================================
--  Step 1: Create the database schema.
-- =================================================================

-- Core Tenancy and Identity Tables
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tenants' and xtype='U') CREATE TABLE [Tenants] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [Name] NVARCHAR(255) NOT NULL, [HomeRegion] NVARCHAR(100) NULL, [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(), [UpdatedAt] DATETIMEOFFSET NULL);
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' and xtype='U') CREATE TABLE [Users] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [TenantId] UNIQUEIDENTIFIER NOT NULL, [FullName] NVARCHAR(255) NOT NULL, [Email] NVARCHAR(255) NOT NULL, [PasswordHash] NVARCHAR(MAX) NOT NULL, [IsActive] BIT NOT NULL DEFAULT 1, [ExternalId] NVARCHAR(255) NULL, [AuthenticationType] NVARCHAR(50) NULL, [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(), [UpdatedAt] DATETIMEOFFSET NULL, CONSTRAINT [FK_Users_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE, CONSTRAINT [UK_Users_Email_TenantId] UNIQUE ([Email], [TenantId]));
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Roles' and xtype='U') CREATE TABLE [Roles] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [TenantId] UNIQUEIDENTIFIER NOT NULL, [Name] NVARCHAR(100) NOT NULL, [IsImmutable] BIT NOT NULL DEFAULT 0, CONSTRAINT [FK_Roles_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE, CONSTRAINT [UK_Roles_Name_TenantId] UNIQUE ([Name], [TenantId]));
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserRoles' and xtype='U') CREATE TABLE [UserRoles] ([UserId] UNIQUEIDENTIFIER NOT NULL, [RoleId] UNIQUEIDENTIFIER NOT NULL, PRIMARY KEY ([UserId], [RoleId]), CONSTRAINT [FK_UserRoles_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]) ON DELETE CASCADE, CONSTRAINT [FK_UserRoles_Roles] FOREIGN KEY ([RoleId]) REFERENCES [Roles]([Id]));
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Permissions' and xtype='U') CREATE TABLE [Permissions] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [Name] NVARCHAR(255) NOT NULL UNIQUE);
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='RolePermissions' and xtype='U') CREATE TABLE [RolePermissions] ([RoleId] UNIQUEIDENTIFIER NOT NULL, [PermissionId] UNIQUEIDENTIFIER NOT NULL, PRIMARY KEY ([RoleId], [PermissionId]), CONSTRAINT [FK_RolePermissions_Roles] FOREIGN KEY ([RoleId]) REFERENCES [Roles]([Id]) ON DELETE CASCADE, CONSTRAINT [FK_RolePermissions_Permissions] FOREIGN KEY ([PermissionId]) REFERENCES [Permissions]([Id]) ON DELETE CASCADE);
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserPermissions' and xtype='U') CREATE TABLE [UserPermissions] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [UserId] UNIQUEIDENTIFIER NOT NULL, [PermissionId] UNIQUEIDENTIFIER NOT NULL, CONSTRAINT [FK_UserPermissions_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]) ON DELETE CASCADE, CONSTRAINT [FK_UserPermissions_Permissions] FOREIGN KEY ([PermissionId]) REFERENCES [Permissions]([Id]) ON DELETE CASCADE, CONSTRAINT [UK_UserPermissions_UserId_PermissionId] UNIQUE ([UserId], [PermissionId]));
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='RefreshTokens' and xtype='U') CREATE TABLE [RefreshTokens] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [UserId] UNIQUEIDENTIFIER NOT NULL, [Token] NVARCHAR(MAX) NOT NULL, [Expires] DATETIMEOFFSET NOT NULL, [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(), [RevokedAt] DATETIMEOFFSET NULL, CONSTRAINT [FK_RefreshTokens_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]) ON DELETE CASCADE);

-- Event Sourcing and Messaging Tables
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EventStore' and xtype='U') CREATE TABLE [EventStore] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [AggregateId] UNIQUEIDENTIFIER NOT NULL, [AggregateType] NVARCHAR(255) NOT NULL, [Version] INT NOT NULL, [EventType] NVARCHAR(255) NOT NULL, [Data] NVARCHAR(MAX) NOT NULL, [Metadata] NVARCHAR(MAX) NULL, [OccurredOn] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(), CONSTRAINT [UK_EventStore_AggregateId_Version] UNIQUE ([AggregateId], [Version]));
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Snapshots' and xtype='U') CREATE TABLE [Snapshots] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [AggregateId] UNIQUEIDENTIFIER NOT NULL UNIQUE, [AggregateType] NVARCHAR(255) NOT NULL, [Version] INT NOT NULL, [State] NVARCHAR(MAX) NOT NULL, [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET());
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='OutboxMessages' and xtype='U') CREATE TABLE [OutboxMessages] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [EventType] NVARCHAR(255) NOT NULL, [Data] NVARCHAR(MAX) NOT NULL, [OccurredOn] DATETIMEOFFSET NOT NULL, [ProcessedAt] DATETIMEOFFSET NULL, [Error] NVARCHAR(MAX) NULL);

-- Business and Domain-Specific Tables
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Items' and xtype='U') CREATE TABLE [Items] ([Id] UNIQUEIDENTIFIER PRIMARY KEY, [TenantId] UNIQUEIDENTIFIER NOT NULL, [Name] NVARCHAR(255) NOT NULL, [Sku] NVARCHAR(100) NOT NULL, [Quantity] INT NOT NULL, [IsDeleted] BIT NOT NULL DEFAULT 0, [CreatedAt] DATETIMEOFFSET NOT NULL, [UpdatedAt] DATETIMEOFFSET NULL, CONSTRAINT [FK_Items_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE, CONSTRAINT [UK_Items_Sku_TenantId] UNIQUE ([Sku], [TenantId]));
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='WebhookSubscriptions' and xtype='U') CREATE TABLE [WebhookSubscriptions] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [TenantId] UNIQUEIDENTIFIER NOT NULL, [Url] NVARCHAR(MAX) NOT NULL, [Secret] NVARCHAR(MAX) NOT NULL, [IsActive] BIT NOT NULL, [CreatedAt] DATETIMEOFFSET NOT NULL, CONSTRAINT [FK_WebhookSubscriptions_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE);
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='WebhookDeliveryLogs' and xtype='U') CREATE TABLE [WebhookDeliveryLogs] ([Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(), [SubscriptionId] UNIQUEIDENTIFIER NOT NULL, [Timestamp] DATETIMEOFFSET NOT NULL, [StatusCode] INT NOT NULL, [Request] NVARCHAR(MAX) NOT NULL, [Response] NVARCHAR(MAX) NULL, [Success] BIT NOT NULL, CONSTRAINT [FK_WebhookDeliveryLogs_Subscriptions] FOREIGN KEY ([SubscriptionId]) REFERENCES [WebhookSubscriptions]([Id]) ON DELETE CASCADE);

-- Dynamic Schema Tables
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EntitySchemas' and xtype='U') CREATE TABLE [EntitySchemas] ([Id] UNIQUEIDENTIFIER PRIMARY KEY, [TenantId] UNIQUEIDENTIFIER NOT NULL, [Name] NVARCHAR(255) NOT NULL, [Version] INT NOT NULL, [IsActive] BIT NOT NULL, CONSTRAINT [FK_EntitySchemas_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE, CONSTRAINT [UK_EntitySchemas_TenantId_Name_Version] UNIQUE ([TenantId], [Name], [Version]));
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='FieldDefinitions' and xtype='U') CREATE TABLE [FieldDefinitions] ([Id] UNIQUEIDENTIFIER PRIMARY KEY, [SchemaId] UNIQUEIDENTIFIER NOT NULL, [ParentId] UNIQUEIDENTIFIER NULL, [Name] NVARCHAR(255) NOT NULL, [DataType] INT NOT NULL, [IsRequired] BIT NOT NULL, [IsArray] BIT NOT NULL, CONSTRAINT [FK_FieldDefinitions_Schemas] FOREIGN KEY ([SchemaId]) REFERENCES [EntitySchemas]([Id]) ON DELETE CASCADE, CONSTRAINT [FK_FieldDefinitions_Self] FOREIGN KEY ([ParentId]) REFERENCES [FieldDefinitions]([Id]));
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='FieldValues' and xtype='U') CREATE TABLE [FieldValues] ([Id] UNIQUEIDENTIFIER PRIMARY KEY, [EntityId] UNIQUEIDENTIFIER NOT NULL, [FieldDefinitionId] UNIQUEIDENTIFIER NOT NULL, [Value] NVARCHAR(MAX) NULL, CONSTRAINT [FK_FieldValues_Definitions] FOREIGN KEY ([FieldDefinitionId]) REFERENCES [FieldDefinitions]([Id]) ON DELETE CASCADE);

-- Add Indexes
CREATE INDEX [IX_Users_TenantId] ON [Users]([TenantId]);
CREATE INDEX [IX_Roles_TenantId] ON [Roles]([TenantId]);
CREATE INDEX [IX_Items_TenantId] ON [Items]([TenantId]);
GO

-- =================================================================
--  Step 2: Include the essential seed data.
-- =================================================================
DECLARE @default_tenant_id UNIQUEIDENTIFIER = 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
IF NOT EXISTS (SELECT 1 FROM [Tenants] WHERE [Id] = @default_tenant_id) INSERT INTO [Tenants] ([Id], [Name], [HomeRegion]) VALUES (@default_tenant_id, 'Default Tenant', 'us-east-1');
GO

MERGE INTO [Permissions] AS Target USING (VALUES ('c1f7f418-b218-4c12-9b2f-3a2e37e9668e', 'permissions:read'), ('d2e3b4a5-c6d7-8e9f-a1b2-c3d4e5f6a7b8', 'permissions:write'), ('a1b2c3d4-e5f6-7890-1234-567890abcde0', 'users:read'), ('b2c3d4e5-f6a7-8901-2345-67890abcdef1', 'users:write'), ('c3d4e5f6-a7b8-9012-3456-7890abcdef12', 'users:delete'), ('d4e5f6a7-b8c9-0123-4567-890abcdef123', 'roles:read'), ('e5f6a7b8-c9d0-1234-5678-90abcdef1234', 'roles:write'), ('f6a7b8c9-d0e1-2345-6789-0abcdef12345', 'items:read'), ('a7b8c9d0-e1f2-3456-7890-bcdef1234567', 'items:write'), ('b8c9d0e1-f2a3-4567-8901-cdef12345678', 'items:delete'), ('c9d0e1f2-a3b4-5678-9012-def123456789', 'webhooks:manage'), ('d0e1f2a3-b4c5-6789-0123-ef1234567890', 'audit:read'), ('e1f2a3b4-c5d6-7890-1234-f12345678901', 'schemas:manage')) AS Source ([Id], [Name]) ON Target.[Name] = Source.[Name] WHEN NOT MATCHED BY TARGET THEN INSERT ([Id], [Name]) VALUES (Source.[Id], Source.[Name]);
GO

BEGIN TRANSACTION;
DECLARE @default_tenant_id_roles UNIQUEIDENTIFIER = 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Name] = 'Admin' AND [TenantId] = @default_tenant_id_roles) INSERT INTO [Roles] ([TenantId], [Name], [IsImmutable]) VALUES (@default_tenant_id_roles, 'Admin', 1);
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Name] = 'User' AND [TenantId] = @default_tenant_id_roles) INSERT INTO [Roles] ([TenantId], [Name], [IsImmutable]) VALUES (@default_tenant_id_roles, 'User', 1);
COMMIT TRANSACTION;
GO

BEGIN TRANSACTION;
DECLARE @admin_role_id UNIQUEIDENTIFIER = (SELECT [Id] FROM [Roles] WHERE [Name] = 'Admin');
INSERT INTO [RolePermissions] ([RoleId], [PermissionId]) SELECT @admin_role_id, [Id] FROM [Permissions] p WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] rp WHERE rp.[RoleId] = @admin_role_id AND rp.[PermissionId] = p.[Id]);
DECLARE @user_role_id UNIQUEIDENTIFIER = (SELECT [Id] FROM [Roles] WHERE [Name] = 'User');
INSERT INTO [RolePermissions] ([RoleId], [PermissionId]) SELECT @user_role_id, p.[Id] FROM [Permissions] p WHERE p.[Name] IN ('items:read', 'items:write') AND NOT EXISTS (SELECT 1 FROM [RolePermissions] rp WHERE rp.[RoleId] = @user_role_id AND rp.[PermissionId] = p.[Id]);
COMMIT TRANSACTION;
GO

BEGIN TRANSACTION;
DECLARE @default_tenant_id_user UNIQUEIDENTIFIER = 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Email] = 'admin@storia.dev' AND [TenantId] = @default_tenant_id_user)
BEGIN
    INSERT INTO [Users] ([TenantId], [FullName], [Email], [PasswordHash]) VALUES (@default_tenant_id_user, 'Default Admin', 'admin@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u');
    DECLARE @admin_user_id UNIQUEIDENTIFIER = (SELECT [Id] FROM [Users] WHERE [Email] = 'admin@storia.dev');
    DECLARE @admin_role_id_user UNIQUEIDENTIFIER = (SELECT [Id] FROM [Roles] WHERE [Name] = 'Admin');
    INSERT INTO [UserRoles] ([UserId], [RoleId]) VALUES (@admin_user_id, @admin_role_id_user);
END;
COMMIT TRANSACTION;
GO

-- =================================================================
--  Step 3: Populate with rich sample data for development.
-- =================================================================

BEGIN TRANSACTION;
DECLARE @default_tenant_id_sample UNIQUEIDENTIFIER = 'a1b2c3d4-e5f6-7890-1234-567890abcdef';
DECLARE @dev_user_id UNIQUEIDENTIFIER = NEWID();
DECLARE @user_role_id_sample UNIQUEIDENTIFIER = (SELECT [Id] FROM [Roles] WHERE [Name] = 'User' AND [TenantId] = @default_tenant_id_sample);

-- Create a sample developer user
IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Email] = 'dev@storia.dev' AND [TenantId] = @default_tenant_id_sample)
BEGIN
    INSERT INTO [Users] ([Id], [TenantId], [FullName], [Email], [PasswordHash]) VALUES (@dev_user_id, @default_tenant_id_sample, 'Dev User', 'dev@storia.dev', '$2a$12$f/g.aN1/a8X8.4A1Z0A9D.u5fN2b5E4C3b2A1Z0A9D.u'); -- password is 'admin'
    INSERT INTO [UserRoles] ([UserId], [RoleId]) VALUES (@dev_user_id, @user_role_id_sample);
END;

-- Create sample items
DECLARE @item_1_id UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111111';
DECLARE @item_2_id UNIQUEIDENTIFIER = '22222222-2222-2222-2222-222222222222';
DECLARE @item_3_id UNIQUEIDENTIFIER = '33333333-3333-3333-3333-333333333333';

MERGE INTO [Items] AS T USING (VALUES (@item_1_id, @default_tenant_id_sample, 'Laptop Pro 15"', 'LP15-2025', 50), (@item_2_id, @default_tenant_id_sample, 'Wireless Mechanical Keyboard', 'WMK-RGB-01', 120), (@item_3_id, @default_tenant_id_sample, '4K UltraWide Monitor', 'UWM-4K-27', 75)) AS S([Id], [TenantId], [Name], [Sku], [Quantity]) ON T.[Sku] = S.[Sku] AND T.[TenantId] = S.[TenantId] WHEN NOT MATCHED THEN INSERT ([Id], [TenantId], [Name], [Sku], [Quantity], [CreatedAt]) VALUES (S.[Id], S.[TenantId], S.[Name], S.[Sku], S.[Quantity], SYSDATETIMEOFFSET());

-- Create corresponding event streams
MERGE INTO [EventStore] AS T USING (VALUES (@item_1_id, 'Item', 1, 'ItemCreatedEvent', '{"Name": "Laptop Pro 15\\"","Sku":"LP15-2025","InitialQuantity":40}'), (@item_1_id, 'Item', 2, 'StockIncreasedEvent', '{"Quantity":10,"UserId":"00000000-0000-0000-0000-000000000000"}'), (@item_2_id, 'Item', 1, 'ItemCreatedEvent', '{"Name":"Wireless Mechanical Keyboard","Sku":"WMK-RGB-01","InitialQuantity":120}'), (@item_3_id, 'Item', 1, 'ItemCreatedEvent', '{"Name":"4K UltraWide Monitor","Sku":"UWM-4K-27","InitialQuantity":100}'), (@item_3_id, 'Item', 2, 'StockDecreasedEvent', '{"Quantity":25,"UserId":"00000000-0000-0000-0000-000000000000"}')) AS S([AggregateId], [AggregateType], [Version], [EventType], [Data]) ON T.[AggregateId] = S.[AggregateId] AND T.[Version] = S.[Version] WHEN NOT MATCHED THEN INSERT ([AggregateId], [AggregateType], [Version], [EventType], [Data]) VALUES (S.[AggregateId], S.[AggregateType], S.[Version], S.[EventType], S.[Data]);

-- Create a sample webhook subscription
IF NOT EXISTS (SELECT 1 FROM [WebhookSubscriptions] WHERE [Url] LIKE '%webhook.site/sample-endpoint%')
BEGIN
    INSERT INTO [WebhookSubscriptions] ([TenantId], [Url], [Secret], [IsActive], [CreatedAt]) VALUES (@default_tenant_id_sample, 'https://webhook.site/sample-endpoint', 'super-secret-key-123', 1, SYSDATETIMEOFFSET());
END;

COMMIT TRANSACTION;
GO

-- =================================================================
--  End of Script
-- =================================================================
