-- File: 01_get_users_by_tenant.sql
-- Description: Creates a stored procedure to retrieve all users for a specific tenant.

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='GetUsersByTenant' and xtype='P')
BEGIN
    EXEC('
    CREATE PROCEDURE GetUsersByTenant
        @TenantId UNIQUEIDENTIFIER
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT
            u.Id,
            u.FullName,
            u.Email,
            u.IsActive
        FROM
            Users u
        WHERE
            u.TenantId = @TenantId;
    END
    ');
END;
