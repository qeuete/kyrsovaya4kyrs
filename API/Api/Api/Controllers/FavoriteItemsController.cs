using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriteItemsController : ControllerBase
    {
        private readonly TehnicalShopContext _context;

        public FavoriteItemsController(TehnicalShopContext context)
        {
            _context = context;
        }

        // GET: api/FavoriteItems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FavoriteItem>>> GetFavoriteItems()
        {
            return await _context.FavoriteItems.ToListAsync();
        }

        // GET: api/FavoriteItems/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FavoriteItem>> GetFavoriteItem(int id)
        {
            var favoriteItem = await _context.FavoriteItems.FindAsync(id);

            if (favoriteItem == null)
            {
                return NotFound();
            }

            return favoriteItem;
        }

        // PUT: api/FavoriteItems/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFavoriteItem(int id, FavoriteItem favoriteItem)
        {
            if (id != favoriteItem.IdFavoriteItem)
            {
                return BadRequest();
            }

            _context.Entry(favoriteItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FavoriteItemExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/FavoriteItems
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<FavoriteItem>> PostFavoriteItem(FavoriteItem favoriteItem)
        {
            _context.FavoriteItems.Add(favoriteItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFavoriteItem", new { id = favoriteItem.IdFavoriteItem }, favoriteItem);
        }

        // DELETE: api/FavoriteItems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFavoriteItem(int id)
        {
            var favoriteItem = await _context.FavoriteItems.FindAsync(id);
            if (favoriteItem == null)
            {
                return NotFound();
            }

            _context.FavoriteItems.Remove(favoriteItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        // POST: api/FavoriteItems/AddToFavorites
        [HttpPost("AddToFavorites")]
        public async Task<ActionResult<FavoriteItem>> AddToFavorites([FromBody] FavoriteItem favoriteItem)
        {
            // Проверяем, есть ли уже такой товар у пользователя
            var exists = await _context.FavoriteItems
                .AnyAsync(f => f.UserId == favoriteItem.UserId && f.ProductId == favoriteItem.ProductId);

            if (exists)
                return BadRequest("Товар уже в избранном");

            _context.FavoriteItems.Add(favoriteItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFavoriteItem", new { id = favoriteItem.IdFavoriteItem }, favoriteItem);
        }

        // DELETE: api/FavoriteItems/RemoveFromFavorites/{id}
        [HttpDelete("RemoveFromFavorites/{id}")]
        public async Task<IActionResult> RemoveFromFavorites(int id)
        {
            var favoriteItem = await _context.FavoriteItems.FindAsync(id);
            if (favoriteItem == null)
                return NotFound();

            _context.FavoriteItems.Remove(favoriteItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/FavoriteItems/User/{userId}
        [HttpGet("User/{userId}")]
        public async Task<ActionResult<IEnumerable<FavoriteItem>>> GetFavoritesByUser(int userId)
        {
            var favorites = await _context.FavoriteItems
                .Include(f => f.Product)
                .Where(f => f.UserId == userId)
                .ToListAsync();

            return favorites;
        }


        private bool FavoriteItemExists(int id)
        {
            return _context.FavoriteItems.Any(e => e.IdFavoriteItem == id);
        }
    }
}
