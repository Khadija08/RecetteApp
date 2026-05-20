using RecetteApp.Core.Models;

namespace RecetteApp.Core.Interfaces;

public interface IIngredientService
{
    Task<List<Ingredient>> GetAllAsync();
    Task<Ingredient?> GetByIdAsync(int id);
    Task CreateAsync(Ingredient ingredient);
    Task UpdateAsync(Ingredient ingredient);
    Task DeleteAsync(int id);
    Task<List<Ingredient>> SearchAsync(string? searchTerm);
}
