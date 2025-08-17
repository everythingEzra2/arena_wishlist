using ArenaWishlistApi.Data;
using ArenaWishlistApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace ArenaWishlistApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogController : ControllerBase
    {
        private readonly ArenaWishlistDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public CatalogController(ArenaWishlistDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        // POST: api/catalog/sync
        [HttpPost("sync")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SyncCatalog()
        {
            var client = _httpClientFactory.CreateClient();
            var scryfallUrl = "https://api.scryfall.com/cards/search?q=game:arena";
            var response = await client.GetFromJsonAsync<ScryfallListResponse>(scryfallUrl);
            if (response == null || response.data == null)
                return BadRequest("Failed to fetch cards from Scryfall.");

            foreach (var card in response.data)
            {
                var existing = await _context.Cards.Include(c => c.LegalFormats).FirstOrDefaultAsync(c => c.ScryfallId == card.id);
                Card dbCard;
                if (existing == null)
                {
                    dbCard = new Card
                    {
                        Name = card.name,
                        ScryfallId = card.id,
                        ImageUrl = card.image_uris?.normal ?? "",
                        IsOnArena = card.games.Contains("arena")
                    };
                    _context.Cards.Add(dbCard);
                }
                else
                {
                    dbCard = existing;
                }

                if (card.legalities != null)
                {
                    foreach (var legality in card.legalities)
                    {
                        if (legality.Value == "legal")
                        {
                            var format = await _context.Formats.FirstOrDefaultAsync(f => f.Name == legality.Key);
                            if (format == null)
                            {
                                format = new Format { Name = legality.Key, Description = "" };
                                _context.Formats.Add(format);
                                await _context.SaveChangesAsync(); // Save to get FormatId
                            }
                            if (!dbCard.LegalFormats.Any(cf => cf.FormatId == format.FormatId))
                            {
                                _context.CardFormats.Add(new CardFormat { Card = dbCard, Format = format });
                            }
                        }
                    }
                }
            }
            await _context.SaveChangesAsync();
            return Ok("Catalog sync complete.");
        }
    }

    // Scryfall API response models
    public class ScryfallListResponse
    {
        public List<ScryfallCard> data { get; set; } = new();
    }
    public class ScryfallCard
    {
        public string id { get; set; } = "";
        public string name { get; set; } = "";
        public ScryfallImageUris? image_uris { get; set; }
        public List<string> games { get; set; } = new();
        public Dictionary<string, string>? legalities { get; set; }
    }
    public class ScryfallImageUris
    {
        public string normal { get; set; } = "";
    }
}
