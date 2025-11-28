-- File: 01_create_initial_tables.sql
-- Description: Creates the initial tables for Tenants and Users for DB2.

-- Tenant table
CREATE TABLE "Tenants" (
    "Id" VARCHAR(36) FOR BIT DATA NOT NULL PRIMARY KEY,
    "Name" VARCHAR(255) NOT NULL,
    "IsActive" SMALLINT NOT NULL DEFAULT 1,
    "HomeRegion" VARCHAR(100),
    "Version" INTEGER NOT NULL DEFAULT 1,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT TIMESTAMP,
    "UpdatedAt" TIMESTAMP
);

-- Users table
CREATE TABLE "Users" (
    "Id" VARCHAR(36) FOR BIT DATA NOT NULL PRIMARY KEY,
    "TenantId" VARCHAR(36) FOR BIT DATA NOT NULL,
    "FullName" VARCHAR(255) NOT NULL,
    "Email" VARCHAR(255) NOT NULL,
    "PasswordHash" VARCHAR(512) NOT NULL,
    "IsActive" SMALLINT NOT NULL DEFAULT 1,
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT TIMESTAMP,
    "UpdatedAt" TIMESTAMP,
    "ExternalId" VARCHAR(255),
    "AuthenticationType" VARCHAR(100),
    CONSTRAINT "FK_Users_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_Users_Email_TenantId" UNIQUE ("Email", "TenantId")
);

-- Indexes for performance
CREATE INDEX "IX_Users_TenantId" ON "Users"("TenantId");
CREATE INDEX "IX_Users_Email" ON "Users"("Email");
