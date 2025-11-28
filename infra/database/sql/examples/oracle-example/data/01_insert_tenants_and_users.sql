-- File: 01_insert_tenants_and_users.sql
-- Description: Inserts sample data for tenants and users for Oracle.

MERGE INTO "Tenants" t
USING (
    SELECT HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "Id", 'Vyst Software' AS "Name", 1 AS "IsActive", 'us-east-1' AS "HomeRegion" FROM DUAL UNION ALL
    SELECT HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "Id", 'Stark Industries' AS "Name", 1 AS "IsActive", 'us-west-2' AS "HomeRegion" FROM DUAL
) s ON (t."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "Name", "IsActive", "HomeRegion")
    VALUES (s."Id", s."Name", s."IsActive", s."HomeRegion");

MERGE INTO "Users" u
USING (
    SELECT
        HEXTORAW(REPLACE('c2eebc99-9c0b-4ef8-bb6d-6bb9bd380a13', '-', '')) AS "Id",
        HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId",
        'Pedro Henrique' AS "FullName", 'admin@vyst.com' AS "Email",
        '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q' AS "PasswordHash", 1 AS "IsActive"
    FROM DUAL UNION ALL
    SELECT
        HEXTORAW(REPLACE('d3eebc99-9c0b-4ef8-bb6d-6bb9bd380a14', '-', '')) AS "Id",
        HEXTORAW(REPLACE('a0eebc99-9c0b-4ef8-bb6d-6bb9bd380a11', '-', '')) AS "TenantId",
        'John Doe' AS "FullName", 'john.doe@vyst.com' AS "Email",
        '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q' AS "PasswordHash", 1 AS "IsActive"
    FROM DUAL UNION ALL
    SELECT
        HEXTORAW(REPLACE('e4eebc99-9c0b-4ef8-bb6d-6bb9bd380a15', '-', '')) AS "Id",
        HEXTORAW(REPLACE('b1eebc99-9c0b-4ef8-bb6d-6bb9bd380a12', '-', '')) AS "TenantId",
        'Tony Stark' AS "FullName", 'tony@stark.com' AS "Email",
        '$2a$11$Z.9.3o3.F6E.w.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q.s.q' AS "PasswordHash", 1 AS "IsActive"
    FROM DUAL
) s ON (u."Id" = s."Id")
WHEN NOT MATCHED THEN
    INSERT ("Id", "TenantId", "FullName", "Email", "PasswordHash", "IsActive")
    VALUES (s."Id", s."TenantId", s."FullName", s."Email", s."PasswordHash", s."IsActive");
/
