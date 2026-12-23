using FluentValidation;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

[ApiController]
[Route("api/books")]
public sealed class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<BookDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? authorId,
        [FromQuery] int? genreId,
        [FromQuery] bool? available,
        CancellationToken ct)
    {
        var books = await _bookService.SearchAsync(search, authorId, genreId, available, ct);
        return Ok(books);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<BookDetailDto>> GetById(int id, CancellationToken ct)
    {
        var book = await _bookService.GetByIdAsync(id, ct);
        return Ok(book);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Staff)]
    public async Task<ActionResult<BookDto>> Create(
        [FromBody] CreateBookDto dto,
        [FromServices] IValidator<CreateBookDto> validator,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(dto, ct);
        var created = await _bookService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<ActionResult<BookDto>> Update(
        int id,
        [FromBody] UpdateBookDto dto,
        [FromServices] IValidator<UpdateBookDto> validator,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(dto, ct);
        var updated = await _bookService.UpdateAsync(id, dto, ct);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _bookService.DeleteAsync(id, ct);
        return NoContent();
    }
}
