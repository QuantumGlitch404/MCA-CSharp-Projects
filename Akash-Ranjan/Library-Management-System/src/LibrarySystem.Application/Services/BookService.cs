using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Application.Services;

public sealed class BookService : IBookService
{
    private readonly IUnitOfWork _uow;
    private readonly IFineCalculator _fineCalculator;
    private readonly ISettingsService _settingsService;

    public BookService(IUnitOfWork uow, IFineCalculator fineCalculator, ISettingsService settingsService)
    {
        _uow = uow;
        _fineCalculator = fineCalculator;
        _settingsService = settingsService;
    }

    public async Task<IReadOnlyList<BookDto>> SearchAsync(
        string? searchTerm = null,
        int? authorId = null,
        int? genreId = null,
        bool? onlyAvailable = null,
        CancellationToken ct = default)
    {
        var books = await _uow.Books.SearchAsync(searchTerm, authorId, genreId, onlyAvailable, ct);
        return books.Select(MapToDto).ToList();
    }

    public async Task<BookDetailDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var book = await _uow.Books.GetByIdWithDetailsAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Book), id);

        var settings = await _settingsService.GetCurrentSettingsAsync(ct);
        var now = DateTime.UtcNow;

        return new BookDetailDto
        {
            Id = book.Id,
            ISBN = book.ISBN,
            Title = book.Title,
            AuthorId = book.AuthorId,
            AuthorName = book.Author?.FullName ?? string.Empty,
            PublisherId = book.PublisherId,
            PublisherName = book.Publisher?.Name ?? string.Empty,
            GenreId = book.GenreId,
            GenreName = book.Genre?.Name ?? string.Empty,
            PublishedYear = book.PublishedYear,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies,
            Language = book.Language,
            Description = book.Description,
            IsAvailable = book.IsAvailable,
            ActiveLoanCount = book.Loans.Count(l => l.ReturnDate is null),
            LoanHistory = book.Loans
                .OrderByDescending(l => l.LoanDate)
                .Select(l => LoanService.MapToDto(l, book, l.Member, _fineCalculator, settings.FinePerDay, now))
                .ToList()
        };
    }

    public async Task<BookDto> CreateAsync(CreateBookDto dto, CancellationToken ct = default)
    {
        var normalizedIsbn = dto.ISBN.Trim();
        var existing = await _uow.Books.GetByIsbnAsync(normalizedIsbn, ct);
        if (existing is not null)
        {
            throw new BusinessRuleViolationException($"A book with ISBN '{normalizedIsbn}' already exists.");
        }

        _ = await _uow.Authors.GetByIdAsync(dto.AuthorId, ct)
            ?? throw new EntityNotFoundException(nameof(Author), dto.AuthorId);
        _ = await _uow.Publishers.GetByIdAsync(dto.PublisherId, ct)
            ?? throw new EntityNotFoundException(nameof(Publisher), dto.PublisherId);
        _ = await _uow.Genres.GetByIdAsync(dto.GenreId, ct)
            ?? throw new EntityNotFoundException(nameof(Genre), dto.GenreId);

        if (dto.TotalCopies < 1)
        {
            throw new BusinessRuleViolationException("Total copies must be at least 1.");
        }

        var book = new Book
        {
            ISBN = normalizedIsbn,
            Title = dto.Title.Trim(),
            AuthorId = dto.AuthorId,
            PublisherId = dto.PublisherId,
            GenreId = dto.GenreId,
            PublishedYear = dto.PublishedYear,
            TotalCopies = dto.TotalCopies,
            AvailableCopies = dto.TotalCopies,
            Language = dto.Language?.Trim(),
            Description = dto.Description?.Trim()
        };

        await _uow.Books.AddAsync(book, ct);
        await _uow.SaveChangesAsync(ct);

        var loaded = await _uow.Books.GetByIdWithDetailsAsync(book.Id, ct) ?? book;
        return MapToDto(loaded);
    }

    public async Task<BookDto> UpdateAsync(int id, UpdateBookDto dto, CancellationToken ct = default)
    {
        var book = await _uow.Books.GetByIdWithDetailsAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Book), id);

        var normalizedIsbn = dto.ISBN.Trim();
        if (!string.Equals(book.ISBN, normalizedIsbn, StringComparison.OrdinalIgnoreCase))
        {
            var duplicate = await _uow.Books.GetByIsbnAsync(normalizedIsbn, ct);
            if (duplicate is not null && duplicate.Id != id)
            {
                throw new BusinessRuleViolationException($"A book with ISBN '{normalizedIsbn}' already exists.");
            }
        }

        _ = await _uow.Authors.GetByIdAsync(dto.AuthorId, ct)
            ?? throw new EntityNotFoundException(nameof(Author), dto.AuthorId);
        _ = await _uow.Publishers.GetByIdAsync(dto.PublisherId, ct)
            ?? throw new EntityNotFoundException(nameof(Publisher), dto.PublisherId);
        _ = await _uow.Genres.GetByIdAsync(dto.GenreId, ct)
            ?? throw new EntityNotFoundException(nameof(Genre), dto.GenreId);

        var activeLoans = await _uow.Books.GetActiveLoanCountAsync(id, ct);
        if (dto.TotalCopies < activeLoans)
        {
            throw new BusinessRuleViolationException(
                $"Total copies cannot be reduced below the {activeLoans} copy/copies currently on loan.");
        }

        book.ISBN = normalizedIsbn;
        book.Title = dto.Title.Trim();
        book.AuthorId = dto.AuthorId;
        book.PublisherId = dto.PublisherId;
        book.GenreId = dto.GenreId;
        book.PublishedYear = dto.PublishedYear;
        book.TotalCopies = dto.TotalCopies;
        book.AvailableCopies = Math.Max(0, dto.TotalCopies - activeLoans);
        book.Language = dto.Language?.Trim();
        book.Description = dto.Description?.Trim();

        _uow.Books.Update(book);
        await _uow.SaveChangesAsync(ct);

        var loaded = await _uow.Books.GetByIdWithDetailsAsync(book.Id, ct) ?? book;
        return MapToDto(loaded);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var book = await _uow.Books.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Book), id);

        var hasHistory = await _uow.Books.HasLoanHistoryAsync(id, ct);
        if (hasHistory)
        {
            throw new BusinessRuleViolationException(
                $"Book '{book.Title}' cannot be deleted because it has existing loan history.");
        }

        _uow.Books.Remove(book);
        await _uow.SaveChangesAsync(ct);
    }

    private static BookDto MapToDto(Book book) => new()
    {
        Id = book.Id,
        ISBN = book.ISBN,
        Title = book.Title,
        AuthorId = book.AuthorId,
        AuthorName = book.Author?.FullName ?? string.Empty,
        PublisherId = book.PublisherId,
        PublisherName = book.Publisher?.Name ?? string.Empty,
        GenreId = book.GenreId,
        GenreName = book.Genre?.Name ?? string.Empty,
        PublishedYear = book.PublishedYear,
        TotalCopies = book.TotalCopies,
        AvailableCopies = book.AvailableCopies,
        Language = book.Language,
        Description = book.Description,
        IsAvailable = book.IsAvailable,
        ActiveLoanCount = book.Loans?.Count(l => l.ReturnDate is null && l.Status != LoanStatus.Returned) ?? 0
    };
}
