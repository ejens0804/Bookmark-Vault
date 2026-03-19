namespace BookmarkVault.Core.Models;

public class Bookmark
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsFavorite { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key to Category
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    // Many-to-many with Tags
    public ICollection<BookmarkTag> BookmarkTags { get; set; } = new List<BookmarkTag>();
}
