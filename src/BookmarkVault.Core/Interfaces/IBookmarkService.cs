using BookmarkVault.Core.DTOs;

namespace BookmarkVault.Core.Interfaces;

public interface IBookmarkService
{
    Task<BookmarkDto?> GetByIdAsync(int id);
    Task<IEnumerable<BookmarkDto>> GetAllAsync();
    Task<(IEnumerable<BookmarkDto> Items, int TotalCount)> SearchAsync(BookmarkSearchParams searchParams);
    Task<BookmarkDto> CreateAsync(CreateBookmarkDto dto);
    Task<BookmarkDto?> UpdateAsync(int id, UpdateBookmarkDto dto);
    Task<bool> DeleteAsync(int id);
}
