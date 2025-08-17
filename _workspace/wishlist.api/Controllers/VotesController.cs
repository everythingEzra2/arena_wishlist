using ArenaWishlistApi.Data;
using ArenaWishlistApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaWishlistApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VotesController : ControllerBase
    {
        private readonly ArenaWishlistDbContext _context;

        public VotesController(ArenaWishlistDbContext context)
        {
            _context = context;
        }

        // POST: api/votes
        [HttpPost]
        public async Task<ActionResult<UserVote>> Vote([FromBody] UserVote vote)
        {
            vote.VotedAt = DateTime.UtcNow;
            _context.UserVotes.Add(vote);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetVote), new { id = vote.UserVoteId }, vote);
        }

        // GET: api/votes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UserVote>> GetVote(int id)
        {
            var vote = await _context.UserVotes.FindAsync(id);
            if (vote == null)
                return NotFound();
            return vote;
        }

        // GET: api/votes/card/{cardId}
        [HttpGet("card/{cardId}")]
        public async Task<ActionResult<IEnumerable<UserVote>>> GetVotesForCard(int cardId)
        {
            return await _context.UserVotes.Where(v => v.CardId == cardId).ToListAsync();
        }

        // GET: api/votes/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<UserVote>>> GetVotesForUser(string userId)
        {
            return await _context.UserVotes.Where(v => v.UserId == userId).ToListAsync();
        }
    }
}
