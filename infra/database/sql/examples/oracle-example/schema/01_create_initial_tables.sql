-- File: 01_create_initial_tables.sql
-- Description: Creates the initial tables for Tenants and Users for Oracle.

-- Each statement needs to be run separately.

-- Tenant table
CREATE TABLE "Tenants" (
    "Id" RAW(16) DEFAULT SYS_GUID() NOT NULL PRIMARY KEY,
    "Name" NVARCHAR2(255) NOT NULL,
    "IsActive" NUMBER(1) DEFAULT 1 NOT NULL,
    "HomeRegion" NVARCHAR2(100),
    "Version" NUMBER(10) DEFAULT 1 NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE
);
/

-- Users table
CREATE TABLE "Users" (
    "Id" RAW(16) DEFAULT SYS_GUID() NOT NULL PRIMARY KEY,
    "TenantId" RAW(16) NOT NULL,
    "FullName" NVARCHAR2(255) NOT NULL,
    "Email" NVARCHAR2(255) NOT NULL,
    "PasswordHash" NVARCHAR2(512) NOT NULL,
    "IsActive" NUMBER(1) DEFAULT 1 NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE,
    "ExternalId" NVARCHAR2(255),
    "AuthenticationType" NVARCHAR2(100),
    CONSTRAINT "FK_Users_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_Users_Email_TenantId" UNIQUE ("Email", "TenantId")
);
/

-- Indexes for performance
CREATE INDEX "IX_Users_TenantId" ON "Users"("TenantId");
/
CREATE INDEX "IX_Users_Email" ON "Users"("Email");
/
