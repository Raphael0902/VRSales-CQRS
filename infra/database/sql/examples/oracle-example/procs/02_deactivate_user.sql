-- File: 02_deactivate_user.sql
-- Description: Creates a procedure to deactivate a user for Oracle.

CREATE OR REPLACE PROCEDURE deactivate_user (
    p_user_id IN RAW
)
AS
BEGIN
    UPDATE "Users"
    SET
        "IsActive" = 0,
        "UpdatedAt" = CURRENT_TIMESTAMP
    WHERE
        "Id" = p_user_id;
    COMMIT;
END;
/
