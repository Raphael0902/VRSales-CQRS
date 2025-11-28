-- File: 01_insert_tenants_and_users.sql
-- Description: Inserts sample data for tenants and users.

-- Clean up existing data to ensure idempotency
-- TRUNCATE "Users", "Tenants" RESTART IDENTITY CASCADE;

-- Insert Tenants
-- Using specific UUIDs to make foreign key references predictable.
INSERT INTO "Tenants" ("Id", "Name", "IsActive", "HomeRegion") VALUES
('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Vyst Software', TRUE, 'us-east-1'),
('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Stark Industries', TRUE, 'us-west-2')
ON CONFLICT ("Id") DO NOTHING;

-- Insert Users
-- Passwords should be properly hashed in a real application.
-- Using a placeholder hash for demonstration purposes.
-- Password for all users is: Password123!
INSERT INTO "Users" ("Id", "TenantId", "FullName", "Email", "PasswordHash", "IsActive") VALUES
('c2eebc99-9c0b-4ef8-bb6d-6bb9bd380a13', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Pedro Henrique', 'admin@vyst.com', '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q'),
('d3eebc99-9c0b-4ef8-bb6d-6bb9bd380a14', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'John Doe', 'john.doe@vyst.com', '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q'),
('e4eebc99-9c0b-4ef8-bb6d-6bb9bd380a15', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Tony Stark', 'tony@stark.com', '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q')
ON CONFLICT ("Id") DO NOTHING;
