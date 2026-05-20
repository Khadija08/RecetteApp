# RecetteApp — Guide de démarrage

## Structure du projet
```
RecetteApp/
├── RecetteApp.Core/        ← Modèles, Interfaces, DTOs, Enums
├── RecetteApp.Data/        ← AppDbContext + Migrations
├── RecetteApp.Services/    ← Logique métier (RecetteService, etc.)
└── RecetteApp.UI/          ← Blazor Server (Pages + Shared)
```

## ⚠️ IMPORTANT — Passer de Blazor WASM à Blazor Server

Votre projet actuel est en Blazor WASM. EF Core ne fonctionne PAS en WASM.
Il faut recréer le projet UI en Blazor Server :

```bash
# Supprimer l'ancien projet UI
rd /s /q RecetteApp.UI

# Créer un projet Blazor Server
dotnet new blazorserver -n RecetteApp.UI

# Ré-ajouter à la solution
dotnet sln add RecetteApp.UI

# Ré-ajouter les références
dotnet add RecetteApp.UI reference RecetteApp.Core
dotnet add RecetteApp.UI reference RecetteApp.Data
dotnet add RecetteApp.UI reference RecetteApp.Services

# Installer les packages dans UI
dotnet add RecetteApp.UI package Microsoft.EntityFrameworkCore.SqlServer
dotnet add RecetteApp.UI package Microsoft.EntityFrameworkCore.Design
```

## Commandes Migration EF Core

```bash
# Installer l'outil EF (une seule fois)
dotnet tool install --global dotnet-ef

# Créer la première migration
dotnet ef migrations add InitialCreate --project RecetteApp.Data --startup-project RecetteApp.UI

# Appliquer la migration (crée la base de données)
dotnet ef database update --project RecetteApp.Data --startup-project RecetteApp.UI
```

## Lancer l'application

```bash
dotnet run --project RecetteApp.UI
```

Ouvrir http://localhost:5000 dans le navigateur.
