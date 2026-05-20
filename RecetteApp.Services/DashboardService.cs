using Microsoft.EntityFrameworkCore;
using RecetteApp.Core.DTOs;
using RecetteApp.Core.Interfaces;
using RecetteApp.Data;

namespace RecetteApp.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _ctx;

    public DashboardService(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var recettes = await _ctx.Recettes
            .Include(r => r.RecetteIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .ToListAsync();

        var totalIngredients = await _ctx.Ingredients.CountAsync();

        var dto = new DashboardDto
        {
            TotalRecettes    = recettes.Count,
            TotalIngredients = totalIngredients,

            MoyenneCalParPersonne = recettes.Any()
                ? Math.Round(recettes.Average(r => r.CaloriesParPersonne), 1)
                : 0,

            CaloriesTotalesMax = recettes.Any()
                ? recettes.Max(r => r.CaloriesTotal)
                : 0,

            // Répartition par catégorie
            ParCategorie = recettes
                .GroupBy(r => r.Categorie.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),

            // Répartition par type de cuisine
            ParTypeCuisine = recettes
                .GroupBy(r => r.TypeCuisine.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),

            // Calories moyennes par catégorie
            CalMoyParCategorie = recettes
                .GroupBy(r => r.Categorie.ToString())
                .ToDictionary(
                    g => g.Key,
                    g => Math.Round(g.Average(r => r.CaloriesParPersonne), 1)),

            // Top 5 recettes les plus caloriques
            Top5RecettesCaloriques = recettes
                .OrderByDescending(r => r.CaloriesParPersonne)
                .Take(5)
                .Select(r => new RecetteCalDto
                {
                    Nom                = r.Nom,
                    CaloriesParPersonne = r.CaloriesParPersonne,
                    Categorie          = r.Categorie.ToString()
                })
                .ToList()
        };

        return dto;
    }
}
