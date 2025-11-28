-- File: 01_create_initial_tables.sql
-- Description: Creates the initial tables for Tenants and Users for SQL Server.

-- Tenant table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tenants' and xtype='U')
BEGIN
    CREATE TABLE Tenants (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        Name NVARCHAR(255) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        HomeRegion NVARCHAR(100),
        Version INT NOT NULL DEFAULT 1,
        CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        UpdatedAt DATETIMEOFFSET
    );
END;

-- Users table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' and xtype='U')
BEGIN
    CREATE TABLE Users (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        TenantId UNIQUEIDENTIFIER NOT NULL,
        FullName NVARCHAR(255) NOT NULL,
        Email NVARCHAR(255) NOT NULL,
        PasswordHash NVARCHAR(512) NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        UpdatedAt DATETIMEOFFSET,
        ExternalId NVARCHAR(255),
        AuthenticationType NVARCHAR(100),
        CONSTRAINT FK_Users_TenantId FOREIGN KEY (TenantId) REFERENCES Tenants(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_Users_Email_TenantId UNIQUE (Email, TenantId)
    );
END;

-- Indexes for performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Users_TenantId' AND object_id = OBJECT_ID('Users'))
BEGIN
    CREATE INDEX IX_Users_TenantId ON Users(TenantId);
END;

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Users_Email' AND object_id = OBJECT_ID('Users'))
BEGIN
    CREATE INDEX IX_Users_Email ON Users(Email);
END;
