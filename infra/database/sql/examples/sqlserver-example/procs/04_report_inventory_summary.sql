-- File: 04_report_inventory_summary.sql
-- Description: Creates a stored procedure to generate a simple inventory summary report for a given tenant.

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ReportInventorySummary' and xtype='P')
BEGIN
    EXEC('
    CREATE PROCEDURE ReportInventorySummary
        @TenantId UNIQUEIDENTIFIER
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT
            t.Id AS TenantId,
            t.Name AS TenantName,
            COUNT(i.Id) AS TotalUniqueItems,
            SUM(CAST(i.Quantity AS BIGINT)) AS TotalStockQuantity
        FROM
            Tenants t
        LEFT JOIN
            Items i ON t.Id = i.TenantId
        WHERE
            t.Id = @TenantId
        GROUP BY
            t.Id, t.Name;
    END
    ');
END;
