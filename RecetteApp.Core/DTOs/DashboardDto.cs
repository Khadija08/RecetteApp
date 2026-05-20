namespace RecetteApp.Core.DTOs;

public class DashboardDto
{
    public int TotalRecettes { get; set; }
    public int TotalIngredients { get; set; }
    public double MoyenneCalParPersonne { get; set; }
    public double CaloriesTotalesMax { get; set; }
    public Dictionary<string, int> ParCategorie { get; set; } = [];
    public Dictionary<string, int> ParTypeCuisine { get; set; } = [];
    public Dictionary<string, double> CalMoyParCategorie { get; set; } = [];
    public List<RecetteCalDto> Top5RecettesCaloriques { get; set; } = [];
}

public class RecetteCalDto
{
    public string Nom { get; set; } = "";
    public double CaloriesParPersonne { get; set; }
    public string Categorie { get; set; } = "";
}
