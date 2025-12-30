namespace DPRS.App.Server.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; } // Örn: Un
        public string Quantity { get; set; } // Örn: 2 su bardağı

        // Foreign Key
        public int RecipeId { get; set; }
        public Recipe Recipe { get; set; }
    }
}
