-- File: 02_deactivate_user.sql
-- Description: Creates a stored procedure to deactivate a user.

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DeactivateUser' and xtype='P')
BEGIN
    EXEC('
    CREATE PROCEDURE DeactivateUser
        @UserId UNIQUEIDENTIFIER
    AS
    BEGIN
        SET NOCOUNT ON;

        UPDATE Users
        SET IsActive = 0,
            UpdatedAt = SYSDATETIMEOFFSET()
        WHERE Id = @UserId;

        SELECT IsActive FROM Users WHERE Id = @UserId;
    END
    ');
END;
