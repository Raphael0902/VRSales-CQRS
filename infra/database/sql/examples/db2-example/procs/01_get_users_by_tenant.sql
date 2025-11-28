-- File: 01_get_users_by_tenant.sql
-- Description: Creates a stored procedure to retrieve all users for a specific tenant for DB2.

CREATE OR REPLACE PROCEDURE GET_USERS_BY_TENANT (
    IN p_tenant_id VARCHAR(36) FOR BIT DATA
)
DYNAMIC RESULT SETS 1
LANGUAGE SQL
BEGIN
    DECLARE c1 CURSOR WITH RETURN TO CALLER FOR
        SELECT
            "Id",
            "FullName",
            "Email",
            "IsActive"
        FROM
            "Users"
        WHERE
            "TenantId" = p_tenant_id;

    OPEN c1;
END@
