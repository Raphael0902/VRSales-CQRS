-- File: 02_deactivate_user.sql
-- Description: Creates a stored procedure to deactivate a user for MySQL.

DELIMITER $$

CREATE PROCEDURE `deactivate_user`(IN user_uuid CHAR(36))
BEGIN
    UPDATE `Users`
    SET
        `IsActive` = 0,
        `UpdatedAt` = CURRENT_TIMESTAMP(6)
    WHERE
        `Id` = user_uuid;

    SELECT `IsActive` FROM `Users` WHERE `Id` = user_uuid;
END$$

DELIMITER ;
