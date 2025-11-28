-- File: 04_report_inventory_summary.sql
-- Description: Creates a function to generate an inventory summary report for a tenant for Oracle.

CREATE OR REPLACE FUNCTION report_inventory_summary (
    p_tenant_id IN RAW
) RETURN SYS_REFCURSOR
AS
    p_result SYS_REFCURSOR;
BEGIN
    OPEN p_result FOR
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
    RETURN p_result;
END;
/
