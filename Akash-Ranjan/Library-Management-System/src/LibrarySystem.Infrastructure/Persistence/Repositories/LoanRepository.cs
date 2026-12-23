using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public sealed class LoanRepository : Repository<Loan>, ILoanRepository
{
    public LoanRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<Loan?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default) =>
        await DbSet
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Include(l => l.Fine)
            .FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<Loan>> GetAllWithDetailsAsync(LoanStatus? status = null, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var query = DbSet
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Include(l => l.Fine)
            .AsQueryable();

        if (status == LoanStatus.Returned)
        {
            query = query.Where(l => l.ReturnDate != null);
        }
        else if (status == LoanStatus.Overdue)
        {
            query = query.Where(l => l.ReturnDate == null && l.DueDate < now);
        }
        else if (status == LoanStatus.Active)
        {
            query = query.Where(l => l.ReturnDate == null);
        }

        return await query.OrderByDescending(l => l.LoanDate).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Loan>> GetByMemberIdAsync(int memberId, CancellationToken ct = default) =>
        await DbSet
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Include(l => l.Fine)
            .Where(l => l.MemberId == memberId)
            .OrderByDescending(l => l.LoanDate)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Loan>> GetOverdueLoansAsync(DateTime asOfUtc, CancellationToken ct = default) =>
        await DbSet
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Include(l => l.Fine)
            .Where(l => l.ReturnDate == null && l.DueDate < asOfUtc)
            .OrderBy(l => l.DueDate)
            .ToListAsync(ct);

    public async Task<int> GetActiveLoanCountAsync(DateTime asOfUtc, CancellationToken ct = default) =>
        await DbSet.CountAsync(l => l.ReturnDate == null, ct);

    public async Task<int> GetOverdueLoanCountAsync(DateTime asOfUtc, CancellationToken ct = default) =>
        await DbSet.CountAsync(l => l.ReturnDate == null && l.DueDate < asOfUtc, ct);
}
