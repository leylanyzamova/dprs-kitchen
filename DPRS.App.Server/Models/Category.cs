namespace DPRS.App.Server.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; } // Örn: Hamur İşleri
        public string ?IconUrl { get; set; } // Kategori ikonu

        // Navigation Property: Bir kategoride birden fazla tarif olabilir
        public List<Recipe> ?Recipes { get; set; }
    }
}
