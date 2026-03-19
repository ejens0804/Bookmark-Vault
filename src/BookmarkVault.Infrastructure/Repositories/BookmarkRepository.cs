using BookmarkVault.Core.Interfaces;
using BookmarkVault.Core.Models;
using BookmarkVault.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookmarkVault.Infrastructure.Repositories;

public class BookmarkRepository : IBookmarkRepository
{
    private readonly AppDbContext _context;

    public BookmarkRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Bookmark?> GetByIdAsync(int id)
    {
        return await _context.Bookmarks
            .Include(b => b.Category)
            .Include(b => b.BookmarkTags)
                .ThenInclude(bt => bt.Tag)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<Bookmark>> GetAllAsync()
    {
        return await _context.Bookmarks
            .Include(b => b.Category)
            .Include(b => b.BookmarkTags)
                .ThenInclude(bt => bt.Tag)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Bookmark>> SearchAsync(
        string? keyword, string? tagName, int? categoryId, bool? isFavorite,
        int page, int pageSize)
    {
        var query = BuildSearchQuery(keyword, tagName, categoryId, isFavorite);

        return await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetSearchCountAsync(
        string? keyword, string? tagName, int? categoryId, bool? isFavorite)
    {
        var query = BuildSearchQuery(keyword, tagName, categoryId, isFavorite);
        return await query.CountAsync();
    }

    public async Task<Bookmark> AddAsync(Bookmark bookmark)
    {
        _context.Bookmarks.Add(bookmark);
        await _context.SaveChangesAsync();
        return bookmark;
    }

    public async Task UpdateAsync(Bookmark bookmark)
    {
        bookmark.UpdatedAt = DateTime.UtcNow;
        _context.Bookmarks.Update(bookmark);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Bookmark bookmark)
    {
        _context.Bookmarks.Remove(bookmark);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Bookmarks.AnyAsync(b => b.Id == id);
    }

    /// <summary>
    /// Builds a composable IQueryable that applies search filters.
    /// Shared between SearchAsync and GetSearchCountAsync.
    /// </summary>
    private IQueryable<Bookmark> BuildSearchQuery(
        string? keyword, string? tagName, int? categoryId, bool? isFavorite)
    {
        var query = _context.Bookmarks
            .Include(b => b.Category)
            .Include(b => b.BookmarkTags)
                .ThenInclude(bt => bt.Tag)
            .AsQueryable();

        // Filter by keyword in title or description
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var lowerKeyword = keyword.ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(lowerKeyword) ||
                (b.Description != null && b.Description.ToLower().Contains(lowerKeyword)));
        }

        // Filter by tag name
        if (!string.IsNullOrWhiteSpace(tagName))
        {
            var lowerTag = tagName.ToLower();
            query = query.Where(b =>
                b.BookmarkTags.Any(bt => bt.Tag.Name.ToLower() == lowerTag));
        }

        // Filter by category
        if (categoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }

        // Filter by favorite status
        if (isFavorite.HasValue)
        {
            query = query.Where(b => b.IsFavorite == isFavorite.Value);
        }

        return query;
    }
}
