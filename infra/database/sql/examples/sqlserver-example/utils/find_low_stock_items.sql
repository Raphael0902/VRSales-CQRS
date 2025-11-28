-- File: find_low_stock_items.sql
-- Description: A utility script to find all items with a stock quantity below a certain threshold.
-- This is an ad-hoc query and does not create a permanent procedure.

-- Define the threshold for what is considered "low stock"
DECLARE @LowStockThreshold INT = 20;

PRINT 'Finding all items with stock quantity < ' + CAST(@LowStockThreshold AS NVARCHAR(10));

-- The actual query
SELECT
    t.Name AS TenantName,
    i.Name AS ItemName,
    i.Sku,
    i.Quantity
FROM
    Items i
JOIN
    Tenants t ON i.TenantId = t.Id
WHERE
    i.Quantity < @LowStockThreshold
    AND i.IsDeleted = 0
ORDER BY
    t.Name, i.Quantity ASC;
