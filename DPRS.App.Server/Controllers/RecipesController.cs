using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DPRS.App.Server.Data;
using DPRS.App.Server.Models;

namespace DPRS.App.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RecipesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. TÜM TARİFLERİ GETİR (Kategori, Malzemeler ve Yorumlar dahil)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Recipe>>> GetRecipes()
        {
            return await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Ingredients)
                .Include(r => r.Comments) // Yorumları da getir
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // 2. TEK BİR TARİFİN DETAYINI GETİR
        [HttpGet("{id}")]
        public async Task<ActionResult<Recipe>> GetRecipe(int id)
        {
            var recipe = await _context.Recipes
                .Include(r => r.Category)
                .Include(r => r.Ingredients)
                .Include(r => r.Comments)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null) return NotFound();

            return recipe;
        }

        // 3. YENİ TARİF EKLE
        [HttpPost]
        public async Task<ActionResult<Recipe>> PostRecipe(Recipe recipe)
        {
            recipe.CreatedAt = DateTime.Now;
            recipe.Likes = 0; // Yeni tarif 0 beğeni ile başlar

            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRecipe), new { id = recipe.Id }, recipe);
        }

        // 4. TARİF GÜNCELLE
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRecipe(int id, Recipe recipe)
        {
            if (id != recipe.Id) return BadRequest();

            _context.Entry(recipe).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecipeExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // 5. TARİF SİL
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecipe(int id)
        {
            var recipe = await _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.Comments)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null) return NotFound();

            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. TARİF BEĞEN (Likes artırma)
        [HttpPost("{id}/like")]
        public async Task<IActionResult> LikeRecipe(int id)
        {
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe == null) return NotFound();

            recipe.Likes++;
            await _context.SaveChangesAsync();

            return Ok(new { likes = recipe.Likes });
        }

        // 7. YORUM EKLE
        [HttpPost("{id}/comments")]
        public async Task<ActionResult<Comment>> PostComment(int id, Comment comment)
        {
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe == null) return NotFound();

            comment.RecipeId = id;
            comment.CreatedAt = DateTime.Now;

            // Şimdilik basit: login olan user
            comment.Username = "guest";
            // (JWT ekleyince burayı User.Identity’den alacağız)

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(comment);
        }


        private bool RecipeExists(int id)
        {
            return _context.Recipes.Any(e => e.Id == id);
        }
    }
}