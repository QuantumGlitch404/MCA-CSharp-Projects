using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Persistence;

public interface IReservationRepository : IRepository<Reservation>
{
    Task<IReadOnlyList<Reservation>> GetAllWithDetailsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Reservation>> GetByMemberIdAsync(int memberId, CancellationToken ct = default);
    Task<bool> HasPendingReservationAsync(int bookId, int memberId, CancellationToken ct = default);
}
