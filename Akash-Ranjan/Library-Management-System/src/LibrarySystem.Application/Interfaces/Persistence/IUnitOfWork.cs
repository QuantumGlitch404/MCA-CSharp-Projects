using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Persistence;

public interface IUnitOfWork : IDisposable
{
    IBookRepository Books { get; }
    IMemberRepository Members { get; }
    ILoanRepository Loans { get; }
    IFineRepository Fines { get; }
    IReservationRepository Reservations { get; }
    IRepository<Author> Authors { get; }
    IRepository<Publisher> Publishers { get; }
    IRepository<Genre> Genres { get; }
    IRepository<LibrarySettings> Settings { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
