SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.Employee', 'UserID') IS NULL
    ALTER TABLE dbo.Employee ADD UserID int NULL;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Employee_AppUser')
    EXEC('ALTER TABLE dbo.Employee WITH CHECK ADD CONSTRAINT FK_Employee_AppUser
        FOREIGN KEY (UserID) REFERENCES dbo.AppUser(UserID)');

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Employee_UserID' AND object_id = OBJECT_ID('dbo.Employee'))
    EXEC('CREATE UNIQUE INDEX UX_Employee_UserID ON dbo.Employee(UserID) WHERE UserID IS NOT NULL');

COMMIT TRANSACTION;
