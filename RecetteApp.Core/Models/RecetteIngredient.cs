using System.ComponentModel.DataAnnotations;

namespace RecetteApp.Core.Models;

public class RecetteIngredient
{
    public int RecetteId { get; set; }
    public Recette? Recette { get; set; }

    public int IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }

    [Range(0.1, 10000, ErrorMessage = "La quantité doit être supérieure à 0")]
    public double Quantite { get; set; }
}
