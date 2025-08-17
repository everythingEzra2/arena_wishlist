using ArenaWishlistApi.Data;
using ArenaWishlistApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaWishlistApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FormatsController : ControllerBase
    {
        private readonly ArenaWishlistDbContext _context;

        public FormatsController(ArenaWishlistDbContext context)
        {
            _context = context;
        }

        // GET: api/formats
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Format>>> GetFormats()
        {
            return await _context.Formats.ToListAsync();
        }

        // GET: api/formats/{id}/cards
        [HttpGet("{id}/cards")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsByFormat(int id)
        {
            var cards = await _context.CardFormats
                .Where(cf => cf.FormatId == id)
                .Include(cf => cf.Card)
                .Select(cf => cf.Card)
                .ToListAsync();
            return cards;
        }
    }
}
