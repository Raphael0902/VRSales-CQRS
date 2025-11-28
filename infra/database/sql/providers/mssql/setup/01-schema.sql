-- =================================================================
--  Schema for Storia-LITE on MS SQL Server
--  Version: 1.0
--  Description: This script creates the complete database schema
--               including tables, relationships, and indexes.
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

-- =============================================
--  Core Tenancy and Identity Tables
-- =============================================

-- Tenants Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tenants' and xtype='U')
CREATE TABLE [Tenants] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [Name] NVARCHAR(255) NOT NULL,
    [HomeRegion] NVARCHAR(100) NULL,
    [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    [UpdatedAt] DATETIMEOFFSET NULL
);

-- Users Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' and xtype='U')
CREATE TABLE [Users] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [FullName] NVARCHAR(255) NOT NULL,
    [Email] NVARCHAR(255) NOT NULL,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [ExternalId] NVARCHAR(255) NULL,
    [AuthenticationType] NVARCHAR(50) NULL,
    [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    [UpdatedAt] DATETIMEOFFSET NULL,
    CONSTRAINT [FK_Users_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE,
    CONSTRAINT [UK_Users_Email_TenantId] UNIQUE ([Email], [TenantId])
);
CREATE INDEX [IX_Users_TenantId] ON [Users]([TenantId]);
CREATE INDEX [IX_Users_ExternalId] ON [Users]([ExternalId]);

-- Roles Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Roles' and xtype='U')
CREATE TABLE [Roles] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    [IsImmutable] BIT NOT NULL DEFAULT 0,
    CONSTRAINT [FK_Roles_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE,
    CONSTRAINT [UK_Roles_Name_TenantId] UNIQUE ([Name], [TenantId])
);
CREATE INDEX [IX_Roles_TenantId] ON [Roles]([TenantId]);

-- UserRoles Junction Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserRoles' and xtype='U')
CREATE TABLE [UserRoles] (
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [RoleId] UNIQUEIDENTIFIER NOT NULL,
    PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_UserRoles_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserRoles_Roles] FOREIGN KEY ([RoleId]) REFERENCES [Roles]([Id]) -- NO ACTION, Roles are critical
);
CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles]([RoleId]);

-- Permissions Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Permissions' and xtype='U')
CREATE TABLE [Permissions] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [Name] NVARCHAR(255) NOT NULL UNIQUE
);

-- RolePermissions Junction Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='RolePermissions' and xtype='U')
CREATE TABLE [RolePermissions] (
    [RoleId] UNIQUEIDENTIFIER NOT NULL,
    [PermissionId] UNIQUEIDENTIFIER NOT NULL,
    PRIMARY KEY ([RoleId], [PermissionId]),
    CONSTRAINT [FK_RolePermissions_Roles] FOREIGN KEY ([RoleId]) REFERENCES [Roles]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_RolePermissions_Permissions] FOREIGN KEY ([PermissionId]) REFERENCES [Permissions]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_RolePermissions_PermissionId] ON [RolePermissions]([PermissionId]);

-- UserPermissions Junction Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserPermissions' and xtype='U')
CREATE TABLE [UserPermissions] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [PermissionId] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [FK_UserPermissions_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserPermissions_Permissions] FOREIGN KEY ([PermissionId]) REFERENCES [Permissions]([Id]) ON DELETE CASCADE,
    CONSTRAINT [UK_UserPermissions_UserId_PermissionId] UNIQUE ([UserId], [PermissionId])
);
CREATE INDEX [IX_UserPermissions_PermissionId] ON [UserPermissions]([PermissionId]);

-- RefreshTokens Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='RefreshTokens' and xtype='U')
CREATE TABLE [RefreshTokens] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [Token] NVARCHAR(MAX) NOT NULL,
    [Expires] DATETIMEOFFSET NOT NULL,
    [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    [RevokedAt] DATETIMEOFFSET NULL,
    CONSTRAINT [FK_RefreshTokens_Users] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_RefreshTokens_UserId] ON [RefreshTokens]([UserId]);


-- =============================================
--  Event Sourcing and Messaging Tables
-- =============================================

-- EventStore Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EventStore' and xtype='U')
CREATE TABLE [EventStore] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [AggregateId] UNIQUEIDENTIFIER NOT NULL,
    [AggregateType] NVARCHAR(255) NOT NULL,
    [Version] INT NOT NULL,
    [EventType] NVARCHAR(255) NOT NULL,
    [Data] NVARCHAR(MAX) NOT NULL,
    [Metadata] NVARCHAR(MAX) NULL,
    [OccurredOn] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    CONSTRAINT [UK_EventStore_AggregateId_Version] UNIQUE ([AggregateId], [Version])
);
CREATE INDEX [IX_EventStore_AggregateId] ON [EventStore]([AggregateId]);
CREATE INDEX [IX_EventStore_AggregateType] ON [EventStore]([AggregateType]);
CREATE INDEX [IX_EventStore_EventType] ON [EventStore]([EventType]);

