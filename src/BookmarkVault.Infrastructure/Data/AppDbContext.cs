using BookmarkVault.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BookmarkVault.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BookmarkTag> BookmarkTags => Set<BookmarkTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Bookmark ──────────────────────────────────────────────
        modelBuilder.Entity<Bookmark>(entity =>
        {
            entity.HasKey(b => b.Id);

            entity.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(b => b.Url)
                .IsRequired()
                .HasMaxLength(2048);

            entity.Property(b => b.Description)
                .HasMaxLength(2000);

            // One-to-many: Category -> Bookmarks
            entity.HasOne(b => b.Category)
                .WithMany(c => c.Bookmarks)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(b => b.CreatedAt);
            entity.HasIndex(b => b.IsFavorite);
        });

        // ── Category ──────────────────────────────────────────────
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.Description)
                .HasMaxLength(500);

            entity.HasIndex(c => c.Name).IsUnique();
        });

        // ── Tag ───────────────────────────────────────────────────
        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(t => t.Name).IsUnique();
        });

        // ── BookmarkTag (join table) ──────────────────────────────
        modelBuilder.Entity<BookmarkTag>(entity =>
        {
            // Composite primary key
            entity.HasKey(bt => new { bt.BookmarkId, bt.TagId });

            entity.HasOne(bt => bt.Bookmark)
                .WithMany(b => b.BookmarkTags)
                .HasForeignKey(bt => bt.BookmarkId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(bt => bt.Tag)
                .WithMany(t => t.BookmarkTags)
                .HasForeignKey(bt => bt.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
