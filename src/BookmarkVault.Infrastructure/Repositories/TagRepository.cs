using BookmarkVault.Core.Interfaces;
using BookmarkVault.Core.Models;
using BookmarkVault.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookmarkVault.Infrastructure.Repositories;

public class TagRepository : ITagRepository
{
    private readonly AppDbContext _context;

    public TagRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        return await _context.Tags
            .Include(t => t.BookmarkTags)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tag?> GetByNameAsync(string name)
    {
        return await _context.Tags
            .FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower());
    }

    public async Task<IEnumerable<Tag>> GetAllAsync()
    {
        return await _context.Tags
            .Include(t => t.BookmarkTags)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<Tag> AddAsync(Tag tag)
    {
        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();
        return tag;
    }

    public async Task DeleteAsync(Tag tag)
    {
        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Tags.AnyAsync(t => t.Id == id);
    }

    /// <summary>
    /// For each tag name, finds the existing tag or creates a new one.
    /// This allows users to pass tag names when creating bookmarks without
    /// needing to create tags separately first.
    /// </summary>
    public async Task<List<Tag>> GetOrCreateTagsByNameAsync(List<string> tagNames)
    {
        var tags = new List<Tag>();

        foreach (var name in tagNames.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var trimmedName = name.Trim();
            if (string.IsNullOrWhiteSpace(trimmedName)) continue;

            var existing = await _context.Tags
                .FirstOrDefaultAsync(t => t.Name.ToLower() == trimmedName.ToLower());

            if (existing != null)
            {
                tags.Add(existing);
            }
            else
            {
                var newTag = new Tag { Name = trimmedName };
                _context.Tags.Add(newTag);
                await _context.SaveChangesAsync();
                tags.Add(newTag);
            }
        }

        return tags;
    }
}
