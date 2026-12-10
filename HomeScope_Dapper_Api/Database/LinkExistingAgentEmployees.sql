-- Run in DbDapperHomeScope. Existing account passwords and Product.EmployeeID values are preserved.
-- New accounts cannot sign in until their passwords are initialized with tools/PanelAccountSetup.
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'DbDapperHomeScope'
    THROW 50001, 'Select the DbDapperHomeScope database before running this script.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM dbo.AppRole WHERE RoleID = 1 AND RoleName = N'Admin')
       OR NOT EXISTS (SELECT 1 FROM dbo.AppRole WHERE RoleID = 2 AND RoleName = N'Agent')
        THROW 50002, 'Expected roles: 1 = Admin and 2 = Agent.', 1;

    DECLARE @Links TABLE
    (
        EmployeeID int PRIMARY KEY,
        ExpectedName nvarchar(50) NOT NULL,
        UserName nvarchar(50) UNIQUE NOT NULL
    );

    INSERT @Links (EmployeeID, ExpectedName, UserName)
    VALUES (1, N'Emma Reed', N'emma.reed'),
           (2, N'Daniel Brooks', N'daniel.brooks'),
           (3, N'Olivia Hayes', N'olivia.hayes');

    IF EXISTS (
        SELECT 1 FROM @Links l LEFT JOIN dbo.Employee e WITH (UPDLOCK, HOLDLOCK)
            ON e.EmployeeID = l.EmployeeID
        WHERE e.EmployeeID IS NULL OR e.Name IS NULL OR e.Name <> l.ExpectedName
    )
        THROW 50003, 'An employee ID/name differs from the reviewed mapping. Nothing was changed.', 1;

    IF EXISTS (
        SELECT u.UserName FROM @Links l JOIN dbo.AppUser u WITH (UPDLOCK, HOLDLOCK) ON u.UserName = l.UserName
        GROUP BY u.UserName HAVING COUNT(*) > 1
    )
        THROW 50007, 'A requested username is not unique. Nothing was changed.', 1;

    IF EXISTS (
        SELECT 1 FROM @Links l JOIN dbo.AppUser u WITH (UPDLOCK, HOLDLOCK) ON u.UserName = l.UserName
        WHERE u.UserRole IS NULL OR u.UserRole <> 2 OR u.Name IS NULL OR u.Name <> l.ExpectedName
    )
        THROW 50004, 'A requested username belongs to a different account or role. Nothing was changed.', 1;

    IF EXISTS (
        SELECT 1 FROM @Links l JOIN dbo.Employee e ON e.EmployeeID = l.EmployeeID
        LEFT JOIN dbo.AppUser u ON u.UserID = e.UserID
        WHERE e.UserID IS NOT NULL AND (u.UserName IS NULL OR u.UserName <> l.UserName)
    )
        THROW 50005, 'An employee is already linked to another account. Nothing was changed.', 1;

    IF EXISTS (
        SELECT 1 FROM @Links l JOIN dbo.AppUser u ON u.UserName = l.UserName
        JOIN dbo.Employee e ON e.UserID = u.UserID
        WHERE e.EmployeeID <> l.EmployeeID
    )
        THROW 50006, 'An account is already linked to another employee. Nothing was changed.', 1;

    INSERT dbo.AppUser (UserName, PasswordHash, Name, Email, UserRole)
    SELECT l.UserName, NULL, e.Name, e.Mail, 2
    FROM @Links l JOIN dbo.Employee e ON e.EmployeeID = l.EmployeeID
    WHERE NOT EXISTS (SELECT 1 FROM dbo.AppUser u WITH (UPDLOCK, HOLDLOCK) WHERE u.UserName = l.UserName);

    UPDATE e SET UserID = u.UserID
    FROM dbo.Employee e JOIN @Links l ON l.EmployeeID = e.EmployeeID
    JOIN dbo.AppUser u ON u.UserName = l.UserName AND u.UserRole = 2
    WHERE e.UserID IS NULL;

    COMMIT TRANSACTION;

    SELECT e.EmployeeID, e.Name, u.UserID, u.UserName, u.UserRole, r.RoleName, e.Status,
        CASE WHEN NULLIF(u.PasswordHash, N'') IS NULL THEN N'Password setup required' ELSE N'Password already set' END AS PasswordState,
        (SELECT COUNT(*) FROM dbo.Product p WHERE p.EmployeeID = e.EmployeeID) AS ListingCount
    FROM @Links l JOIN dbo.Employee e ON e.EmployeeID = l.EmployeeID
    JOIN dbo.AppUser u ON u.UserID = e.UserID JOIN dbo.AppRole r ON r.RoleID = u.UserRole
    ORDER BY e.EmployeeID;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
