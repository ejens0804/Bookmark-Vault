using Xunit;
using BookmarkVault.Core.DTOs;
using BookmarkVault.Core.Models;
using BookmarkVault.Infrastructure.Repositories;
using BookmarkVault.Infrastructure.Services;

namespace BookmarkVault.Tests.Unit;

public class BookmarkServiceTests
{
    /// <summary>
    /// Helper that spins up all three repositories and the BookmarkService
    /// against a fresh in-memory database.
    /// </summary>
    private static (BookmarkService service, Infrastructure.Data.AppDbContext context) CreateService()
    {
        var context = TestDbContextFactory.CreateContext();
        var bookmarkRepo = new BookmarkRepository(context);
        var tagRepo = new TagRepository(context);
        var categoryRepo = new CategoryRepository(context);
        var service = new BookmarkService(bookmarkRepo, tagRepo, categoryRepo);
        return (service, context);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ReturnsBookmarkDto()
    {
        // Arrange
        var (service, _) = CreateService();
        var dto = new CreateBookmarkDto
        {
            Title = "Test Bookmark",
            Url = "https://example.com",
            Description = "A test bookmark"
        };

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Bookmark", result.Title);
        Assert.Equal("https://example.com", result.Url);
        Assert.Equal("A test bookmark", result.Description);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task CreateAsync_WithTags_AutoCreatesTags()
    {
        // Arrange
        var (service, _) = CreateService();
        var dto = new CreateBookmarkDto
        {
            Title = "Tagged Bookmark",
            Url = "https://example.com",
            Tags = new List<string> { "csharp", "tutorial", "ef-core" }
        };

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.Equal(3, result.Tags.Count);
        Assert.Contains("csharp", result.Tags);
        Assert.Contains("tutorial", result.Tags);
        Assert.Contains("ef-core", result.Tags);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidCategoryId_ThrowsArgumentException()
    {
        // Arrange
        var (service, _) = CreateService();
        var dto = new CreateBookmarkDto
        {
            Title = "Bad Category",
            Url = "https://example.com",
            CategoryId = 999
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(dto));
        Assert.Contains("999", ex.Message);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingBookmark_ReturnsDto()
    {
        // Arrange
        var (service, _) = CreateService();
        var created = await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "Find Me",
            Url = "https://findme.com"
        });

        // Act
        var result = await service.GetByIdAsync(created.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Find Me", result!.Title);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistentId_ReturnsNull()
    {
        // Arrange
        var (service, _) = CreateService();

        // Act
        var result = await service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ExistingBookmark_UpdatesAllFields()
    {
        // Arrange
        var (service, _) = CreateService();
        var created = await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "Original Title",
            Url = "https://original.com",
            Description = "Original description",
            IsFavorite = false,
            Tags = new List<string> { "old-tag" }
        });

        var updateDto = new UpdateBookmarkDto
        {
            Title = "Updated Title",
            Url = "https://updated.com",
            Description = "Updated description",
            IsFavorite = true,
            Tags = new List<string> { "new-tag-1", "new-tag-2" }
        };

        // Act
        var result = await service.UpdateAsync(created.Id, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Title", result!.Title);
        Assert.Equal("https://updated.com", result.Url);
        Assert.Equal("Updated description", result.Description);
        Assert.True(result.IsFavorite);
        Assert.Equal(2, result.Tags.Count);
        Assert.Contains("new-tag-1", result.Tags);
        Assert.DoesNotContain("old-tag", result.Tags);
    }

    [Fact]
    public async Task UpdateAsync_NonExistentId_ReturnsNull()
    {
        // Arrange
        var (service, _) = CreateService();

        // Act
        var result = await service.UpdateAsync(999, new UpdateBookmarkDto
        {
            Title = "Doesn't Matter",
            Url = "https://doesntmatter.com"
        });

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_ExistingBookmark_ReturnsTrueAndRemoves()
    {
        // Arrange
        var (service, _) = CreateService();
        var created = await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "Delete Me",
            Url = "https://deleteme.com"
        });

        // Act
        var deleted = await service.DeleteAsync(created.Id);
        var afterDelete = await service.GetByIdAsync(created.Id);

        // Assert
        Assert.True(deleted);
        Assert.Null(afterDelete);
    }

    [Fact]
    public async Task DeleteAsync_NonExistentId_ReturnsFalse()
    {
        // Arrange
        var (service, _) = CreateService();

        // Act
        var result = await service.DeleteAsync(999);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task SearchAsync_ByKeyword_FiltersCorrectly()
    {
        // Arrange
        var (service, _) = CreateService();
        await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "Learn CSharp",
            Url = "https://learn-csharp.com"
        });
        await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "Learn Python",
            Url = "https://learn-python.com"
        });
        await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "Cook Pasta",
            Url = "https://pasta.com"
        });

        // Act
        var (items, totalCount) = await service.SearchAsync(new BookmarkSearchParams
        {
            Keyword = "Learn"
        });

        // Assert
        Assert.Equal(2, totalCount);
        Assert.All(items, b => Assert.Contains("Learn", b.Title));
    }

    [Fact]
    public async Task SearchAsync_ByTagName_FiltersCorrectly()
    {
        // Arrange
        var (service, _) = CreateService();
        await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "EF Core Guide",
            Url = "https://efcore.com",
            Tags = new List<string> { "csharp", "ef-core" }
        });
        await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "React Guide",
            Url = "https://react.com",
            Tags = new List<string> { "javascript", "react" }
        });

        // Act
        var (items, totalCount) = await service.SearchAsync(new BookmarkSearchParams
        {
            TagName = "csharp"
        });

        // Assert
        Assert.Equal(1, totalCount);
        Assert.Equal("EF Core Guide", items.First().Title);
    }

    [Fact]
    public async Task SearchAsync_ByFavorite_FiltersCorrectly()
    {
        // Arrange
        var (service, _) = CreateService();
        await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "Favorite",
            Url = "https://fav.com",
            IsFavorite = true
        });
        await service.CreateAsync(new CreateBookmarkDto
        {
            Title = "Not Favorite",
            Url = "https://notfav.com",
            IsFavorite = false
        });

        // Act
        var (items, totalCount) = await service.SearchAsync(new BookmarkSearchParams
        {
            IsFavorite = true
        });

        // Assert
        Assert.Equal(1, totalCount);
        Assert.Equal("Favorite", items.First().Title);
    }

    [Fact]
    public async Task CreateAsync_WithCategory_AssociatesCorrectly()
    {
        // Arrange
        var (service, context) = CreateService();

        // Create a category first via the context directly
        var category = new Category { Name = "Development", CreatedAt = DateTime.UtcNow };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var dto = new CreateBookmarkDto
        {
            Title = "With Category",
            Url = "https://withcat.com",
            CategoryId = category.Id
        };

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.Equal(category.Id, result.CategoryId);
        Assert.Equal("Development", result.CategoryName);
    }
}
