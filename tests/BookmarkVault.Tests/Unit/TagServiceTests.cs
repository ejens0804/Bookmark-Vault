using Xunit;
using BookmarkVault.Core.DTOs;
using BookmarkVault.Infrastructure.Repositories;
using BookmarkVault.Infrastructure.Services;

namespace BookmarkVault.Tests.Unit;

public class TagServiceTests
{
    private static (TagService service, Infrastructure.Data.AppDbContext context) CreateService()
    {
        var context = TestDbContextFactory.CreateContext();
        var tagRepo = new TagRepository(context);
        var service = new TagService(tagRepo);
        return (service, context);
    }

    [Fact]
    public async Task CreateAsync_ValidTag_ReturnsDto()
    {
        var (service, _) = CreateService();

        var result = await service.CreateAsync(new CreateTagDto { Name = "csharp" });

        Assert.NotNull(result);
        Assert.Equal("csharp", result.Name);
        Assert.Equal(0, result.BookmarkCount);
    }

    [Fact]
    public async Task CreateAsync_DuplicateName_ThrowsArgumentException()
    {
        var (service, _) = CreateService();
        await service.CreateAsync(new CreateTagDto { Name = "csharp" });

        var ex = await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateTagDto { Name = "csharp" }));
        Assert.Contains("already exists", ex.Message);
    }

    [Fact]
    public async Task DeleteAsync_ExistingTag_ReturnsTrueAndRemoves()
    {
        var (service, _) = CreateService();
        var created = await service.CreateAsync(new CreateTagDto { Name = "delete-me" });

        var deleted = await service.DeleteAsync(created.Id);
        var afterDelete = await service.GetByIdAsync(created.Id);

        Assert.True(deleted);
        Assert.Null(afterDelete);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTags()
    {
        var (service, _) = CreateService();
        await service.CreateAsync(new CreateTagDto { Name = "csharp" });
        await service.CreateAsync(new CreateTagDto { Name = "python" });

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count());
    }
}
