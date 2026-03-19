using BookmarkVault.Core.DTOs;
using BookmarkVault.Core.Interfaces;
using BookmarkVault.Core.Models;

namespace BookmarkVault.Infrastructure.Services;

public class BookmarkService : IBookmarkService
{
    private readonly IBookmarkRepository _bookmarkRepo;
    private readonly ITagRepository _tagRepo;
    private readonly ICategoryRepository _categoryRepo;

    public BookmarkService(
        IBookmarkRepository bookmarkRepo,
        ITagRepository tagRepo,
        ICategoryRepository categoryRepo)
    {
        _bookmarkRepo = bookmarkRepo;
        _tagRepo = tagRepo;
        _categoryRepo = categoryRepo;
    }

    public async Task<BookmarkDto?> GetByIdAsync(int id)
    {
        var bookmark = await _bookmarkRepo.GetByIdAsync(id);
        return bookmark == null ? null : MapToDto(bookmark);
    }

    public async Task<IEnumerable<BookmarkDto>> GetAllAsync()
    {
        var bookmarks = await _bookmarkRepo.GetAllAsync();
        return bookmarks.Select(MapToDto);
    }

    public async Task<(IEnumerable<BookmarkDto> Items, int TotalCount)> SearchAsync(
        BookmarkSearchParams searchParams)
    {
        // Clamp page values to reasonable defaults
        var page = Math.Max(1, searchParams.Page);
        var pageSize = Math.Clamp(searchParams.PageSize, 1, 100);

        var bookmarks = await _bookmarkRepo.SearchAsync(
            searchParams.Keyword,
            searchParams.TagName,
            searchParams.CategoryId,
            searchParams.IsFavorite,
            page,
            pageSize);

        var totalCount = await _bookmarkRepo.GetSearchCountAsync(
            searchParams.Keyword,
            searchParams.TagName,
            searchParams.CategoryId,
            searchParams.IsFavorite);

        return (bookmarks.Select(MapToDto), totalCount);
    }

    public async Task<BookmarkDto> CreateAsync(CreateBookmarkDto dto)
    {
        // Validate that the category exists if one was provided
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _categoryRepo.ExistsAsync(dto.CategoryId.Value);
            if (!categoryExists)
            {
                throw new ArgumentException($"Category with ID {dto.CategoryId.Value} does not exist.");
            }
        }

        var bookmark = new Bookmark
        {
            Title = dto.Title.Trim(),
            Url = dto.Url.Trim(),
            Description = dto.Description?.Trim(),
            IsFavorite = dto.IsFavorite,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Resolve tags — find existing or create new ones
        if (dto.Tags.Any())
        {
            var tags = await _tagRepo.GetOrCreateTagsByNameAsync(dto.Tags);
            bookmark.BookmarkTags = tags.Select(t => new BookmarkTag
            {
                Tag = t,
                TagId = t.Id
            }).ToList();
        }

        await _bookmarkRepo.AddAsync(bookmark);

        // Re-fetch to get fully populated navigation properties
        var created = await _bookmarkRepo.GetByIdAsync(bookmark.Id);
        return MapToDto(created!);
    }

    public async Task<BookmarkDto?> UpdateAsync(int id, UpdateBookmarkDto dto)
    {
        var bookmark = await _bookmarkRepo.GetByIdAsync(id);
        if (bookmark == null) return null;

        // Validate category if provided
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _categoryRepo.ExistsAsync(dto.CategoryId.Value);
            if (!categoryExists)
            {
                throw new ArgumentException($"Category with ID {dto.CategoryId.Value} does not exist.");
            }
        }

        // Update scalar properties
        bookmark.Title = dto.Title.Trim();
        bookmark.Url = dto.Url.Trim();
        bookmark.Description = dto.Description?.Trim();
        bookmark.IsFavorite = dto.IsFavorite;
        bookmark.CategoryId = dto.CategoryId;

        // Replace tags: clear existing and set new ones
        bookmark.BookmarkTags.Clear();

        if (dto.Tags.Any())
        {
            var tags = await _tagRepo.GetOrCreateTagsByNameAsync(dto.Tags);
            bookmark.BookmarkTags = tags.Select(t => new BookmarkTag
            {
                BookmarkId = bookmark.Id,
                TagId = t.Id
            }).ToList();
        }

        await _bookmarkRepo.UpdateAsync(bookmark);

        // Re-fetch to get fully populated navigation properties
        var updated = await _bookmarkRepo.GetByIdAsync(id);
        return MapToDto(updated!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var bookmark = await _bookmarkRepo.GetByIdAsync(id);
        if (bookmark == null) return false;

        await _bookmarkRepo.DeleteAsync(bookmark);
        return true;
    }

    /// <summary>
    /// Maps a Bookmark entity (with loaded navigation properties) to a BookmarkDto.
    /// </summary>
    private static BookmarkDto MapToDto(Bookmark bookmark)
    {
        return new BookmarkDto
        {
            Id = bookmark.Id,
            Title = bookmark.Title,
            Url = bookmark.Url,
            Description = bookmark.Description,
            IsFavorite = bookmark.IsFavorite,
            CreatedAt = bookmark.CreatedAt,
            UpdatedAt = bookmark.UpdatedAt,
            CategoryId = bookmark.CategoryId,
            CategoryName = bookmark.Category?.Name,
            Tags = bookmark.BookmarkTags
                .Select(bt => bt.Tag.Name)
                .OrderBy(name => name)
                .ToList()
        };
    }
}
