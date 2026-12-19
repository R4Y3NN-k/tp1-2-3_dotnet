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
IF SCHEMA_ID(N'rental') IS NULL EXEC(N'CREATE SCHEMA [rental];');

CREATE TABLE [rental].[Customers] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([Id])
);

CREATE TABLE [rental].[Rentals] (
    [Id] int NOT NULL IDENTITY,
    [MovieId] int NOT NULL,
    [CustomerId] int NOT NULL,
    [RentedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Rentals] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Rentals_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [rental].[Customers] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[rental].[Customers]'))
    SET IDENTITY_INSERT [rental].[Customers] ON;
INSERT INTO [rental].[Customers] ([Id], [Name])
VALUES (1, N'Ali Ben Salah'),
(2, N'Sarra Trabelsi'),
(3, N'Youssef Gharbi'),
(4, N'Amira Jebali');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[rental].[Customers]'))
    SET IDENTITY_INSERT [rental].[Customers] OFF;

CREATE INDEX [IX_Rentals_CustomerId] ON [rental].[Rentals] ([CustomerId]);

CREATE INDEX [IX_Rentals_MovieId] ON [rental].[Rentals] ([MovieId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261123093921_InitialRental', N'10.0.15');

COMMIT;
GO

