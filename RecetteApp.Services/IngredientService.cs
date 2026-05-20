using Microsoft.EntityFrameworkCore;
using RecetteApp.Core.Interfaces;
using RecetteApp.Core.Models;
using RecetteApp.Data;

namespace RecetteApp.Services;

public class IngredientService : IIngredientService
{
    private readonly AppDbContext _ctx;

    public IngredientService(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<Ingredient>> GetAllAsync()
    {
        return await _ctx.Ingredients
            .OrderBy(i => i.Nom)
            .ToListAsync();
    }

    public async Task<Ingredient?> GetByIdAsync(int id)
    {
        return await _ctx.Ingredients.FindAsync(id);
    }

    public async Task CreateAsync(Ingredient ingredient)
    {
        _ctx.Ingredients.Add(ingredient);
        await _ctx.SaveChangesAsync();
    }

    public async Task UpdateAsync(Ingredient ingredient)
    {
        _ctx.Ingredients.Update(ingredient);
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var ingredient = await _ctx.Ingredients.FindAsync(id);
        if (ingredient is null) return;
        _ctx.Ingredients.Remove(ingredient);
        await _ctx.SaveChangesAsync();
    }

    public async Task<List<Ingredient>> SearchAsync(string? searchTerm)
    {
        var query = _ctx.Ingredients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(i => i.Nom.Contains(searchTerm));

        return await query.OrderBy(i => i.Nom).ToListAsync();
    }
}
