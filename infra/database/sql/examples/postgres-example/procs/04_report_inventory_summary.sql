-- File: 04_report_inventory_summary.sql
-- Description: Creates a function to generate a simple inventory summary report for a given tenant.

CREATE OR REPLACE FUNCTION report_inventory_summary(tenant_uuid UUID)
RETURNS TABLE (
    "TenantId" UUID,
    "TenantName" VARCHAR,
    "TotalUniqueItems" BIGINT,
    "TotalStockQuantity" BIGINT
) AS $$
BEGIN
    RETURN QUERY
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
        t."Id" = tenant_uuid
    GROUP BY
        t."Id", t."Name";
END;
$$ LANGUAGE plpgsql;
