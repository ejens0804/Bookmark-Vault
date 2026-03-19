using BookmarkVault.Core.DTOs;
using BookmarkVault.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookmarkVault.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookmarksController : ControllerBase
{
    private readonly IBookmarkService _bookmarkService;

    public BookmarksController(IBookmarkService bookmarkService)
    {
        _bookmarkService = bookmarkService;
    }

    /// <summary>
    /// Get all bookmarks.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookmarkDto>>> GetAll()
    {
        var bookmarks = await _bookmarkService.GetAllAsync();
        return Ok(bookmarks);
    }

    /// <summary>
    /// Get a single bookmark by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<BookmarkDto>> GetById(int id)
    {
        var bookmark = await _bookmarkService.GetByIdAsync(id);
        if (bookmark == null) return NotFound();
        return Ok(bookmark);
    }

    /// <summary>
    /// Search bookmarks with optional filters for keyword, tag, category, and favorite status.
    /// Supports pagination via page and pageSize query parameters.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult> Search([FromQuery] BookmarkSearchParams searchParams)
    {
        var (items, totalCount) = await _bookmarkService.SearchAsync(searchParams);

        return Ok(new
        {
            items,
            totalCount,
            page = Math.Max(1, searchParams.Page),
            pageSize = Math.Clamp(searchParams.PageSize, 1, 100)
        });
    }

    /// <summary>
    /// Create a new bookmark. Tags that don't exist will be created automatically.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BookmarkDto>> Create([FromBody] CreateBookmarkDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var created = await _bookmarkService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing bookmark.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<BookmarkDto>> Update(int id, [FromBody] UpdateBookmarkDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var updated = await _bookmarkService.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Delete a bookmark by ID.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _bookmarkService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
