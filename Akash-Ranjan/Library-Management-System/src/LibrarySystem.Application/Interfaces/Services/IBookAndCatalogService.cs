using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Application.DTOs.Catalog;

namespace LibrarySystem.Application.Interfaces.Services;

public interface IBookService
{
    Task<IReadOnlyList<BookDto>> SearchAsync(string? searchTerm = null, int? authorId = null, int? genreId = null, bool? onlyAvailable = null, CancellationToken ct = default);
    Task<BookDetailDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<BookDto> CreateAsync(CreateBookDto dto, CancellationToken ct = default);
    Task<BookDto> UpdateAsync(int id, UpdateBookDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public interface ICatalogService
{
    Task<IReadOnlyList<AuthorDto>> GetAuthorsAsync(CancellationToken ct = default);
    Task<AuthorDto> CreateAuthorAsync(CreateAuthorDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<PublisherDto>> GetPublishersAsync(CancellationToken ct = default);
    Task<PublisherDto> CreatePublisherAsync(CreatePublisherDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<GenreDto>> GetGenresAsync(CancellationToken ct = default);
    Task<GenreDto> CreateGenreAsync(CreateGenreDto dto, CancellationToken ct = default);
}
