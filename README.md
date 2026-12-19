# TP2 — Entity Framework Core & CRUD

Suite du TP1 (`AspCoreFirstApp`, ASP.NET Core MVC, .NET 10) : les listes statiques sont remplacées
par une base SQL Server gérée en **Code First** avec EF Core 10, puis un second `DbContext`
(location) et une base **MongoDB** (avis clients) sont ajoutés.

## Lancer le projet

Prérequis :
- SDK .NET 10 ;
- **SQL Server Express LocalDB** (`(localdb)\mssqllocaldb`) : installé avec Visual Studio
  (charge de travail « Stockage et traitement des données ») ou avec l'installeur SQL Server Express
  (option *LocalDB*) ;
- **MongoDB** sur `mongodb://localhost:27017` (MongoDB Community Server, ou
  `docker run -d -p 27017:27017 --name mongo mongo`). Sans MongoDB, l'application fonctionne :
  seule la page des avis affiche un message d'erreur.

```powershell
cd C:\Users\MSI\Desktop\tp2
dotnet tool restore                      # outil dotnet-ef 10.0.15 (manifeste local dotnet-tools.json)
dotnet ef database update --context ApplicationDbContext --project AspCoreFirstApp   # crée CinemaDb
dotnet ef database update --context RentalDbContext --project AspCoreFirstApp        # crée RentalDb
dotnet run --project AspCoreFirstApp
```

Ensuite, la page d'accueil liste un lien de test pour chaque partie du TP.

Dans la console du gestionnaire de packages de Visual Studio, l'équivalent est
`Update-Database -Context ApplicationDbContext` puis `Update-Database -Context RentalDbContext`.

## Correspondance énoncé → code

| Partie | Fichiers |
|---|---|
| Modèles (`Nullable` activé) | `Models/Movie.cs`, `Models/Genre.cs`, `Models/Customer.cs` |
| I.1 Packages NuGet | `AspCoreFirstApp.csproj` (EF Core, Design, SqlServer, Tools **10.0.15** : la 11.x exige .NET 11) |
| I.2 Chaîne de connexion | `appsettings.json` (`DefaultConnection` → CinemaDb) |
| I.3 Classe de contexte | `Data/ApplicationDbContext.cs` |
| I.4 Enregistrement du service | `Program.cs` (`AddDbContext<ApplicationDbContext>`) |
| I.5 Migration `InitialCreate` | `Migrations/…_InitialCreate.cs` |
| I.6 Seed, migration `SeedGenres` | `OnModelCreating` + `Migrations/…_SeedGenres.cs` |
| II MovieController (Index, Details en base) | `Controllers/MovieController.cs` |
| II GenreController + vues Index/Create | `Controllers/GenreController.cs`, `Views/Genre/*` |
| C'est à vous 1 : relation Genre–Movie | `Movie.GenreId`/`Movie.Genre`, `Genre.Movies`, migration `AddGenreToMovie` |
| C'est à vous 2 : CRUD complet de Movie | `MovieController` (Index, Details, Create, Edit, Delete), `Views/Movie/*` |
| C'est à vous 3 : tri et pagination | `MovieController.Index(sortOrder, page, pageSize)`, `ViewModels/PaginatedList.cs` |
| Avancé 1 : second DbContext | `Data/RentalDbContext.cs`, `Models/Rental.cs`, `Controllers/RentalController.cs`, migrations `AddIsAvailableToMovie` et `Migrations/Rental/…_InitialRental` |
| Avancé 2 : MongoDB | `Models/MovieReview.cs`, `Services/ReviewService.cs`, `Controllers/ReviewController.cs`, `Views/Review/Index.cshtml` |

Migrations du catalogue (`ApplicationDbContext`), dans l'ordre :

1. `InitialCreate` : tables `Movies` et `Genres` (Id, Name).
2. `SeedGenres` : Action, Drame, Comédie.
3. `AddGenreToMovie` : colonne `GenreId`, index et clé étrangère vers `Genres`.
4. `SeedMovies` : 12 films (dont les 4 du TP1). Ce n'est pas demandé par l'énoncé, mais il en faut plus de 5 pour tester la pagination.
5. `AddIsAvailableToMovie` : colonne `IsAvailable`.

Les migrations du contexte de location sont rangées à part (`--output-dir Migrations/Rental`).
Avec deux contextes, l'option `--context` devient obligatoire pour chaque commande `dotnet ef`.

