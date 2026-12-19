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
CREATE TABLE [Genres] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Genres] PRIMARY KEY ([Id])
);

CREATE TABLE [Movies] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Movies] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261123093535_InitialCreate', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Genres]'))
    SET IDENTITY_INSERT [Genres] ON;
INSERT INTO [Genres] ([Id], [Name])
VALUES (1, N'Action'),
(2, N'Drame'),
(3, N'Comédie');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Genres]'))
    SET IDENTITY_INSERT [Genres] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261123093552_SeedGenres', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Movies] ADD [GenreId] int NOT NULL DEFAULT 1;

CREATE INDEX [IX_Movies_GenreId] ON [Movies] ([GenreId]);

ALTER TABLE [Movies] ADD CONSTRAINT [FK_Movies_Genres_GenreId] FOREIGN KEY ([GenreId]) REFERENCES [Genres] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261123093558_AddGenreToMovie', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'GenreId', N'Name') AND [object_id] = OBJECT_ID(N'[Movies]'))
    SET IDENTITY_INSERT [Movies] ON;
INSERT INTO [Movies] ([Id], [GenreId], [Name])
VALUES (1, 1, N'Inception'),
(2, 1, N'The Matrix'),
(3, 2, N'Interstellar'),
(4, 1, N'Blade Runner 2049'),
(5, 2, N'Forrest Gump'),
(6, 3, N'Le Fabuleux Destin d''Amélie Poulain'),
(7, 3, N'Intouchables'),
(8, 1, N'Gladiator'),
(9, 2, N'Les Évadés'),
(10, 3, N'La Grande Vadrouille'),
(11, 1, N'Mad Max: Fury Road'),
(12, 3, N'Le Dîner de cons');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'GenreId', N'Name') AND [object_id] = OBJECT_ID(N'[Movies]'))
    SET IDENTITY_INSERT [Movies] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261123093604_SeedMovies', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Movies] ADD [IsAvailable] bit NOT NULL DEFAULT CAST(1 AS bit);

UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 11;
SELECT @@ROWCOUNT;


UPDATE [Movies] SET [IsAvailable] = CAST(1 AS bit)
WHERE [Id] = 12;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261123093915_AddIsAvailableToMovie', N'10.0.15');

COMMIT;
GO

