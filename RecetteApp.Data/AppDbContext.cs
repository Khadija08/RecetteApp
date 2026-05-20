using Microsoft.EntityFrameworkCore;
using RecetteApp.Core.Enums;
using RecetteApp.Core.Models;

namespace RecetteApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Recette> Recettes => Set<Recette>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<RecetteIngredient> RecetteIngredients => Set<RecetteIngredient>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Clé composite pour la table de liaison
        builder.Entity<RecetteIngredient>()
            .HasKey(ri => new { ri.RecetteId, ri.IngredientId });

        builder.Entity<RecetteIngredient>()
            .HasOne(ri => ri.Recette)
            .WithMany(r => r.RecetteIngredients)
            .HasForeignKey(ri => ri.RecetteId);

        builder.Entity<RecetteIngredient>()
            .HasOne(ri => ri.Ingredient)
            .WithMany(i => i.RecetteIngredients)
            .HasForeignKey(ri => ri.IngredientId);

        // Seed data — Ingrédients
        builder.Entity<Ingredient>().HasData(
            new Ingredient { Id = 1,  Nom = "Farine",         CaloriesParUnite = 3.64, Unite = "g" },
            new Ingredient { Id = 2,  Nom = "Oeuf",           CaloriesParUnite = 78.0, Unite = "unité" },
            new Ingredient { Id = 3,  Nom = "Huile d'olive",  CaloriesParUnite = 8.84, Unite = "ml" },
            new Ingredient { Id = 4,  Nom = "Tomate",         CaloriesParUnite = 0.18, Unite = "g" },
            new Ingredient { Id = 5,  Nom = "Poulet",         CaloriesParUnite = 1.65, Unite = "g" },
            new Ingredient { Id = 6,  Nom = "Pâtes",          CaloriesParUnite = 3.71, Unite = "g" },
            new Ingredient { Id = 7,  Nom = "Lait",           CaloriesParUnite = 0.61, Unite = "ml" },
            new Ingredient { Id = 8,  Nom = "Sucre",          CaloriesParUnite = 3.87, Unite = "g" },
            new Ingredient { Id = 9,  Nom = "Oignon",         CaloriesParUnite = 0.40, Unite = "g" },
            new Ingredient { Id = 10, Nom = "Harissa",        CaloriesParUnite = 0.50, Unite = "g" },
            new Ingredient { Id = 11, Nom = "Pomme de terre", CaloriesParUnite = 0.77, Unite = "g" },
            new Ingredient { Id = 12, Nom = "Thon en boîte",  CaloriesParUnite = 1.32, Unite = "g" }
        );

        // Seed data — Recettes
        builder.Entity<Recette>().HasData(
            new Recette { Id = 1, Nom = "Brik au thon",       NbPersonnes = 4, Categorie = Categorie.Dejeuner,      TypeCuisine = TypeCuisine.Tunisienne,     Description = "Recette traditionnelle tunisienne",    DateCreation = new DateTime(2024,1,1) },
            new Recette { Id = 2, Nom = "Pâtes à la tomate",  NbPersonnes = 2, Categorie = Categorie.Diner,         TypeCuisine = TypeCuisine.Italienne,      Description = "Simple et rapide",                     DateCreation = new DateTime(2024,1,2) },
            new Recette { Id = 3, Nom = "Poulet rôti",        NbPersonnes = 4, Categorie = Categorie.Dejeuner,      TypeCuisine = TypeCuisine.Francaise,      Description = "Classique du dimanche",                DateCreation = new DateTime(2024,1,3) },
            new Recette { Id = 4, Nom = "Salade tunisienne",  NbPersonnes = 2, Categorie = Categorie.PetitDejeuner, TypeCuisine = TypeCuisine.Tunisienne,     Description = "Fraîche et légère",                    DateCreation = new DateTime(2024,1,4) },
            new Recette { Id = 5, Nom = "Crêpes sucrées",     NbPersonnes = 4, Categorie = Categorie.Dessert,       TypeCuisine = TypeCuisine.Francaise,      Description = "Dessert classique",                    DateCreation = new DateTime(2024,1,5) }
        );

        // Seed data — RecetteIngredients
        builder.Entity<RecetteIngredient>().HasData(
            // Brik au thon
            new RecetteIngredient { RecetteId = 1, IngredientId = 2,  Quantite = 4 },
            new RecetteIngredient { RecetteId = 1, IngredientId = 12, Quantite = 200 },
            new RecetteIngredient { RecetteId = 1, IngredientId = 9,  Quantite = 50 },
            // Pâtes à la tomate
            new RecetteIngredient { RecetteId = 2, IngredientId = 6,  Quantite = 200 },
            new RecetteIngredient { RecetteId = 2, IngredientId = 4,  Quantite = 150 },
            new RecetteIngredient { RecetteId = 2, IngredientId = 3,  Quantite = 20 },
            // Poulet rôti
            new RecetteIngredient { RecetteId = 3, IngredientId = 5,  Quantite = 800 },
            new RecetteIngredient { RecetteId = 3, IngredientId = 3,  Quantite = 30 },
            new RecetteIngredient { RecetteId = 3, IngredientId = 9,  Quantite = 100 },
            // Salade tunisienne
            new RecetteIngredient { RecetteId = 4, IngredientId = 4,  Quantite = 200 },
            new RecetteIngredient { RecetteId = 4, IngredientId = 9,  Quantite = 80 },
            new RecetteIngredient { RecetteId = 4, IngredientId = 3,  Quantite = 15 },
            // Crêpes sucrées
            new RecetteIngredient { RecetteId = 5, IngredientId = 1,  Quantite = 250 },
            new RecetteIngredient { RecetteId = 5, IngredientId = 2,  Quantite = 3 },
            new RecetteIngredient { RecetteId = 5, IngredientId = 7,  Quantite = 300 },
            new RecetteIngredient { RecetteId = 5, IngredientId = 8,  Quantite = 50 }
        );
    }
}
