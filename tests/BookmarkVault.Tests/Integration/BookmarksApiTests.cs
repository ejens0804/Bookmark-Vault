using Xunit;
using System.Net;
using System.Net.Http.Json;
using BookmarkVault.Core.DTOs;

namespace BookmarkVault.Tests.Integration;

public class BookmarksApiTests : IDisposable
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public BookmarksApiTests()
    {
        _factory = new TestWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task GetAll_EmptyDatabase_ReturnsEmptyArray()
    {
        var response = await _client.GetAsync("/api/bookmarks");

        response.EnsureSuccessStatusCode();
        var bookmarks = await response.Content.ReadFromJsonAsync<List<BookmarkDto>>();
        Assert.NotNull(bookmarks);
        Assert.Empty(bookmarks);
    }

    [Fact]
    public async Task CreateBookmark_ValidData_Returns201WithLocation()
    {
        var dto = new CreateBookmarkDto
        {
            Title = "Integration Test Bookmark",
            Url = "https://integration-test.com",
            Description = "Created during integration testing",
            Tags = new List<string> { "testing", "integration" }
        };

        var response = await _client.PostAsJsonAsync("/api/bookmarks", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<BookmarkDto>();
        Assert.NotNull(created);
        Assert.Equal("Integration Test Bookmark", created!.Title);
        Assert.Equal(2, created.Tags.Count);
    }

    [Fact]
    public async Task CreateBookmark_MissingTitle_Returns400()
    {
        var dto = new CreateBookmarkDto
        {
            Title = "",
            Url = "https://example.com"
        };

        var response = await _client.PostAsJsonAsync("/api/bookmarks", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBookmark_InvalidUrl_Returns400()
    {
        var dto = new CreateBookmarkDto
        {
            Title = "Bad URL",
            Url = "not-a-valid-url"
        };

        var response = await _client.PostAsJsonAsync("/api/bookmarks", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_NonExistentId_Returns404()
    {
        var response = await _client.GetAsync("/api/bookmarks/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task FullCrudLifecycle_WorksEndToEnd()
    {
        // 1. Create a category
        var catResponse = await _client.PostAsJsonAsync("/api/categories",
            new CreateCategoryDto { Name = "Lifecycle Test", Description = "Testing CRUD" });
        catResponse.EnsureSuccessStatusCode();
        var category = await catResponse.Content.ReadFromJsonAsync<CategoryDto>();

        // 2. Create a bookmark in that category
        var createDto = new CreateBookmarkDto
        {
            Title = "Lifecycle Bookmark",
            Url = "https://lifecycle.com",
            CategoryId = category!.Id,
            Tags = new List<string> { "lifecycle" }
        };
        var createResponse = await _client.PostAsJsonAsync("/api/bookmarks", createDto);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<BookmarkDto>();

        // 3. Read it back
        var getResponse = await _client.GetAsync($"/api/bookmarks/{created!.Id}");
        getResponse.EnsureSuccessStatusCode();
        var fetched = await getResponse.Content.ReadFromJsonAsync<BookmarkDto>();
        Assert.Equal("Lifecycle Bookmark", fetched!.Title);
        Assert.Equal("Lifecycle Test", fetched.CategoryName);

        // 4. Update it
        var updateDto = new UpdateBookmarkDto
        {
            Title = "Updated Lifecycle",
            Url = "https://updated-lifecycle.com",
            IsFavorite = true,
            Tags = new List<string> { "updated" }
        };
        var updateResponse = await _client.PutAsJsonAsync($"/api/bookmarks/{created.Id}", updateDto);
        updateResponse.EnsureSuccessStatusCode();
        var updated = await updateResponse.Content.ReadFromJsonAsync<BookmarkDto>();
        Assert.Equal("Updated Lifecycle", updated!.Title);
        Assert.True(updated.IsFavorite);
        Assert.Contains("updated", updated.Tags);
        Assert.DoesNotContain("lifecycle", updated.Tags);

        // 5. Delete it
        var deleteResponse = await _client.DeleteAsync($"/api/bookmarks/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // 6. Confirm it's gone
        var verifyResponse = await _client.GetAsync($"/api/bookmarks/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, verifyResponse.StatusCode);
    }

    [Fact]
    public async Task Search_ByKeyword_ReturnsMatchingResults()
    {
        // Create two bookmarks
        await _client.PostAsJsonAsync("/api/bookmarks", new CreateBookmarkDto
        {
            Title = "Search Alpha Unique",
            Url = "https://alpha-search-unique.com"
        });
        await _client.PostAsJsonAsync("/api/bookmarks", new CreateBookmarkDto
        {
            Title = "Search Beta Unique",
            Url = "https://beta-search-unique.com"
        });

        var response = await _client.GetAsync("/api/bookmarks/search?keyword=Alpha Unique");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.NotNull(json);
        Assert.Equal(1, json!.TotalCount);
    }

    [Fact]
    public async Task DeleteBookmark_ThenDeleteReturns404()
    {
        // Create then delete
        var createResponse = await _client.PostAsJsonAsync("/api/bookmarks", new CreateBookmarkDto
        {
            Title = "Ghost Bookmark",
            Url = "https://ghost.com"
        });
        var created = await createResponse.Content.ReadFromJsonAsync<BookmarkDto>();
        await _client.DeleteAsync($"/api/bookmarks/{created!.Id}");

        // Second delete should 404
        var response = await _client.DeleteAsync($"/api/bookmarks/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>
    /// Minimal class to deserialize the paginated search response.
    /// </summary>
    private class SearchResult
    {
        public List<BookmarkDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
