using System.Collections.Generic;

namespace ArenaWishlistApi.Models
{
    public class Format
    {
        public int FormatId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<CardFormat> CardFormats { get; set; } = new List<CardFormat>();
    }
}
