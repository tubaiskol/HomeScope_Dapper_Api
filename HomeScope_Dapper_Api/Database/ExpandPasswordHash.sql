IF COL_LENGTH('dbo.AppUser', 'PasswordHash') BETWEEN 1 AND 1023
    ALTER TABLE dbo.AppUser ALTER COLUMN PasswordHash nvarchar(512) NULL;
