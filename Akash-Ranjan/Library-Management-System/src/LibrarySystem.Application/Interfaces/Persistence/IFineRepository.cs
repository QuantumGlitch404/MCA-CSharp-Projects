using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Persistence;

public interface IFineRepository : IRepository<Fine>
{
    Task<Fine?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Fine>> GetAllWithDetailsAsync(bool? isPaid = null, CancellationToken ct = default);
    Task<decimal> GetTotalUnpaidAmountAsync(CancellationToken ct = default);
}