Deux migrations générées ont été **corrigées à la main** (c'est commenté dans le code) :
- `AddGenreToMovie` : EF propose `defaultValue: 0` pour `GenreId`. S'il existe déjà des films,
  la clé étrangère échoue car le genre 0 n'existe pas. J'ai mis `1` (Action, créé par SeedGenres).
- `AddIsAvailableToMovie` : EF propose `defaultValue: false`. Les films créés auparavant
  deviendraient « non disponibles » (l'initialiseur `= true` du C# n'existe pas côté SQL). J'ai mis `true`.

Les vues Create, Edit, Delete, Index (Genre) suivent le format produit par le scaffolding de
Visual Studio (modèles *List*, *Create*, *Edit*, *Delete*), traduit en français.

## Ce qu'EF Core envoie réellement à la base

En développement, le SQL est affiché dans la console : catégorie
`Microsoft.EntityFrameworkCore.Database.Command` dans `appsettings.Development.json`, plus
`EnableSensitiveDataLogging()` pour voir la valeur des paramètres. Les scripts complets des migrations
sont dans `sql/CinemaDb.sql` et `sql/RentalDb.sql` (générés avec `dotnet ef migrations script`).

| Code C# | SQL envoyé |
|---|---|
| `_db.Movies.AsNoTracking().Include(m => m.Genre)` + tri + `Skip/Take` | `SELECT COUNT(*)…` puis `SELECT … FROM [Movies] INNER JOIN [Genres] … ORDER BY … OFFSET @p ROWS FETCH NEXT @n ROWS ONLY` |
| `_db.Movies.Add(movie); SaveChangesAsync()` | `INSERT INTO [Movies] ([GenreId], [IsAvailable], [Name]) OUTPUT INSERTED.[Id] VALUES (…)` |
| Edit : `TryUpdateModelAsync(movie, "", m => m.Name, m => m.GenreId)` | `UPDATE [Movies] SET [GenreId] = @p0, [Name] = @p1 WHERE [Id] = @p2`, limité aux colonnes modifiées et rien du tout si aucun changement |
| `_db.Movies.Remove(movie)` | `DELETE FROM [Movies] WHERE [Id] = @p0` |
| Tant qu'on compose un `IQueryable` | rien : la requête part au `ToListAsync()` / `CountAsync()` (exécution différée) |

Sécurité :
- `[ValidateAntiForgeryToken]` protège contre le CSRF : un POST sans jeton est rejeté (400). Le jeton est inséré par `<form asp-action>`.
- La protection XSS vient de l'encodage HTML par défaut de Razor.
- `[Bind("Name,GenreId")]` en Create et `TryUpdateModelAsync` avec une liste explicite de propriétés en Edit bloquent le sur-postage.
- Pour l'édition, j'ai choisi `TryUpdateModelAsync` plutôt que `Update(movie)` : un `Update` sur un objet lié par `[Bind]` remettrait `IsAvailable` à `true` à chaque modification.

## Partie avancée 1 — deux DbContext : observations

- **Configuration** : chaque contexte a sa chaîne de connexion (`DefaultConnection` → CinemaDb,
  `DefaultConnection2` → RentalDb), ses migrations, son *snapshot* et sa table
  `__EFMigrationsHistory`. Le constructeur doit prendre `DbContextOptions<TContext>` (générique),
  sinon l'injection de dépendances ne sait pas quelles options donner à quel contexte.
  `HasDefaultSchema("rental")` place `Customers` et `Rentals` dans le schéma `rental`, mais la table
  d'historique reste dans `dbo`.
- **Pas de clé étrangère entre bases** : `Rental.CustomerId` a une vraie FK (même contexte), mais
  `Rental.MovieId` n'en a pas : rien n'empêche une location de pointer vers un film supprimé.
  L'application doit vérifier elle-même. Ici, la suppression d'un film loué est refusée et la liste des
  locations affiche « film introuvable » si besoin.
- **Pas de jointure ni d'Include entre contextes** : `Include(r => r.Movie)` est impossible, et EF
  refuse une requête LINQ qui mélange deux contextes. `RentalController.Index` fait donc deux requêtes
  (une par base) puis la jointure en mémoire (dictionnaire `MovieId → Name`).
- **Pas de transaction commune** : `SaveChanges` n'est atomique qu'à l'intérieur d'un contexte.
  Louer un film fait deux écritures, l'insertion de la location (RentalDb) puis `IsAvailable = false`
  (CinemaDb), donc deux transactions. Si la seconde échoue, la première est déjà validée : il faut
  compenser à la main (supprimer la location), comme dans `RentalController.Create`. Pour une vraie
  atomicité, il faudrait soit une transaction distribuée (`TransactionScope` + MSDTC), soit mettre les
  deux contextes sur la même base et partager connexion et transaction (`Database.UseTransaction`).
- **Suivi des modifications séparé** : chaque contexte a son propre *change tracker*. Une entité chargée
  par l'un est inconnue de l'autre.

## Partie avancée 2 — MongoDB : quels changements ?

Connexion : package `MongoDB.Driver`, section `MongoDb` de `appsettings.json`, un `IMongoClient`
**singleton** (thread-safe, il gère son pool de connexions) au lieu d'un `DbContext` *scoped*, et un
`ReviewService` qui manipule la collection `reviews`.

| Aspect | SQL Server + EF Core | MongoDB |
|---|---|---|
| **Schéma** | Fixe : tables, colonnes et types définis par le modèle C# puis créés par les migrations. | Aucun schéma imposé : chaque avis est un document BSON et deux documents peuvent avoir des champs différents. Les champs inconnus de la classe C# arrivent dans `Extra` (`[BsonExtraElements]`) au lieu de provoquer une erreur. La validation se fait dans l'application (DataAnnotations sur `ReviewInput`). |
| **Outils de migration** | `dotnet ef migrations add` / `database update`, snapshot, `__EFMigrationsHistory`. | Aucun : la base `CinemaReviews` et la collection sont créées au premier `InsertOne`. Ajouter un champ ne demande aucune migration, il suffit de l'ajouter à la classe (les anciens documents ne l'ont simplement pas). Les index se créent par code (`Indexes.CreateOne`) ou dans `mongosh`. |
| **Transactions** | `SaveChanges` = une transaction ; `BeginTransaction` possible. | L'écriture d'**un** document est atomique, ce qui suffit ici (un avis = un document, tags inclus). Les transactions multi-documents existent (`StartSession` + `StartTransaction`) mais exigent un *replica set*, pas un serveur seul. Aucune transaction ne peut englober SQL Server **et** MongoDB. |
| **Relations / intégrité** | Clés étrangères, `Include`, jointures. | Pas de clé étrangère. Les tags sont **embarqués** dans le document (en SQL il faudrait une table de liaison) ; `movieId` est une simple **référence** vers SQL Server, sans contrôle d'intégrité. |
| **Requêtes** | LINQ traduit en SQL, change tracking, `SaveChanges` groupé. | API du driver (`Find`, `SortByDescending`, `InsertOneAsync`) traduite en requêtes BSON. Pas de change tracking : chaque appel part immédiatement. |
| **Identifiants** | `IDENTITY` attribué par le serveur. | `ObjectId` (`_id`) généré côté client par le driver. |
| **Outils** | Explorateur de serveurs / SSMS. | MongoDB Compass ou `mongosh`. |

