using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Persistence;

public interface IBookRepository : IRepository<Book>
{
    Task<Book?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default);
    Task<IReadOnlyList<Book>> SearchAsync(
        string? searchTerm = null,
        int? authorId = null,
        int? genreId = null,
        bool? onlyAvailable = null,
        CancellationToken ct = default);
    Task<bool> HasLoanHistoryAsync(int bookId, CancellationToken ct = default);
    Task<int> GetActiveLoanCountAsync(int bookId, CancellationToken ct = default);
}
