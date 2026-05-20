using System.ComponentModel.DataAnnotations;

namespace RecetteApp.Core.Models;

public class Ingredient
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Le nom doit avoir entre 2 et 100 caractères")]
    public string Nom { get; set; } = "";

    [Required(ErrorMessage = "Les calories sont obligatoires")]
    [Range(0, 10000, ErrorMessage = "Les calories doivent être entre 0 et 10000")]
    public double CaloriesParUnite { get; set; }

    [Required(ErrorMessage = "L'unité est obligatoire")]
    public string Unite { get; set; } = "g";

    public string? Description { get; set; }

    public ICollection<RecetteIngredient> RecetteIngredients { get; set; } = [];
}
