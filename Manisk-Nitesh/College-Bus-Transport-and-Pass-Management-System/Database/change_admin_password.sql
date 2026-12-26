-- Group 4: change only the existing demo administrator password to admin123.
-- Run this once against (localdb)\MSSQLLocalDB.
-- Do not rerun Database/setup.sql or drop/recreate CampusTransitDB.
-- Stored password: PBKDF2-HMAC-SHA256, 200000 iterations, unique random salt.
-- DEMONSTRATION ONLY: admin123 is weak and must never be used on a public deployment.
USE CampusTransitDB;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username=N'admin' AND IsActive=1)
BEGIN
    THROW 50001, 'Active admin user not found. Password was not changed.', 1;
END;
GO
UPDATE dbo.Users
SET PasswordHash=0x318324D0BE3A620292001A16C46A05F0E3C15294FC78F218834D5BB60E83D35F,
    PasswordSalt=0xFB664093DFFCD46C6524B1FA98B7B40A,
    Iterations=200000
WHERE Username=N'admin' AND IsActive=1;
GO
PRINT N'Demo administrator password changed. Username: admin; password: admin123';
GO
