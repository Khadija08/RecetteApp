using Microsoft.EntityFrameworkCore;
using RecetteApp.Core.Enums;
using RecetteApp.Core.Interfaces;
using RecetteApp.Core.Models;
using RecetteApp.Data;

namespace RecetteApp.Services;

public class RecetteService : IRecetteService
{
    private readonly AppDbContext _ctx;

    public RecetteService(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<Recette>> GetAllAsync()
    {
        return await _ctx.Recettes
            .Include(r => r.RecetteIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .OrderByDescending(r => r.DateCreation)
            .ToListAsync();
    }

    public async Task<Recette?> GetByIdAsync(int id)
    {
        return await _ctx.Recettes
            .Include(r => r.RecetteIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task CreateAsync(Recette recette)
    {
        recette.DateCreation = DateTime.Now;
        _ctx.Recettes.Add(recette);
        await _ctx.SaveChangesAsync();
    }

    public async Task UpdateAsync(Recette recette)
    {
        // 1. Mettre à jour les propriétés simples
        var existing = await _ctx.Recettes
            .FirstOrDefaultAsync(r => r.Id == recette.Id);

        if (existing is null) return;

        existing.Nom = recette.Nom;
        existing.Description = recette.Description;
        existing.NbPersonnes = recette.NbPersonnes;
        existing.Categorie = recette.Categorie;
        existing.TypeCuisine = recette.TypeCuisine;
        await _ctx.SaveChangesAsync();

        // 2. Supprimer les anciens ingrédients
        await _ctx.RecetteIngredients
            .Where(ri => ri.RecetteId == recette.Id)
            .ExecuteDeleteAsync();

        // 3. Vider le tracker complètement
        _ctx.ChangeTracker.Clear();

        // 4. Ajouter les nouveaux ingrédients avec SQL direct
        foreach (var ri in recette.RecetteIngredients)
        {
            _ctx.Database.ExecuteSqlRaw(
                "INSERT INTO RecetteIngredients (RecetteId, IngredientId, Quantite) VALUES ({0}, {1}, {2})",
                recette.Id, ri.IngredientId, ri.Quantite);
        }
    }

    public async Task DeleteAsync(int id)
    {
        var recette = await _ctx.Recettes
            .Include(r => r.RecetteIngredients)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recette is null) return;

        _ctx.RecetteIngredients.RemoveRange(recette.RecetteIngredients);
        _ctx.Recettes.Remove(recette);
        await _ctx.SaveChangesAsync();
    }

    public async Task<List<Recette>> SearchAsync(string? searchTerm, Categorie? categorie, TypeCuisine? typeCuisine)
    {
        var query = _ctx.Recettes
            .Include(r => r.RecetteIngredients)
                .ThenInclude(ri => ri.Ingredient)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(r => r.Nom.Contains(searchTerm) ||
                                     (r.Description != null && r.Description.Contains(searchTerm)));

        if (categorie.HasValue)
            query = query.Where(r => r.Categorie == categorie.Value);

        if (typeCuisine.HasValue)
            query = query.Where(r => r.TypeCuisine == typeCuisine.Value);

        return await query.OrderByDescending(r => r.DateCreation).ToListAsync();
    }
}
