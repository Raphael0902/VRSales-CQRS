-- File: 01_insert_tenants_and_users.sql
-- Description: Inserts sample data for tenants and users for SQL Server.

-- Use MERGE to ensure idempotency, similar to ON CONFLICT DO NOTHING.

-- Insert Tenants
MERGE INTO Tenants AS Target
USING (VALUES
    ('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Vyst Software', 1, 'us-east-1'),
    ('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Stark Industries', 1, 'us-west-2')
) AS Source (Id, Name, IsActive, HomeRegion)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, Name, IsActive, HomeRegion)
    VALUES (Source.Id, Source.Name, Source.IsActive, Source.HomeRegion);

-- Insert Users
-- Password for all users is: Password123!
MERGE INTO Users AS Target
USING (VALUES
    ('c2eebc99-9c0b-4ef8-bb6d-6bb9bd380a13', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'Pedro Henrique', 'admin@vyst.com', '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q', 1),
    ('d3eebc99-9c0b-4ef8-bb6d-6bb9bd380a14', 'a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', 'John Doe', 'john.doe@vyst.com', '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q', 1),
    ('e4eebc99-9c0b-4ef8-bb6d-6bb9bd380a15', 'b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', 'Tony Stark', 'tony@stark.com', '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q', 1)
) AS Source (Id, TenantId, FullName, Email, PasswordHash, IsActive)
ON Target.Id = Source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, TenantId, FullName, Email, PasswordHash, IsActive)
    VALUES (Source.Id, Source.TenantId, Source.FullName, Source.Email, Source.PasswordHash, Source.IsActive);
