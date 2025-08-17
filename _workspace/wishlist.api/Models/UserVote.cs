using System;

namespace ArenaWishlistApi.Models
{
    public class UserVote
    {
        public int UserVoteId { get; set; }
        public int CardId { get; set; }
        public Card Card { get; set; } = null!;
        public string? UserId { get; set; }
        public bool IsAnonymous { get; set; }
        public DateTime VotedAt { get; set; }
    }
}
