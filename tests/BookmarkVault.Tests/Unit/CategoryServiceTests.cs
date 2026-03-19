using Xunit;
using BookmarkVault.Core.DTOs;
using BookmarkVault.Infrastructure.Repositories;
using BookmarkVault.Infrastructure.Services;

namespace BookmarkVault.Tests.Unit;

public class CategoryServiceTests
{
    private static (CategoryService service, Infrastructure.Data.AppDbContext context) CreateService()
    {
        var context = TestDbContextFactory.CreateContext();
        var categoryRepo = new CategoryRepository(context);
        var service = new CategoryService(categoryRepo);
        return (service, context);
    }

    [Fact]
    public async Task CreateAsync_ValidCategory_ReturnsDto()
    {
        var (service, _) = CreateService();

        var result = await service.CreateAsync(new CreateCategoryDto
        {
            Name = "Development",
            Description = "Dev resources"
        });

        Assert.NotNull(result);
        Assert.Equal("Development", result.Name);
        Assert.Equal("Dev resources", result.Description);
        Assert.Equal(0, result.BookmarkCount);
    }

    [Fact]
    public async Task CreateAsync_DuplicateName_ThrowsArgumentException()
    {
        var (service, _) = CreateService();
        await service.CreateAsync(new CreateCategoryDto { Name = "Development" });

        var ex = await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateCategoryDto { Name = "Development" }));
        Assert.Contains("already exists", ex.Message);
    }

    [Fact]
    public async Task UpdateAsync_RenameToExistingName_ThrowsArgumentException()
    {
        var (service, _) = CreateService();
        await service.CreateAsync(new CreateCategoryDto { Name = "Alpha" });
        var beta = await service.CreateAsync(new CreateCategoryDto { Name = "Beta" });

        var ex = await Assert.ThrowsAsync<ArgumentException>(
            () => service.UpdateAsync(beta.Id, new UpdateCategoryDto { Name = "Alpha" }));
        Assert.Contains("already exists", ex.Message);
    }

    [Fact]
    public async Task UpdateAsync_SameNameOnSameCategory_Succeeds()
    {
        // Renaming a category to its own current name should not fail
        var (service, _) = CreateService();
        var created = await service.CreateAsync(new CreateCategoryDto
        {
            Name = "KeepMyName",
            Description = "Old"
        });

        var result = await service.UpdateAsync(created.Id, new UpdateCategoryDto
        {
            Name = "KeepMyName",
            Description = "New description"
        });

        Assert.NotNull(result);
        Assert.Equal("New description", result!.Description);
    }

    [Fact]
    public async Task DeleteAsync_ExistingCategory_ReturnsTrueAndRemoves()
    {
        var (service, _) = CreateService();
        var created = await service.CreateAsync(new CreateCategoryDto { Name = "ToDelete" });

        var deleted = await service.DeleteAsync(created.Id);
        var afterDelete = await service.GetByIdAsync(created.Id);

        Assert.True(deleted);
        Assert.Null(afterDelete);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCategories()
    {
        var (service, _) = CreateService();
        await service.CreateAsync(new CreateCategoryDto { Name = "Alpha" });
        await service.CreateAsync(new CreateCategoryDto { Name = "Beta" });
        await service.CreateAsync(new CreateCategoryDto { Name = "Gamma" });

        var result = await service.GetAllAsync();

        Assert.Equal(3, result.Count());
    }
}
