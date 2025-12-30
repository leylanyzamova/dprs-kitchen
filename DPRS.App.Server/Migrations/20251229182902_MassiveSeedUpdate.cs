using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DPRS.App.Server.Migrations
{
    /// <inheritdoc />
    public partial class MassiveSeedUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IconUrl", "Name" },
                values: new object[] { "🍳", "Breakfast" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IconUrl", "Name" },
                values: new object[] { "🍰", "Desserts" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "IconUrl", "Name" },
                values: new object[,]
                {
                    { 4, "🥣", "Soups" },
                    { 5, "🌯", "Street Food" },
                    { 6, "🍹", "Drinks" }
                });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Lamb Meat", "300 g" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Pita Bread", "1 piece" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Tomato Sauce", "1 cup" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Quantity", "RecipeId" },
                values: new object[] { "Yogurt", "1/2 cup", 1 });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Minced Lamb", "400 g" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Chili Pepper", "2 pcs" });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CookTime", "CreatedAt", "Description", "ImageUrl", "Instructions", "Likes", "PrepTime", "Title" },
                values: new object[] { 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Famous Turkish kebab.", "https://www.themealdb.com/images/media/meals/utxqpt1511639216.jpg", "Slice meat thinly, cook in a pan, serve over pita bread with tomato sauce and butter.", 320, 20, "Iskender Kebab" });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoryId", "CookTime", "CreatedAt", "Description", "ImageUrl", "Instructions", "Likes", "PrepTime", "Title" },
                values: new object[] { 1, 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Spicy minced meat kebab.", "https://upload.wikimedia.org/wikipedia/commons/4/4a/Adana_kebab.jpg", "Knead minced meat with spices, wrap around skewers, and grill over charcoal.", 280, 25, "Adana Kebab" });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "CategoryId", "CookTime", "CreatedAt", "Description", "ImageUrl", "Instructions", "Likes", "PrepTime", "Servings", "Title" },
                values: new object[,]
                {
                    { 3, 1, 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stuffed eggplant.", "https://upload.wikimedia.org/wikipedia/commons/2/21/Karniyarik.jpg", "Fry eggplants, fill with sautéed minced meat and onions, then bake in the oven.", 190, 30, 4, "Karnıyarık" },
                    { 4, 1, 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Turkish dumplings.", "https://upload.wikimedia.org/wikipedia/commons/7/7f/Manti.jpg", "Fill dough squares with meat, boil in water, serve with garlic yogurt and spicy butter.", 410, 40, 4, "Mantı" },
                    { 10, 2, 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Breakfast eggs.", "https://www.themealdb.com/images/media/meals/ytpstt1511814614.jpg", "Sauté peppers and tomatoes, then crack eggs and stir until cooked.", 500, 5, 2, "Menemen" },
                    { 11, 2, 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Eggs with sausage.", "https://upload.wikimedia.org/wikipedia/commons/8/8d/Sucuklu_yumurta.jpg", "Fry sliced sucuk, then crack eggs over it.", 260, 5, 1, "Sucuklu Yumurta" },
                    { 12, 2, 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Flatbread.", "https://upload.wikimedia.org/wikipedia/commons/1/1c/Gozleme.jpg", "Fill thin dough with cheese or spinach, fold and cook on a griddle.", 210, 20, 2, "Gozleme" },
                    { 30, 3, 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sweet pastry.", "https://www.themealdb.com/images/media/meals/xrrwpx1487347049.jpg", "Layer phyllo with walnuts and butter, bake, then pour cold syrup over hot pastry.", 620, 30, 8, "Baklava" },
                    { 31, 3, 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rice pudding.", "https://upload.wikimedia.org/wikipedia/commons/2/2e/Sutlac.jpg", "Cook rice with milk and sugar, then bake in bowls until the top is browned.", 290, 10, 6, "Sutlac" },
                    { 61, 1, 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rice and lamb.", "https://upload.wikimedia.org/wikipedia/commons/6/6d/Plov.jpg", "Cook lamb, carrots, and rice in a single pot until tender.", 220, 20, 4, "Turkmen Plov" },
                    { 62, 1, 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Steamed dumplings.", "https://upload.wikimedia.org/wikipedia/commons/2/2f/Manty.jpg", "Fill dough with meat and onions, steam for 30 minutes.", 180, 35, 4, "Manty (Turkmen)" },
                    { 64, 1, 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Meat and bread.", "https://upload.wikimedia.org/wikipedia/commons/a/a1/Dograma.jpg", "Shred cooked bread and meat by hand, mix with hot broth.", 160, 25, 4, "Dogroma" },
                    { 65, 1, 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Turkmen meat pie.", "https://upload.wikimedia.org/wikipedia/commons/9/9c/Ichlekli.jpg", "Place meat filling between two dough layers and bake.", 150, 30, 4, "Ichlekli" },
                    { 71, 3, 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sweet pastry.", "https://upload.wikimedia.org/wikipedia/commons/1/12/Turkmen_dessert.jpg", "Fry small dough pieces and coat with honey or syrup.", 120, 15, 6, "Shek Sheki" }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Name", "Quantity", "RecipeId" },
                values: new object[,]
                {
                    { 7, "Eggplant", "3 pcs", 3 },
                    { 8, "Minced Beef", "250 g", 3 },
                    { 9, "Onion", "1 pc", 3 },
                    { 10, "Flour", "3 cups", 4 },
                    { 11, "Minced Beef", "200 g", 4 },
                    { 12, "Yogurt", "1 cup", 4 },
                    { 15, "Eggs", "3 pcs", 10 },
                    { 16, "Tomatoes", "2 pcs", 10 },
                    { 17, "Green Pepper", "1 pc", 10 },
                    { 18, "Flour", "2 cups", 12 },
                    { 19, "Cheese", "150 g", 12 },
                    { 23, "Phyllo Dough", "400 g", 30 },
                    { 24, "Walnuts", "2 cups", 30 },
                    { 25, "Sugar Syrup", "1.5 cups", 30 },
                    { 30, "Rice", "2 cups", 61 },
                    { 31, "Lamb Meat", "300 g", 61 },
                    { 32, "Carrots", "2 pcs", 61 },
                    { 33, "Dough", "3 cups flour", 62 },
                    { 34, "Minced Meat", "300 g", 62 },
                    { 37, "Boiled Meat", "400 g", 64 },
                    { 38, "Flatbread", "2 pcs", 64 },
                    { 39, "Dough", "3 cups", 65 },
                    { 40, "Minced Meat", "300 g", 65 },
                    { 43, "Flour", "2 cups", 71 },
                    { 44, "Sugar", "1 cup", 71 }
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "CategoryId", "CookTime", "CreatedAt", "Description", "ImageUrl", "Instructions", "Likes", "PrepTime", "Servings", "Title" },
                values: new object[,]
                {
                    { 5, 5, 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Thin meat pizza.", "https://upload.wikimedia.org/wikipedia/commons/5/5a/Lahmacun.jpg", "Spread minced meat mixture on thin dough and bake at high temperature.", 360, 15, 2, "Lahmacun" },
                    { 20, 4, 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Red lentil soup.", "https://upload.wikimedia.org/wikipedia/commons/6/6e/Mercimek_corba.jpg", "Boil lentils with onions and carrots, then blend until smooth.", 330, 10, 4, "Lentil Soup" },
                    { 21, 4, 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Traditional soup.", "https://upload.wikimedia.org/wikipedia/commons/0/0b/Chicken_soup.jpg", "Boil chicken with vegetables and vermicelli.", 170, 15, 4, "Chicken Soup" },
                    { 40, 6, 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Traditional coffee.", "https://upload.wikimedia.org/wikipedia/commons/4/45/Turkish_coffee.jpg", "Mix coffee and water in a cezve, cook until foam rises.", 700, 2, 1, "Turkish Coffee" },
                    { 41, 6, 0, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Yogurt drink.", "https://upload.wikimedia.org/wikipedia/commons/5/5b/Ayran.jpg", "Whisk yogurt, water, and salt until frothy.", 340, 2, 1, "Ayran" },
                    { 63, 5, 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Turkmen bread.", "https://upload.wikimedia.org/wikipedia/commons/3/3c/Chorek.jpg", "Knead dough, shape into rounds, and bake until golden.", 140, 20, 6, "Chorek Bread" },
                    { 70, 6, 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Milk tea.", "https://upload.wikimedia.org/wikipedia/commons/7/7f/Milk_tea.jpg", "Brew strong tea and mix with hot milk.", 130, 5, 2, "Turkmen Milk Tea" }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Name", "Quantity", "RecipeId" },
                values: new object[,]
                {
                    { 13, "Flatbread Dough", "2 pcs", 5 },
                    { 14, "Minced Meat", "200 g", 5 },
                    { 20, "Red Lentils", "1 cup", 20 },
                    { 21, "Carrot", "1 pc", 20 },
                    { 22, "Onion", "1 pc", 20 },
                    { 26, "Ground Coffee", "1 tsp", 40 },
                    { 27, "Water", "1 cup", 40 },
                    { 28, "Yogurt", "1 cup", 41 },
                    { 29, "Water", "1 cup", 41 },
                    { 35, "Flour", "4 cups", 63 },
                    { 36, "Yeast", "1 tbsp", 63 },
                    { 41, "Black Tea", "1 tbsp", 70 },
                    { 42, "Milk", "1 cup", 70 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IconUrl", "Name" },
                values: new object[] { "🍰", "Desserts" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IconUrl", "Name" },
                values: new object[] { "🍳", "Breakfast" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Chicken Breast", "500g" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Mushrooms", "250g" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Heavy Cream", "200ml" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "Quantity", "RecipeId" },
                values: new object[] { "Eggs", "3 pcs", 2 });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Tomatoes", "2 large" });

            migrationBuilder.UpdateData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "Quantity" },
                values: new object[] { "Green Peppers", "3 pcs" });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CookTime", "CreatedAt", "Description", "ImageUrl", "Instructions", "Likes", "PrepTime", "Title" },
                values: new object[] { 20, new DateTime(2025, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Restaurant-style tender chicken with a rich sauce.", "https://images.deliveryhero.io/image/yemekcom/recipes/kremali-mantarli-tavuk.jpg", "Sauté the chicken, add mushrooms, and finally pour in the cream. Simmer until thickened.", 5, 15, "Creamy Mushroom Chicken" });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoryId", "CookTime", "CreatedAt", "Description", "ImageUrl", "Instructions", "Likes", "PrepTime", "Title" },
                values: new object[] { 3, 15, new DateTime(2025, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "A classic Turkish breakfast dish with eggs, tomatoes, and peppers.", "https://images.unsplash.com/photo-1525351484163-7529414344d8?w=800", "1. Sauté peppers in olive oil.\n2. Add diced tomatoes and cook until soft.\n3. Pour in whisked eggs and cook gently.", 10, 10, "Turkish Menemen" });
        }
    }
}