Pour observer la structure variable, insérez un document avec des champs supplémentaires dans `mongosh`.
Il s'affiche sur `/Review/Index/1`, avec ses champs en plus :

```js
use CinemaReviews
db.reviews.insertOne({ movieId: 1, author: "Test", rating: 4, tags: ["culte"],
                       createdAt: new Date(), spoiler: true, watchedOn: "TV" })
```

## Vérifications effectuées

- `dotnet build` : 0 erreur, 0 avertissement.
- `dotnet ef migrations has-pending-model-changes` pour les deux contextes : aucune différence
  entre le modèle et les migrations.
- Scripts SQL générés pour les deux bases (`sql/`).
- Test d'exécution HTTP : 37 vérifications OK. Elles couvrent :
  - liste, tri et pagination ;
  - Create, Edit et Delete, y compris la validation, le refus sans jeton CSRF et le sur-postage ignoré ;
  - création d'un genre ;
  - location et retour d'un film sur les deux contextes ;
  - refus de supprimer un film loué ;
  - page des avis quand MongoDB est absent.

  Le même test a ensuite été rejoué sur la vraie configuration : SQL Server 2022 Express LocalDB
  (bases créées par `database update`) et MongoDB 9.0.8. Résultat : 39 vérifications OK, en ajoutant
  la publication et la relecture d'un avis dans MongoDB.
  Le SQL observé dans la console correspond au tableau ci-dessus.
