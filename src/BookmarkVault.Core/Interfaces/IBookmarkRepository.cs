using BookmarkVault.Core.Models;

namespace BookmarkVault.Core.Interfaces;

public interface IBookmarkRepository
{
    Task<Bookmark?> GetByIdAsync(int id);
    Task<IEnumerable<Bookmark>> GetAllAsync();
    Task<IEnumerable<Bookmark>> SearchAsync(
        string? keyword, string? tagName, int? categoryId, bool? isFavorite,
        int page, int pageSize);
    Task<int> GetSearchCountAsync(
        string? keyword, string? tagName, int? categoryId, bool? isFavorite);
    Task<Bookmark> AddAsync(Bookmark bookmark);
    Task UpdateAsync(Bookmark bookmark);
    Task DeleteAsync(Bookmark bookmark);
    Task<bool> ExistsAsync(int id);
}
