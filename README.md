# TP3 — Relations, Seed Data, deux DbContext et MongoDB

Prérequis : SDK .NET 10, SQL Server LocalDB, MongoDB (optionnel, pour les avis).

```powershell
dotnet tool restore
dotnet ef database update --context ApplicationDbContext --project AspCoreFirstApp
dotnet ef database update --context RentalDbContext --project AspCoreFirstApp
dotnet run --project AspCoreFirstApp
```