-- Snapshots Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Snapshots' and xtype='U')
CREATE TABLE [Snapshots] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [AggregateId] UNIQUEIDENTIFIER NOT NULL UNIQUE,
    [AggregateType] NVARCHAR(255) NOT NULL,
    [Version] INT NOT NULL,
    [State] NVARCHAR(MAX) NOT NULL,
    [CreatedAt] DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET()
);
CREATE INDEX [IX_Snapshots_AggregateType] ON [Snapshots]([AggregateType]);

-- OutboxMessages Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='OutboxMessages' and xtype='U')
CREATE TABLE [OutboxMessages] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [EventType] NVARCHAR(255) NOT NULL,
    [Data] NVARCHAR(MAX) NOT NULL,
    [OccurredOn] DATETIMEOFFSET NOT NULL,
    [ProcessedAt] DATETIMEOFFSET NULL,
    [Error] NVARCHAR(MAX) NULL
);

-- =============================================
--  Business and Domain-Specific Tables
-- =============================================

-- Items Read Model Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Items' and xtype='U')
CREATE TABLE [Items] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(255) NOT NULL,
    [Sku] NVARCHAR(100) NOT NULL,
    [Quantity] INT NOT NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIMEOFFSET NOT NULL,
    [UpdatedAt] DATETIMEOFFSET NULL,
    CONSTRAINT [FK_Items_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE,
    CONSTRAINT [UK_Items_Sku_TenantId] UNIQUE ([Sku], [TenantId])
);
CREATE INDEX [IX_Items_TenantId] ON [Items]([TenantId]);

-- WebhookSubscriptions Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='WebhookSubscriptions' and xtype='U')
CREATE TABLE [WebhookSubscriptions] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Url] NVARCHAR(MAX) NOT NULL,
    [Secret] NVARCHAR(MAX) NOT NULL, -- This should be encrypted
    [IsActive] BIT NOT NULL,
    [CreatedAt] DATETIMEOFFSET NOT NULL,
    CONSTRAINT [FK_WebhookSubscriptions_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_WebhookSubscriptions_TenantId] ON [WebhookSubscriptions]([TenantId]);

-- WebhookDeliveryLogs Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='WebhookDeliveryLogs' and xtype='U')
CREATE TABLE [WebhookDeliveryLogs] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [SubscriptionId] UNIQUEIDENTIFIER NOT NULL,
    [Timestamp] DATETIMEOFFSET NOT NULL,
    [StatusCode] INT NOT NULL,
    [Request] NVARCHAR(MAX) NOT NULL,
    [Response] NVARCHAR(MAX) NULL,
    [Success] BIT NOT NULL,
    CONSTRAINT [FK_WebhookDeliveryLogs_Subscriptions] FOREIGN KEY ([SubscriptionId]) REFERENCES [WebhookSubscriptions]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_WebhookDeliveryLogs_SubscriptionId] ON [WebhookDeliveryLogs]([SubscriptionId]);

-- =============================================
--  Dynamic Schema and Extensibility
-- =============================================

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EntitySchemas' and xtype='U')
CREATE TABLE [EntitySchemas] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(255) NOT NULL,
    [Version] INT NOT NULL,
    [IsActive] BIT NOT NULL,
    CONSTRAINT [FK_EntitySchemas_Tenants] FOREIGN KEY ([TenantId]) REFERENCES [Tenants]([Id]) ON DELETE CASCADE,
    CONSTRAINT [UK_EntitySchemas_TenantId_Name_Version] UNIQUE ([TenantId], [Name], [Version])
);

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='FieldDefinitions' and xtype='U')
CREATE TABLE [FieldDefinitions] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [SchemaId] UNIQUEIDENTIFIER NOT NULL,
    [ParentId] UNIQUEIDENTIFIER NULL,
    [Name] NVARCHAR(255) NOT NULL,
    [DataType] INT NOT NULL,
    [IsRequired] BIT NOT NULL,
    [IsArray] BIT NOT NULL,
    CONSTRAINT [FK_FieldDefinitions_Schemas] FOREIGN KEY ([SchemaId]) REFERENCES [EntitySchemas]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_FieldDefinitions_Self] FOREIGN KEY ([ParentId]) REFERENCES [FieldDefinitions]([Id])
);

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='FieldValues' and xtype='U')
CREATE TABLE [FieldValues] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY,
    [EntityId] UNIQUEIDENTIFIER NOT NULL,
    [FieldDefinitionId] UNIQUEIDENTIFIER NOT NULL,
    [Value] NVARCHAR(MAX) NULL,
    CONSTRAINT [FK_FieldValues_Definitions] FOREIGN KEY ([FieldDefinitionId]) REFERENCES [FieldDefinitions]([Id]) ON DELETE CASCADE
);
CREATE INDEX [IX_FieldValues_EntityId] ON [FieldValues]([EntityId]);
CREATE INDEX [IX_FieldValues_FieldDefinitionId] ON [FieldValues]([FieldDefinitionId]);

GO
-- =================================================================
--  End of Schema
-- =================================================================
