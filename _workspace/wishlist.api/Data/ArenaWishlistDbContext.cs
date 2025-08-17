using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ArenaWishlistApi.Models;

namespace ArenaWishlistApi.Data
{
    public class ArenaWishlistDbContext : IdentityDbContext<ApplicationUser>
    {
        public ArenaWishlistDbContext(DbContextOptions<ArenaWishlistDbContext> options)
            : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; } = null!;
        public DbSet<Format> Formats { get; set; } = null!;
        public DbSet<CardFormat> CardFormats { get; set; } = null!;
        public DbSet<UserVote> UserVotes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Many-to-many relationship between Card and Format via CardFormat
            builder.Entity<CardFormat>()
                .HasOne(cf => cf.Card)
                .WithMany(c => c.LegalFormats)
                .HasForeignKey(cf => cf.CardId);

            builder.Entity<CardFormat>()
                .HasOne(cf => cf.Format)
                .WithMany(f => f.CardFormats)
                .HasForeignKey(cf => cf.FormatId);
        }
    }
}
