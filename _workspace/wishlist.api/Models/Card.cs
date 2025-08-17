using System.Collections.Generic;

namespace ArenaWishlistApi.Models
{
    public class Card
    {
        public int CardId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ScryfallId { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsOnArena { get; set; }
        public ICollection<CardFormat> LegalFormats { get; set; } = new List<CardFormat>();
        public ICollection<UserVote> Votes { get; set; } = new List<UserVote>();
    }
}
