using FluentValidation;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Catalog;
using LibrarySystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

[ApiController]
[Route("api")]
public sealed class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet("authors")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<AuthorDto>>> GetAuthors(CancellationToken ct) =>
        Ok(await _catalogService.GetAuthorsAsync(ct));

    [HttpPost("authors")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<ActionResult<AuthorDto>> CreateAuthor(
        [FromBody] CreateAuthorDto dto,
        [FromServices] IValidator<CreateAuthorDto> validator,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(dto, ct);
        return Ok(await _catalogService.CreateAuthorAsync(dto, ct));
    }

    [HttpGet("publishers")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<PublisherDto>>> GetPublishers(CancellationToken ct) =>
        Ok(await _catalogService.GetPublishersAsync(ct));

    [HttpPost("publishers")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<ActionResult<PublisherDto>> CreatePublisher(
        [FromBody] CreatePublisherDto dto,
        [FromServices] IValidator<CreatePublisherDto> validator,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(dto, ct);
        return Ok(await _catalogService.CreatePublisherAsync(dto, ct));
    }

    [HttpGet("genres")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<GenreDto>>> GetGenres(CancellationToken ct) =>
        Ok(await _catalogService.GetGenresAsync(ct));

    [HttpPost("genres")]
    [Authorize(Roles = Roles.Staff)]
    public async Task<ActionResult<GenreDto>> CreateGenre(
        [FromBody] CreateGenreDto dto,
        [FromServices] IValidator<CreateGenreDto> validator,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(dto, ct);
        return Ok(await _catalogService.CreateGenreAsync(dto, ct));
    }
}
