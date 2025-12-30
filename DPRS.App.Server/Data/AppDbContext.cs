using Microsoft.EntityFrameworkCore;
using DPRS.App.Server.Models;

namespace DPRS.App.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Comment> Comments { get; set; }
// Mevcut DbSet'lerin altına ekle:
public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===================== CATEGORIES =====================
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Main Courses", IconUrl = "🍲" },
                new Category { Id = 2, Name = "Breakfast", IconUrl = "🍳" },
                new Category { Id = 3, Name = "Desserts", IconUrl = "🍰" },
                new Category { Id = 4, Name = "Soups", IconUrl = "🥣" },
                new Category { Id = 5, Name = "Street Food", IconUrl = "🌯" },
                new Category { Id = 6, Name = "Drinks", IconUrl = "🍹" }
            );

            // ===================== RECIPES =====================
            modelBuilder.Entity<Recipe>().HasData(
                new Recipe { Id = 1, Title = "Iskender Kebab", CategoryId = 1, PrepTime = 20, CookTime = 30, Servings = 2, ImageUrl = "https://www.themealdb.com/images/media/meals/utxqpt1511639216.jpg", Description = "Famous Turkish kebab.", Instructions = "Slice meat thinly, cook in a pan, serve over pita bread with tomato sauce and butter.", CreatedAt = new DateTime(2025, 1, 1), Likes = 320 },
                new Recipe { Id = 2, Title = "Adana Kebab", CategoryId = 1, PrepTime = 25, CookTime = 20, Servings = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/4/4a/Adana_kebab.jpg", Description = "Spicy minced meat kebab.", Instructions = "Knead minced meat with spices, wrap around skewers, and grill over charcoal.", CreatedAt = new DateTime(2025, 1, 1), Likes = 280 },
                new Recipe { Id = 3, Title = "Karnıyarık", CategoryId = 1, PrepTime = 30, CookTime = 40, Servings = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/2/21/Karniyarik.jpg", Description = "Stuffed eggplant.", Instructions = "Fry eggplants, fill with sautéed minced meat and onions, then bake in the oven.", CreatedAt = new DateTime(2025, 1, 1), Likes = 190 },
                new Recipe { Id = 4, Title = "Mantı", CategoryId = 1, PrepTime = 40, CookTime = 15, Servings = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/7/7f/Manti.jpg", Description = "Turkish dumplings.", Instructions = "Fill dough squares with meat, boil in water, serve with garlic yogurt and spicy butter.", CreatedAt = new DateTime(2025, 1, 1), Likes = 410 },
                new Recipe { Id = 5, Title = "Lahmacun", CategoryId = 5, PrepTime = 15, CookTime = 10, Servings = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/5/5a/Lahmacun.jpg", Description = "Thin meat pizza.", Instructions = "Spread minced meat mixture on thin dough and bake at high temperature.", CreatedAt = new DateTime(2025, 1, 1), Likes = 360 },
                new Recipe { Id = 10, Title = "Menemen", CategoryId = 2, PrepTime = 5, CookTime = 15, Servings = 2, ImageUrl = "https://www.themealdb.com/images/media/meals/ytpstt1511814614.jpg", Description = "Breakfast eggs.", Instructions = "Sauté peppers and tomatoes, then crack eggs and stir until cooked.", CreatedAt = new DateTime(2025, 1, 1), Likes = 500 },
                new Recipe { Id = 11, Title = "Sucuklu Yumurta", CategoryId = 2, PrepTime = 5, CookTime = 10, Servings = 1, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/8/8d/Sucuklu_yumurta.jpg", Description = "Eggs with sausage.", Instructions = "Fry sliced sucuk, then crack eggs over it.", CreatedAt = new DateTime(2025, 1, 1), Likes = 260 },
                new Recipe { Id = 12, Title = "Gozleme", CategoryId = 2, PrepTime = 20, CookTime = 10, Servings = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/1/1c/Gozleme.jpg", Description = "Flatbread.", Instructions = "Fill thin dough with cheese or spinach, fold and cook on a griddle.", CreatedAt = new DateTime(2025, 1, 1), Likes = 210 },
                new Recipe { Id = 20, Title = "Lentil Soup", CategoryId = 4, PrepTime = 10, CookTime = 30, Servings = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/6/6e/Mercimek_corba.jpg", Description = "Red lentil soup.", Instructions = "Boil lentils with onions and carrots, then blend until smooth.", CreatedAt = new DateTime(2025, 1, 1), Likes = 330 },
                new Recipe { Id = 21, Title = "Chicken Soup", CategoryId = 4, PrepTime = 15, CookTime = 35, Servings = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/0/0b/Chicken_soup.jpg", Description = "Traditional soup.", Instructions = "Boil chicken with vegetables and vermicelli.", CreatedAt = new DateTime(2025, 1, 1), Likes = 170 },
                new Recipe { Id = 30, Title = "Baklava", CategoryId = 3, PrepTime = 30, CookTime = 45, Servings = 8, ImageUrl = "https://www.themealdb.com/images/media/meals/xrrwpx1487347049.jpg", Description = "Sweet pastry.", Instructions = "Layer phyllo with walnuts and butter, bake, then pour cold syrup over hot pastry.", CreatedAt = new DateTime(2025, 1, 1), Likes = 620 },
                new Recipe { Id = 31, Title = "Sutlac", CategoryId = 3, PrepTime = 10, CookTime = 40, Servings = 6, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/2/2e/Sutlac.jpg", Description = "Rice pudding.", Instructions = "Cook rice with milk and sugar, then bake in bowls until the top is browned.", CreatedAt = new DateTime(2025, 1, 1), Likes = 290 },
                new Recipe { Id = 40, Title = "Turkish Coffee", CategoryId = 6, PrepTime = 2, CookTime = 5, Servings = 1, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/4/45/Turkish_coffee.jpg", Description = "Traditional coffee.", Instructions = "Mix coffee and water in a cezve, cook until foam rises.", CreatedAt = new DateTime(2025, 1, 1), Likes = 700 },
                new Recipe { Id = 41, Title = "Ayran", CategoryId = 6, PrepTime = 2, CookTime = 0, Servings = 1, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/5/5b/Ayran.jpg", Description = "Yogurt drink.", Instructions = "Whisk yogurt, water, and salt until frothy.", CreatedAt = new DateTime(2025, 1, 1), Likes = 340 },
                new Recipe { Id = 61, Title = "Turkmen Plov", CategoryId = 1, PrepTime = 20, CookTime = 40, Servings = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/6/6d/Plov.jpg", Description = "Rice and lamb.", Instructions = "Cook lamb, carrots, and rice in a single pot until tender.", CreatedAt = new DateTime(2025, 1, 1), Likes = 220 },
                new Recipe { Id = 62, Title = "Manty (Turkmen)", CategoryId = 1, PrepTime = 35, CookTime = 30, Servings = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/2/2f/Manty.jpg", Description = "Steamed dumplings.", Instructions = "Fill dough with meat and onions, steam for 30 minutes.", CreatedAt = new DateTime(2025, 1, 1), Likes = 180 },
                new Recipe { Id = 63, Title = "Chorek Bread", CategoryId = 5, PrepTime = 20, CookTime = 25, Servings = 6, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/3/3c/Chorek.jpg", Description = "Turkmen bread.", Instructions = "Knead dough, shape into rounds, and bake until golden.", CreatedAt = new DateTime(2025, 1, 1), Likes = 140 },
                new Recipe { Id = 64, Title = "Dogroma", CategoryId = 1, PrepTime = 25, CookTime = 20, Servings = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/a/a1/Dograma.jpg", Description = "Meat and bread.", Instructions = "Shred cooked bread and meat by hand, mix with hot broth.", CreatedAt = new DateTime(2025, 1, 1), Likes = 160 },
                new Recipe { Id = 65, Title = "Ichlekli", CategoryId = 1, PrepTime = 30, CookTime = 30, Servings = 4, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/9/9c/Ichlekli.jpg", Description = "Turkmen meat pie.", Instructions = "Place meat filling between two dough layers and bake.", CreatedAt = new DateTime(2025, 1, 1), Likes = 150 },
                new Recipe { Id = 70, Title = "Turkmen Milk Tea", CategoryId = 6, PrepTime = 5, CookTime = 10, Servings = 2, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/7/7f/Milk_tea.jpg", Description = "Milk tea.", Instructions = "Brew strong tea and mix with hot milk.", CreatedAt = new DateTime(2025, 1, 1), Likes = 130 },
                new Recipe { Id = 71, Title = "Shek Sheki", CategoryId = 3, PrepTime = 15, CookTime = 25, Servings = 6, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/1/12/Turkmen_dessert.jpg", Description = "Sweet pastry.", Instructions = "Fry small dough pieces and coat with honey or syrup.", CreatedAt = new DateTime(2025, 1, 1), Likes = 120 }
            );

            // ===================== INGREDIENTS =====================
            modelBuilder.Entity<Ingredient>().HasData(
                new Ingredient { Id = 1, Name = "Lamb Meat", Quantity = "300 g", RecipeId = 1 },
                new Ingredient { Id = 2, Name = "Pita Bread", Quantity = "1 piece", RecipeId = 1 },
                new Ingredient { Id = 3, Name = "Tomato Sauce", Quantity = "1 cup", RecipeId = 1 },
                new Ingredient { Id = 4, Name = "Yogurt", Quantity = "1/2 cup", RecipeId = 1 },
                new Ingredient { Id = 5, Name = "Minced Lamb", Quantity = "400 g", RecipeId = 2 },
                new Ingredient { Id = 6, Name = "Chili Pepper", Quantity = "2 pcs", RecipeId = 2 },
                new Ingredient { Id = 7, Name = "Eggplant", Quantity = "3 pcs", RecipeId = 3 },
                new Ingredient { Id = 8, Name = "Minced Beef", Quantity = "250 g", RecipeId = 3 },
                new Ingredient { Id = 9, Name = "Onion", Quantity = "1 pc", RecipeId = 3 },
                new Ingredient { Id = 10, Name = "Flour", Quantity = "3 cups", RecipeId = 4 },
                new Ingredient { Id = 11, Name = "Minced Beef", Quantity = "200 g", RecipeId = 4 },
                new Ingredient { Id = 12, Name = "Yogurt", Quantity = "1 cup", RecipeId = 4 },
                new Ingredient { Id = 13, Name = "Flatbread Dough", Quantity = "2 pcs", RecipeId = 5 },
                new Ingredient { Id = 14, Name = "Minced Meat", Quantity = "200 g", RecipeId = 5 },
                new Ingredient { Id = 15, Name = "Eggs", Quantity = "3 pcs", RecipeId = 10 },
                new Ingredient { Id = 16, Name = "Tomatoes", Quantity = "2 pcs", RecipeId = 10 },
                new Ingredient { Id = 17, Name = "Green Pepper", Quantity = "1 pc", RecipeId = 10 },
                new Ingredient { Id = 18, Name = "Flour", Quantity = "2 cups", RecipeId = 12 },
                new Ingredient { Id = 19, Name = "Cheese", Quantity = "150 g", RecipeId = 12 },
                new Ingredient { Id = 20, Name = "Red Lentils", Quantity = "1 cup", RecipeId = 20 },
                new Ingredient { Id = 21, Name = "Carrot", Quantity = "1 pc", RecipeId = 20 },
                new Ingredient { Id = 22, Name = "Onion", Quantity = "1 pc", RecipeId = 20 },
                new Ingredient { Id = 23, Name = "Phyllo Dough", Quantity = "400 g", RecipeId = 30 },
                new Ingredient { Id = 24, Name = "Walnuts", Quantity = "2 cups", RecipeId = 30 },
                new Ingredient { Id = 25, Name = "Sugar Syrup", Quantity = "1.5 cups", RecipeId = 30 },
                new Ingredient { Id = 26, Name = "Ground Coffee", Quantity = "1 tsp", RecipeId = 40 },
                new Ingredient { Id = 27, Name = "Water", Quantity = "1 cup", RecipeId = 40 },
                new Ingredient { Id = 28, Name = "Yogurt", Quantity = "1 cup", RecipeId = 41 },
                new Ingredient { Id = 29, Name = "Water", Quantity = "1 cup", RecipeId = 41 },
                new Ingredient { Id = 30, Name = "Rice", Quantity = "2 cups", RecipeId = 61 },
                new Ingredient { Id = 31, Name = "Lamb Meat", Quantity = "300 g", RecipeId = 61 },
                new Ingredient { Id = 32, Name = "Carrots", Quantity = "2 pcs", RecipeId = 61 },
                new Ingredient { Id = 33, Name = "Dough", Quantity = "3 cups flour", RecipeId = 62 },
                new Ingredient { Id = 34, Name = "Minced Meat", Quantity = "300 g", RecipeId = 62 },
                new Ingredient { Id = 35, Name = "Flour", Quantity = "4 cups", RecipeId = 63 },
                new Ingredient { Id = 36, Name = "Yeast", Quantity = "1 tbsp", RecipeId = 63 },
                new Ingredient { Id = 37, Name = "Boiled Meat", Quantity = "400 g", RecipeId = 64 },
                new Ingredient { Id = 38, Name = "Flatbread", Quantity = "2 pcs", RecipeId = 64 },
                new Ingredient { Id = 39, Name = "Dough", Quantity = "3 cups", RecipeId = 65 },
                new Ingredient { Id = 40, Name = "Minced Meat", Quantity = "300 g", RecipeId = 65 },
                new Ingredient { Id = 41, Name = "Black Tea", Quantity = "1 tbsp", RecipeId = 70 },
                new Ingredient { Id = 42, Name = "Milk", Quantity = "1 cup", RecipeId = 70 },
                new Ingredient { Id = 43, Name = "Flour", Quantity = "2 cups", RecipeId = 71 },
                new Ingredient { Id = 44, Name = "Sugar", Quantity = "1 cup", RecipeId = 71 }
            );
        }
    }
}