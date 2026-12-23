using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public sealed class FineRepository : Repository<Fine>, IFineRepository
{
    public FineRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<Fine?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default) =>
        await DbSet
            .Include(f => f.Loan).ThenInclude(l => l.Book)
            .Include(f => f.Loan).ThenInclude(l => l.Member)
            .FirstOrDefaultAsync(f => f.Id == id, ct);

    public async Task<IReadOnlyList<Fine>> GetAllWithDetailsAsync(bool? isPaid = null, CancellationToken ct = default)
    {
        var query = DbSet
            .Include(f => f.Loan).ThenInclude(l => l.Book)
            .Include(f => f.Loan).ThenInclude(l => l.Member)
            .AsQueryable();

        if (isPaid.HasValue)
        {
            query = query.Where(f => f.IsPaid == isPaid.Value);
        }

        return await query.OrderByDescending(f => f.CreatedAt).ToListAsync(ct);
    }

    public async Task<decimal> GetTotalUnpaidAmountAsync(CancellationToken ct = default)
    {
        var amounts = await DbSet
            .Where(f => !f.IsPaid)
            .Select(f => f.Amount)
            .ToListAsync(ct);

        return amounts.Sum();
    }
}

public sealed class ReservationRepository : Repository<Reservation>, IReservationRepository
{
    public ReservationRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Reservation>> GetAllWithDetailsAsync(CancellationToken ct = default) =>
        await DbSet
            .Include(r => r.Book)
            .Include(r => r.Member)
            .OrderByDescending(r => r.ReservationDate)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Reservation>> GetByMemberIdAsync(int memberId, CancellationToken ct = default) =>
        await DbSet
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.MemberId == memberId)
            .OrderByDescending(r => r.ReservationDate)
            .ToListAsync(ct);

    public async Task<bool> HasPendingReservationAsync(int bookId, int memberId, CancellationToken ct = default) =>
        await DbSet.AnyAsync(r =>
            r.BookId == bookId &&
            r.MemberId == memberId &&
            r.Status == ReservationStatus.Pending, ct);
}
