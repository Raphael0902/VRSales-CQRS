-- File: 01_create_initial_tables.sql
-- Description: Creates the initial tables for Tenants and Users.

-- Tenant table
-- This table stores information about different tenants in the multi-tenant system.
CREATE TABLE IF NOT EXISTS "Tenants" (
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(255) NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "HomeRegion" VARCHAR(100),
    "Version" INTEGER NOT NULL DEFAULT 1,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ
);

-- Users table
-- This table stores user accounts, linked to a specific tenant.
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" UUID PRIMARY KEY,
    "TenantId" UUID NOT NULL,
    "FullName" VARCHAR(255) NOT NULL,
    "Email" VARCHAR(255) NOT NULL,
    "PasswordHash" VARCHAR(512) NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "ExternalId" VARCHAR(255),
    "AuthenticationType" VARCHAR(100),
    CONSTRAINT "FK_Users_TenantId" FOREIGN KEY ("TenantId") REFERENCES "Tenants"("Id") ON DELETE CASCADE,
    CONSTRAINT "UQ_Users_Email_TenantId" UNIQUE ("Email", "TenantId")
);

-- Indexes for performance
CREATE INDEX IF NOT EXISTS "IX_Users_TenantId" ON "Users"("TenantId");
CREATE INDEX IF NOT EXISTS "IX_Users_Email" ON "Users"("Email");
