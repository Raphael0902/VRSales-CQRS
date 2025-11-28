-- File: 04_report_inventory_summary.sql
-- Description: Creates a procedure to generate an inventory summary report for a tenant for DB2.

CREATE OR REPLACE PROCEDURE REPORT_INVENTORY_SUMMARY (
    IN p_tenant_id VARCHAR(36) FOR BIT DATA
)
DYNAMIC RESULT SETS 1
LANGUAGE SQL
BEGIN
    DECLARE c1 CURSOR WITH RETURN TO CALLER FOR
        SELECT
            t."Id" AS "TenantId",
            t."Name" AS "TenantName",
            COUNT(i."Id") AS "TotalUniqueItems",
            SUM(i."Quantity") AS "TotalStockQuantity"
        FROM
            "Tenants" t
        LEFT JOIN
            "Items" i ON t."Id" = i."TenantId"
        WHERE
            t."Id" = p_tenant_id
        GROUP BY
            t."Id", t."Name";

    OPEN c1;
END@
