-- File: find_low_stock_items.sql
-- Description: A utility script to find all items with a stock quantity below a certain threshold.
-- This is an ad-hoc query and does not create a permanent function.

-- Define the threshold for what is considered "low stock"
-- Using a variable for easy modification.
DO $$
DECLARE
    low_stock_threshold INT := 20;
BEGIN
    RAISE NOTICE 'Finding all items with stock quantity < %', low_stock_threshold;
END $$;

-- The actual query
SELECT
    t."Name" AS "TenantName",
    i."Name" AS "ItemName",
    i."Sku",
    i."Quantity"
FROM
    "Items" i
JOIN
    "Tenants" t ON i."TenantId" = t."Id"
WHERE
    i."Quantity" < 20
    AND i."IsDeleted" = FALSE
ORDER BY
    t."Name", i."Quantity" ASC;
