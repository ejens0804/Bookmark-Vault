namespace BookmarkVault.Core.Models;

/// <summary>
/// Join entity for the many-to-many relationship between Bookmark and Tag.
/// EF Core uses this to create the BookmarkTags join table.
/// </summary>
public class BookmarkTag
{
    public int BookmarkId { get; set; }
    public Bookmark Bookmark { get; set; } = null!;

    public int TagId { get; set; }
    public Tag Tag { get; set; } = null!;
}
