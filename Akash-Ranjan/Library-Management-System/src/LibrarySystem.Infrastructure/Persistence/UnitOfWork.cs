using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence.Repositories;

namespace LibrarySystem.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbContext _context;

    public UnitOfWork(LibraryDbContext context)
    {
        _context = context;
        Books = new BookRepository(context);
        Members = new MemberRepository(context);
        Loans = new LoanRepository(context);
        Fines = new FineRepository(context);
        Reservations = new ReservationRepository(context);
        Authors = new Repository<Author>(context);
        Publishers = new Repository<Publisher>(context);
        Genres = new Repository<Genre>(context);
        Settings = new Repository<LibrarySettings>(context);
    }

    public IBookRepository Books { get; }
    public IMemberRepository Members { get; }
    public ILoanRepository Loans { get; }
    public IFineRepository Fines { get; }
    public IReservationRepository Reservations { get; }
    public IRepository<Author> Authors { get; }
    public IRepository<Publisher> Publishers { get; }
    public IRepository<Genre> Genres { get; }
    public IRepository<LibrarySettings> Settings { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);

    public void Dispose() => _context.Dispose();
}
