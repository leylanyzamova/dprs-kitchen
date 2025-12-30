namespace DPRS.App.Server.Models
{
    public class Recipe
    {
        
        public int Id { get; set; }
        public string Title { get; set; } // Yemek Adı
        public string Description { get; set; } // Kısa açıklama
        public string Instructions { get; set; } // Nasıl Yapılır? (Uzun metin)
        public string ImageUrl { get; set; } // Yemek fotoğrafı
        public int PrepTime { get; set; } // Hazırlama süresi (dakika)
        public int CookTime { get; set; } // Pişirme süresi (dakika)
        public int Servings { get; set; } // Kaç kişilik?
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign Key
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // İlişkiler
        public List<Ingredient> Ingredients { get; set; } // Malzemeler
        public int Likes { get; set; } = 0; // Beğeni sayısı
        public List<Comment> Comments { get; set; } = new List<Comment>(); // Yorumlar listesi
    }
}

