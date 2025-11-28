-- File: 02_deactivate_user.sql
-- Description: Creates a stored procedure to deactivate a user for DB2.

CREATE OR REPLACE PROCEDURE DEACTIVATE_USER (
    IN p_user_id VARCHAR(36) FOR BIT DATA
)
LANGUAGE SQL
BEGIN
    UPDATE "Users"
    SET
        "IsActive" = 0,
        "UpdatedAt" = CURRENT TIMESTAMP
    WHERE
        "Id" = p_user_id;
END@
