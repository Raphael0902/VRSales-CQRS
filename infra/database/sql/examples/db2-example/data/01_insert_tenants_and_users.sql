-- File: 01_insert_tenants_and_users.sql
-- Description: Inserts sample data for tenants and users for DB2.
-- Note: These scripts are not idempotent. They assume the tables are empty.

-- Insert Tenants
INSERT INTO "Tenants" ("Id", "Name", "IsActive", "HomeRegion") VALUES
(X'a0eebc999c0b4ef8bb6d6bb9bd380a11', 'Vyst Software', 1, 'us-east-1'),
(X'b1eebc999c0b4ef8bb6d6bb9bd380a12', 'Stark Industries', 1, 'us-west-2');

-- Insert Users
INSERT INTO "Users" ("Id", "TenantId", "FullName", "Email", "PasswordHash", "IsActive") VALUES
(X'c2eebc999c0b4ef8bb6d6bb9bd380a13', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', 'Pedro Henrique', 'admin@vyst.com', '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q', 1),
(X'd3eebc999c0b4ef8bb6d6bb9bd380a14', X'a0eebc999c0b4ef8bb6d6bb9bd380a11', 'John Doe', 'john.doe@vyst.com', '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q', 1),
(X'e4eebc999c0b4ef8bb6d6bb9bd380a15', X'b1eebc999c0b4ef8bb6d6bb9bd380a12', 'Tony Stark', 'tony@stark.com', '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q', 1);
