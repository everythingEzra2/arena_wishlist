using ArenaWishlistApi.Data;
using ArenaWishlistApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaWishlistApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardsController : ControllerBase
    {
        private readonly ArenaWishlistDbContext _context;

        public CardsController(ArenaWishlistDbContext context)
        {
            _context = context;
        }

        // GET: api/cards
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Card>>> GetCards(string? search = null)
        {
            var query = _context.Cards.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Name.Contains(search));
            }
            return await query.ToListAsync();
        }

        // GET: api/cards/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Card>> GetCard(int id)
        {
            var card = await _context.Cards
                .Include(c => c.LegalFormats)
                .ThenInclude(cf => cf.Format)
                .FirstOrDefaultAsync(c => c.CardId == id);
            if (card == null)
                return NotFound();
            return card;
        }
    }
}
