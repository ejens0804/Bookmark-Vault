using BookmarkVault.Core.DTOs;

namespace BookmarkVault.Core.Interfaces;

public interface ITagService
{
    Task<TagDto?> GetByIdAsync(int id);
    Task<IEnumerable<TagDto>> GetAllAsync();
    Task<TagDto> CreateAsync(CreateTagDto dto);
    Task<bool> DeleteAsync(int id);
}
