# MovieRental (TP4)

Prérequis : .NET 10 SDK, SQL Server (port 64305, voir `appsettings.json`), MongoDB local, `dotnet-ef`.

```bash
cd MovieRental
dotnet restore

# Mot de passe admin : jamais dans le code ni dans appsettings.json
dotnet user-secrets set "AdminAccount:Password" "UnMotDePasse1"

dotnet ef database update --context CatalogDbContext
dotnet ef database update --context RentalDbContext
dotnet ef database update --context AppIdentityDbContext

dotnet run --launch-profile https
```

Sans User Secrets : variable d'environnement `AdminAccount__Password`.
Compte administrateur : `admin@movierental.local` (modifiable dans `appsettings.json`).
