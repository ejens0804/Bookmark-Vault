namespace BookmarkVault.Core.Models;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Many-to-many with Bookmarks
    public ICollection<BookmarkTag> BookmarkTags { get; set; } = new List<BookmarkTag>();
}
