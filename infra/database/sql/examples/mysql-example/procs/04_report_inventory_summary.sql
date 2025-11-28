-- File: 04_report_inventory_summary.sql
-- Description: Creates a stored procedure to generate an inventory summary report for a tenant for MySQL.

DELIMITER $$

CREATE PROCEDURE `report_inventory_summary`(IN tenant_uuid CHAR(36))
BEGIN
    SELECT
        t.`Id` AS `TenantId`,
        t.`Name` AS `TenantName`,
        COUNT(i.`Id`) AS `TotalUniqueItems`,
        SUM(i.`Quantity`) AS `TotalStockQuantity`
    FROM
        `Tenants` t
    LEFT JOIN
        `Items` i ON t.`Id` = i.`TenantId`
    WHERE
        t.`Id` = tenant_uuid
    GROUP BY
        t.`Id`, t.`Name`;
END$$

DELIMITER ;
