namespace DPRS.App.Server.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public int RecipeId { get; set; }
        public Recipe Recipe { get; set; }

        public string Username { get; set; }   
        public DateTime CreatedAt { get; set; } 
    }
}