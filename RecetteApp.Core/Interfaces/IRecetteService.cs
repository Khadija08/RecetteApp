using RecetteApp.Core.Enums;
using RecetteApp.Core.Models;

namespace RecetteApp.Core.Interfaces;

public interface IRecetteService
{
    Task<List<Recette>> GetAllAsync();
    Task<Recette?> GetByIdAsync(int id);
    Task CreateAsync(Recette recette);
    Task UpdateAsync(Recette recette);
    Task DeleteAsync(int id);
    Task<List<Recette>> SearchAsync(string? searchTerm, Categorie? categorie, TypeCuisine? typeCuisine);
}
