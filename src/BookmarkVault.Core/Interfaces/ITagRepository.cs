using BookmarkVault.Core.Models;

namespace BookmarkVault.Core.Interfaces;

public interface ITagRepository
{
    Task<Tag?> GetByIdAsync(int id);
    Task<Tag?> GetByNameAsync(string name);
    Task<IEnumerable<Tag>> GetAllAsync();
    Task<Tag> AddAsync(Tag tag);
    Task DeleteAsync(Tag tag);
    Task<bool> ExistsAsync(int id);
    Task<List<Tag>> GetOrCreateTagsByNameAsync(List<string> tagNames);
}
