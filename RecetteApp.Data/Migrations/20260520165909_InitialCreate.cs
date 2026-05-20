using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RecetteApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CaloriesParUnite = table.Column<double>(type: "REAL", nullable: false),
                    Unite = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recettes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    NbPersonnes = table.Column<int>(type: "INTEGER", nullable: false),
                    Categorie = table.Column<int>(type: "INTEGER", nullable: false),
                    TypeCuisine = table.Column<int>(type: "INTEGER", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recettes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecetteIngredients",
                columns: table => new
                {
                    RecetteId = table.Column<int>(type: "INTEGER", nullable: false),
                    IngredientId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantite = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecetteIngredients", x => new { x.RecetteId, x.IngredientId });
                    table.ForeignKey(
                        name: "FK_RecetteIngredients_Ingredients_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Ingredients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecetteIngredients_Recettes_RecetteId",
                        column: x => x.RecetteId,
                        principalTable: "Recettes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "CaloriesParUnite", "Description", "Nom", "Unite" },
                values: new object[,]
                {
                    { 1, 3.6400000000000001, null, "Farine", "g" },
                    { 2, 78.0, null, "Oeuf", "unité" },
                    { 3, 8.8399999999999999, null, "Huile d'olive", "ml" },
                    { 4, 0.17999999999999999, null, "Tomate", "g" },
                    { 5, 1.6499999999999999, null, "Poulet", "g" },
                    { 6, 3.71, null, "Pâtes", "g" },
                    { 7, 0.60999999999999999, null, "Lait", "ml" },
                    { 8, 3.8700000000000001, null, "Sucre", "g" },
                    { 9, 0.40000000000000002, null, "Oignon", "g" },
                    { 10, 0.5, null, "Harissa", "g" },
                    { 11, 0.77000000000000002, null, "Pomme de terre", "g" },
                    { 12, 1.3200000000000001, null, "Thon en boîte", "g" }
                });

            migrationBuilder.InsertData(
                table: "Recettes",
                columns: new[] { "Id", "Categorie", "DateCreation", "Description", "NbPersonnes", "Nom", "TypeCuisine" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Recette traditionnelle tunisienne", 4, "Brik au thon", 0 },
                    { 2, 2, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Simple et rapide", 2, "Pâtes à la tomate", 2 },
                    { 3, 1, new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Classique du dimanche", 4, "Poulet rôti", 1 },
                    { 4, 0, new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fraîche et légère", 2, "Salade tunisienne", 0 },
                    { 5, 3, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dessert classique", 4, "Crêpes sucrées", 1 }
                });

            migrationBuilder.InsertData(
                table: "RecetteIngredients",
                columns: new[] { "IngredientId", "RecetteId", "Quantite" },
                values: new object[,]
                {
                    { 2, 1, 4.0 },
                    { 9, 1, 50.0 },
                    { 12, 1, 200.0 },
                    { 3, 2, 20.0 },
                    { 4, 2, 150.0 },
                    { 6, 2, 200.0 },
                    { 3, 3, 30.0 },
                    { 5, 3, 800.0 },
                    { 9, 3, 100.0 },
                    { 3, 4, 15.0 },
                    { 4, 4, 200.0 },
                    { 9, 4, 80.0 },
                    { 1, 5, 250.0 },
                    { 2, 5, 3.0 },
                    { 7, 5, 300.0 },
                    { 8, 5, 50.0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecetteIngredients_IngredientId",
                table: "RecetteIngredients",
                column: "IngredientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecetteIngredients");

            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "Recettes");
        }
    }
}
