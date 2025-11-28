-- File: 01_get_users_by_tenant.sql
-- Description: Creates a stored procedure to retrieve all users for a specific tenant for MySQL.

DELIMITER $$

CREATE PROCEDURE `get_users_by_tenant`(IN tenant_uuid CHAR(36))
BEGIN
    SELECT
        `Id`,
        `FullName`,
        `Email`,
        `IsActive`
    FROM
        `Users`
    WHERE
        `TenantId` = tenant_uuid;
END$$

DELIMITER ;
