using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Application.Interfaces.Persistence;

public interface ILoanRepository : IRepository<Loan>
{
    Task<Loan?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Loan>> GetAllWithDetailsAsync(LoanStatus? status = null, CancellationToken ct = default);
    Task<IReadOnlyList<Loan>> GetByMemberIdAsync(int memberId, CancellationToken ct = default);
    Task<IReadOnlyList<Loan>> GetOverdueLoansAsync(DateTime asOfUtc, CancellationToken ct = default);
    Task<int> GetActiveLoanCountAsync(DateTime asOfUtc, CancellationToken ct = default);
    Task<int> GetOverdueLoanCountAsync(DateTime asOfUtc, CancellationToken ct = default);
}
