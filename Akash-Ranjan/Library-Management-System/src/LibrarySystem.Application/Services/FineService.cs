using LibrarySystem.Application.DTOs.Fines;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Application.Services;

public sealed class FineService : IFineService
{
    private readonly IUnitOfWork _uow;

    public FineService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IReadOnlyList<FineDto>> GetAllAsync(bool? isPaid = null, CancellationToken ct = default)
    {
        var fines = await _uow.Fines.GetAllWithDetailsAsync(isPaid, ct);
        return fines.Select(MapToDto).ToList();
    }

    public async Task<FineDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var fine = await _uow.Fines.GetByIdWithDetailsAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Fine), id);

        return MapToDto(fine);
    }

    public async Task<FineDto> PayAsync(int id, CancellationToken ct = default)
    {
        var fine = await _uow.Fines.GetByIdWithDetailsAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Fine), id);

        if (fine.IsPaid)
        {
            throw new BusinessRuleViolationException($"Fine #{fine.Id} has already been paid.");
        }

        fine.IsPaid = true;
        fine.PaidDate = DateTime.UtcNow;

        _uow.Fines.Update(fine);
        await _uow.SaveChangesAsync(ct);

        return MapToDto(fine);
    }

    private static FineDto MapToDto(Fine fine) => new()
    {
        Id = fine.Id,
        LoanId = fine.LoanId,
        BookId = fine.Loan?.BookId ?? 0,
        BookTitle = fine.Loan?.Book?.Title ?? string.Empty,
        MemberId = fine.Loan?.MemberId ?? 0,
        MemberName = fine.Loan?.Member?.FullName ?? string.Empty,
        MemberCode = fine.Loan?.Member?.MemberCode ?? string.Empty,
        DueDate = fine.Loan?.DueDate ?? default,
        ReturnDate = fine.Loan?.ReturnDate,
        Amount = fine.Amount,
        IsPaid = fine.IsPaid,
        PaidDate = fine.PaidDate
    };
}
