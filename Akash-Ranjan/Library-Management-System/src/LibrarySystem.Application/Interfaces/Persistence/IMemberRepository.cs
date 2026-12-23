using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Application.Interfaces.Persistence;

public interface IMemberRepository : IRepository<Member>
{
    Task<Member?> GetByIdWithLoansAsync(int id, CancellationToken ct = default);
    Task<Member?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Member?> GetByMemberCodeAsync(string memberCode, CancellationToken ct = default);
    Task<Member?> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<IReadOnlyList<Member>> SearchAsync(string? searchTerm = null, MemberStatus? status = null, CancellationToken ct = default);
    Task<string> GenerateNextMemberCodeAsync(CancellationToken ct = default);
}
