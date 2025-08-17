namespace ArenaWishlistApi.Models
{
    public class CardFormat
    {
        public int CardFormatId { get; set; }
        public int CardId { get; set; }
        public Card Card { get; set; } = null!;
        public int FormatId { get; set; }
        public Format Format { get; set; } = null!;
    }
}
