using BookmarkVault.Core.DTOs;
using BookmarkVault.Core.Interfaces;
using BookmarkVault.Core.Models;

namespace BookmarkVault.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepo;

    public CategoryService(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var category = await _categoryRepo.GetByIdAsync(id);
        return category == null ? null : MapToDto(category);
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var categories = await _categoryRepo.GetAllAsync();
        return categories.Select(MapToDto);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        // Enforce unique category names
        var nameExists = await _categoryRepo.NameExistsAsync(dto.Name.Trim());
        if (nameExists)
        {
            throw new ArgumentException($"A category named '{dto.Name.Trim()}' already exists.");
        }

        var category = new Category
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _categoryRepo.AddAsync(category);

        var created = await _categoryRepo.GetByIdAsync(category.Id);
        return MapToDto(created!);
    }

    public async Task<CategoryDto?> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _categoryRepo.GetByIdAsync(id);
        if (category == null) return null;

        // Check for name conflict with other categories
        var nameExists = await _categoryRepo.NameExistsAsync(dto.Name.Trim(), excludeId: id);
        if (nameExists)
        {
            throw new ArgumentException($"A category named '{dto.Name.Trim()}' already exists.");
        }

        category.Name = dto.Name.Trim();
        category.Description = dto.Description?.Trim();

        await _categoryRepo.UpdateAsync(category);

        var updated = await _categoryRepo.GetByIdAsync(id);
        return MapToDto(updated!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _categoryRepo.GetByIdAsync(id);
        if (category == null) return false;

        await _categoryRepo.DeleteAsync(category);
        return true;
    }

    private static CategoryDto MapToDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            CreatedAt = category.CreatedAt,
            BookmarkCount = category.Bookmarks.Count
        };
    }
}
