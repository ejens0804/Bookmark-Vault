using System.ComponentModel.DataAnnotations;

namespace BookmarkVault.Core.DTOs;

/// <summary>
/// Response DTO returned when reading a bookmark.
/// </summary>
public class BookmarkDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsFavorite { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public List<string> Tags { get; set; } = new();
}

/// <summary>
/// Request DTO for creating a new bookmark.
/// </summary>
public class CreateBookmarkDto
{
    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Url]
    [MaxLength(2048)]
    public string Url { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public bool IsFavorite { get; set; } = false;

    public int? CategoryId { get; set; }

    /// <summary>
    /// List of tag names to associate with the bookmark.
    /// Tags that don't exist yet will be created automatically.
    /// </summary>
    public List<string> Tags { get; set; } = new();
}

/// <summary>
/// Request DTO for updating an existing bookmark.
/// </summary>
public class UpdateBookmarkDto
{
    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Url]
    [MaxLength(2048)]
    public string Url { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public bool IsFavorite { get; set; }

    public int? CategoryId { get; set; }

    public List<string> Tags { get; set; } = new();
}

/// <summary>
/// Query parameters for searching and filtering bookmarks.
/// </summary>
public class BookmarkSearchParams
{
    public string? Keyword { get; set; }
    public string? TagName { get; set; }
    public int? CategoryId { get; set; }
    public bool? IsFavorite { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
