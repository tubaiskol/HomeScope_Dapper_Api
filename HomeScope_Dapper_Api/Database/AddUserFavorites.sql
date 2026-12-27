SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.UserFavorite', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserFavorite
    (
        FavoriteID int IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_UserFavorite PRIMARY KEY,
        UserID int NOT NULL
            CONSTRAINT FK_UserFavorite_AppUser FOREIGN KEY REFERENCES dbo.AppUser(UserID) ON DELETE CASCADE,
        ProductID int NOT NULL
            CONSTRAINT FK_UserFavorite_Product FOREIGN KEY REFERENCES dbo.Product(ProductID) ON DELETE CASCADE,
        CreatedAt datetime2(0) NOT NULL
            CONSTRAINT DF_UserFavorite_CreatedAt DEFAULT (SYSUTCDATETIME())
    );
END

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_UserFavorite_UserID_ProductID'
      AND object_id = OBJECT_ID(N'dbo.UserFavorite')
)
BEGIN
    CREATE UNIQUE INDEX UX_UserFavorite_UserID_ProductID
        ON dbo.UserFavorite (UserID, ProductID);
END

COMMIT TRANSACTION;
