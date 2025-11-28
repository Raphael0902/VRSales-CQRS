-- File: 02_deactivate_user.sql
-- Description: Creates a function to deactivate a user and return their status.

CREATE OR REPLACE FUNCTION deactivate_user(user_uuid UUID)
RETURNS BOOLEAN AS $$
DECLARE
    final_status BOOLEAN;
BEGIN
    UPDATE "Users"
    SET "IsActive" = FALSE,
        "UpdatedAt" = NOW()
    WHERE "Id" = user_uuid
    RETURNING "IsActive" INTO final_status;

    RETURN final_status;
END;
$$ LANGUAGE plpgsql;
