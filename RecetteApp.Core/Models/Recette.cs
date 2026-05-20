using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RecetteApp.Core.Enums;

namespace RecetteApp.Core.Models;

public class Recette
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Le nom doit avoir entre 3 et 100 caractères")]
    public string Nom { get; set; } = "";

    public string? Description { get; set; }

    [Range(1, 50, ErrorMessage = "Le nombre de personnes doit être entre 1 et 50")]
    public int NbPersonnes { get; set; } = 1;

    [Required]
    public Categorie Categorie { get; set; }

    [Required]
    public TypeCuisine TypeCuisine { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.Now;

    public ICollection<RecetteIngredient> RecetteIngredients { get; set; } = [];

    // Propriétés calculées — ignorées par EF Core
    [NotMapped]
    public double CaloriesTotal =>
        RecetteIngredients?.Sum(ri => ri.Quantite * (ri.Ingredient?.CaloriesParUnite ?? 0)) ?? 0;

    [NotMapped]
    public double CaloriesParPersonne =>
        NbPersonnes > 0 ? Math.Round(CaloriesTotal / NbPersonnes, 1) : 0;
}
