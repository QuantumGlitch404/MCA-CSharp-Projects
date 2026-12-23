using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public sealed class BookRepository : Repository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<Book?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default) =>
        await DbSet
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.Genre)
            .Include(b => b.Loans).ThenInclude(l => l.Member)
            .Include(b => b.Loans).ThenInclude(l => l.Fine)
            .FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default) =>
        await DbSet.FirstOrDefaultAsync(b => b.ISBN.ToLower() == isbn.ToLower(), ct);

    public async Task<IReadOnlyList<Book>> SearchAsync(
        string? searchTerm = null,
        int? authorId = null,
        int? genreId = null,
        bool? onlyAvailable = null,
        CancellationToken ct = default)
    {
        var query = DbSet
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.Genre)
            .Include(b => b.Loans)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(term) ||
                b.ISBN.ToLower().Contains(term) ||
                (b.Author.FirstName + " " + b.Author.LastName).ToLower().Contains(term));
        }

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        if (genreId.HasValue)
        {
            query = query.Where(b => b.GenreId == genreId.Value);
        }

        if (onlyAvailable == true)
        {
            query = query.Where(b => b.AvailableCopies > 0);
        }

        return await query.OrderBy(b => b.Title).ToListAsync(ct);
    }

    public async Task<bool> HasLoanHistoryAsync(int bookId, CancellationToken ct = default) =>
        await Context.Loans.IgnoreQueryFilters().AnyAsync(l => l.BookId == bookId, ct);

    public async Task<int> GetActiveLoanCountAsync(int bookId, CancellationToken ct = default) =>
        await Context.Loans.CountAsync(l => l.BookId == bookId && l.ReturnDate == null, ct);
}
