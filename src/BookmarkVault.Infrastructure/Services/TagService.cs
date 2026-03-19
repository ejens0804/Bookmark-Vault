using BookmarkVault.Core.DTOs;
using BookmarkVault.Core.Interfaces;
using BookmarkVault.Core.Models;

namespace BookmarkVault.Infrastructure.Services;

public class TagService : ITagService
{
    private readonly ITagRepository _tagRepo;

    public TagService(ITagRepository tagRepo)
    {
        _tagRepo = tagRepo;
    }

    public async Task<TagDto?> GetByIdAsync(int id)
    {
        var tag = await _tagRepo.GetByIdAsync(id);
        return tag == null ? null : MapToDto(tag);
    }

    public async Task<IEnumerable<TagDto>> GetAllAsync()
    {
        var tags = await _tagRepo.GetAllAsync();
        return tags.Select(MapToDto);
    }

    public async Task<TagDto> CreateAsync(CreateTagDto dto)
    {
        // Check if tag name already exists
        var existing = await _tagRepo.GetByNameAsync(dto.Name.Trim());
        if (existing != null)
        {
            throw new ArgumentException($"A tag named '{dto.Name.Trim()}' already exists.");
        }

        var tag = new Tag
        {
            Name = dto.Name.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _tagRepo.AddAsync(tag);

        var created = await _tagRepo.GetByIdAsync(tag.Id);
        return MapToDto(created!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tag = await _tagRepo.GetByIdAsync(id);
        if (tag == null) return false;

        await _tagRepo.DeleteAsync(tag);
        return true;
    }

    private static TagDto MapToDto(Tag tag)
    {
        return new TagDto
        {
            Id = tag.Id,
            Name = tag.Name,
            CreatedAt = tag.CreatedAt,
            BookmarkCount = tag.BookmarkTags.Count
        };
    }
}
