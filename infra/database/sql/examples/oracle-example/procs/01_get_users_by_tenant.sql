-- File: 01_get_users_by_tenant.sql
-- Description: Creates a function to retrieve all users for a specific tenant for Oracle.

CREATE OR REPLACE FUNCTION get_users_by_tenant (
    p_tenant_id IN RAW
) RETURN SYS_REFCURSOR
AS
    p_result SYS_REFCURSOR;
BEGIN
    OPEN p_result FOR
        SELECT
            "Id",
            "FullName",
            "Email",
            "IsActive"
        FROM
            "Users"
        WHERE
            "TenantId" = p_tenant_id;
    RETURN p_result;
END;
/
