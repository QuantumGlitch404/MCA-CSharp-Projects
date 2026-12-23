using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public sealed class MemberRepository : Repository<Member>, IMemberRepository
{
    public MemberRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<Member?> GetByIdWithLoansAsync(int id, CancellationToken ct = default) =>
        await DbSet
            .Include(m => m.Loans)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<Member?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await DbSet.FirstOrDefaultAsync(m => m.Email.ToLower() == email.ToLower(), ct);

    public async Task<Member?> GetByMemberCodeAsync(string memberCode, CancellationToken ct = default) =>
        await DbSet.FirstOrDefaultAsync(m => m.MemberCode.ToLower() == memberCode.ToLower(), ct);

    public async Task<Member?> GetByUserIdAsync(string userId, CancellationToken ct = default) =>
        await DbSet
            .Include(m => m.Loans)
            .FirstOrDefaultAsync(m => m.UserId == userId, ct);

    public async Task<IReadOnlyList<Member>> SearchAsync(
        string? searchTerm = null,
        MemberStatus? status = null,
        CancellationToken ct = default)
    {
        var query = DbSet
            .Include(m => m.Loans)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(m =>
                m.MemberCode.ToLower().Contains(term) ||
                m.FirstName.ToLower().Contains(term) ||
                m.LastName.ToLower().Contains(term) ||
                m.Email.ToLower().Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(m => m.Status == status.Value);
        }

        return await query.OrderBy(m => m.MemberCode).ToListAsync(ct);
    }

    public async Task<string> GenerateNextMemberCodeAsync(CancellationToken ct = default)
    {
        var existingCodes = await DbSet.IgnoreQueryFilters()
            .Select(m => m.MemberCode)
            .ToListAsync(ct);

        var maxNum = 0;
        foreach (var code in existingCodes)
        {
            if (code.StartsWith("M", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(code[1..], out var num) &&
                num > maxNum)
            {
                maxNum = num;
            }
        }

        return $"M{(maxNum + 1):D3}";
    }
}
