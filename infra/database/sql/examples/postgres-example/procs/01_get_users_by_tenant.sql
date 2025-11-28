-- File: 01_get_users_by_tenant.sql
-- Description: Creates a function to retrieve all users for a specific tenant.

CREATE OR REPLACE FUNCTION get_users_by_tenant(tenant_uuid UUID)
RETURNS TABLE (
    "Id" UUID,
    "FullName" VARCHAR,
    "Email" VARCHAR,
    "IsActive" BOOLEAN
) AS $$
BEGIN
    RETURN QUERY
    SELECT
        u."Id",
        u."FullName",
        u."Email",
        u."IsActive"
    FROM
        "Users" u
    WHERE
        u."TenantId" = tenant_uuid;
END;
$$ LANGUAGE plpgsql;
