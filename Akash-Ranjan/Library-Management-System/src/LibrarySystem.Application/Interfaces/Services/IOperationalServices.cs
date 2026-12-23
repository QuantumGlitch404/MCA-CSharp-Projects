using LibrarySystem.Application.DTOs.Dashboard;
using LibrarySystem.Application.DTOs.Fines;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.DTOs.Members;
using LibrarySystem.Application.DTOs.Reservations;
using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Application.Interfaces.Services;

public interface IMemberService
{
    Task<IReadOnlyList<MemberDto>> SearchAsync(string? searchTerm = null, MemberStatus? status = null, CancellationToken ct = default);
    Task<MemberDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<MemberDto?> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<MemberDto> CreateAsync(CreateMemberDto dto, string? userId = null, CancellationToken ct = default);
    Task<MemberDto> UpdateAsync(int id, UpdateMemberDto dto, CancellationToken ct = default);
    Task<MemberDto> UpdateStatusAsync(int id, MemberStatus status, CancellationToken ct = default);
}

public interface ILoanService
{
    Task<IReadOnlyList<LoanDto>> GetAllAsync(LoanStatus? status = null, CancellationToken ct = default);
    Task<IReadOnlyList<LoanDto>> GetByMemberIdAsync(int memberId, CancellationToken ct = default);
    Task<IReadOnlyList<LoanDto>> GetOverdueAsync(CancellationToken ct = default);
    Task<LoanDto> BorrowAsync(BorrowBookDto dto, CancellationToken ct = default);
    Task<LoanDto> ReturnAsync(int loanId, DateTime? returnDateUtc = null, CancellationToken ct = default);
}

public interface IFineService
{
    Task<IReadOnlyList<FineDto>> GetAllAsync(bool? isPaid = null, CancellationToken ct = default);
    Task<FineDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<FineDto> PayAsync(int id, CancellationToken ct = default);
}

public interface IReservationService
{
    Task<IReadOnlyList<ReservationDto>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ReservationDto>> GetByMemberIdAsync(int memberId, CancellationToken ct = default);
    Task<ReservationDto> CreateAsync(CreateReservationDto dto, CancellationToken ct = default);
    Task<ReservationDto> CancelAsync(int id, CancellationToken ct = default);
}

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default);
}
