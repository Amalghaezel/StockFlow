IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
<<    WHERE [MigrationId] = N'20261216101034_InitialCreate')
BEGIN
    CREATE TABLE [Products] (
        [Id] int NOT NULL IDENTITY,
        [Sku] nvarchar(20) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        [Price] decimal(18,2) NOT NULL,
        [Quantity] int NOT NULL,
        [ReorderLevel] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
<<    WHERE [MigrationId] = N'20261216101034_InitialCreate')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'IsActive', N'Name', N'Price', N'Quantity', N'ReorderLevel', N'Sku', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] ON;
    EXEC(N'INSERT INTO [Products] ([Id], [CreatedAt], [Description], [IsActive], [Name], [Price], [Quantity], [ReorderLevel], [Sku], [UpdatedAt])
    VALUES (1, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(1 AS bit), N''Clavier mÃ©canique'', 189.9, 25, 5, N''PRD-001'', NULL),
    (2, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(1 AS bit), N''Souris sans fil'', 59.0, 3, 5, N''PRD-002'', NULL),
    (3, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(1 AS bit), N''Ã‰cran 27 pouces'', 899.0, 8, 5, N''PRD-003'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'IsActive', N'Name', N'Price', N'Quantity', N'ReorderLevel', N'Sku', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
<<    WHERE [MigrationId] = N'20261216101034_InitialCreate')
BEGIN
    CREATE UNIQUE INDEX [IX_Products_Sku] ON [Products] ([Sku]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
<<    WHERE [MigrationId] = N'20261216101034_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216101034_InitialCreate', N'10.0.16');END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
<<    WHERE [MigrationId] = N'20261216112913_AddProductBarcode')
BEGIN
    ALTER TABLE [Products] ADD [Barcode] nvarchar(50) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
<<    WHERE [MigrationId] = N'20261216112913_AddProductBarcode')
BEGIN
    EXEC(N'UPDATE [Products] SET [Barcode] = N''BCD-001''
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
<<    WHERE [MigrationId] = N'20261216112913_AddProductBarcode')
BEGIN
    EXEC(N'UPDATE [Products] SET [Barcode] = N''BCD-002''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
<<    WHERE [MigrationId] = N'20261216112913_AddProductBarcode')
BEGIN
    EXEC(N'UPDATE [Products] SET [Barcode] = N''BCD-003''
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
<<    WHERE [MigrationId] = N'20261216112913_AddProductBarcode'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216112913_AddProductBarcode', N'10.0.16');END;

COMMIT;
GO

