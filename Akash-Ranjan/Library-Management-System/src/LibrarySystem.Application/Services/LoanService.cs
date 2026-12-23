using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Application.Services;

public sealed class LoanService : ILoanService
{
    private readonly IUnitOfWork _uow;
    private readonly IFineCalculator _fineCalculator;
    private readonly ISettingsService _settingsService;

    public LoanService(IUnitOfWork uow, IFineCalculator fineCalculator, ISettingsService settingsService)
    {
        _uow = uow;
        _fineCalculator = fineCalculator;
        _settingsService = settingsService;
    }

    public async Task<IReadOnlyList<LoanDto>> GetAllAsync(LoanStatus? status = null, CancellationToken ct = default)
    {
        var settings = await _settingsService.GetCurrentSettingsAsync(ct);
        var now = DateTime.UtcNow;
        var loans = await _uow.Loans.GetAllWithDetailsAsync(status, ct);

        return loans
            .Select(l => MapToDto(l, l.Book, l.Member, _fineCalculator, settings.FinePerDay, now))
            .ToList();
    }

    public async Task<IReadOnlyList<LoanDto>> GetByMemberIdAsync(int memberId, CancellationToken ct = default)
    {
        var settings = await _settingsService.GetCurrentSettingsAsync(ct);
        var now = DateTime.UtcNow;
        var loans = await _uow.Loans.GetByMemberIdAsync(memberId, ct);

        return loans
            .Select(l => MapToDto(l, l.Book, l.Member, _fineCalculator, settings.FinePerDay, now))
            .ToList();
    }

    public async Task<IReadOnlyList<LoanDto>> GetOverdueAsync(CancellationToken ct = default)
    {
        var settings = await _settingsService.GetCurrentSettingsAsync(ct);
        var now = DateTime.UtcNow;
        var loans = await _uow.Loans.GetOverdueLoansAsync(now, ct);

        return loans
            .Select(l => MapToDto(l, l.Book, l.Member, _fineCalculator, settings.FinePerDay, now))
            .ToList();
    }

    public async Task<LoanDto> BorrowAsync(BorrowBookDto dto, CancellationToken ct = default)
    {
        var book = await _uow.Books.GetByIdAsync(dto.BookId, ct)
            ?? throw new EntityNotFoundException(nameof(Book), dto.BookId);

        var member = await _uow.Members.GetByIdAsync(dto.MemberId, ct)
            ?? throw new EntityNotFoundException(nameof(Member), dto.MemberId);

        if (member.Status != MemberStatus.Active)
        {
            throw new BusinessRuleViolationException(
                $"Member '{member.FullName}' ({member.MemberCode}) is suspended and cannot borrow books.");
        }

        if (book.AvailableCopies <= 0)
        {
            throw new BusinessRuleViolationException(
                $"Book '{book.Title}' has no available copies to borrow.");
        }

        var settings = await _settingsService.GetCurrentSettingsAsync(ct);
        var loanPeriod = dto.LoanPeriodDays is > 0 ? dto.LoanPeriodDays.Value : settings.LoanPeriodDays;
        var loanDate = DateTime.UtcNow;

        book.DecrementAvailableCopies();
        _uow.Books.Update(book);

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = loanDate,
            DueDate = loanDate.AddDays(loanPeriod),
            Status = LoanStatus.Active,
            FineAmount = 0m
        };

        await _uow.Loans.AddAsync(loan, ct);
        await _uow.SaveChangesAsync(ct);

        return MapToDto(loan, book, member, _fineCalculator, settings.FinePerDay, loanDate);
    }

    public async Task<LoanDto> ReturnAsync(int loanId, DateTime? returnDateUtc = null, CancellationToken ct = default)
    {
        var loan = await _uow.Loans.GetByIdWithDetailsAsync(loanId, ct)
            ?? throw new EntityNotFoundException(nameof(Loan), loanId);

        if (loan.ReturnDate is not null || loan.Status == LoanStatus.Returned)
        {
            throw new BusinessRuleViolationException($"Loan #{loan.Id} has already been returned.");
        }

        var book = loan.Book ?? await _uow.Books.GetByIdAsync(loan.BookId, ct)
            ?? throw new EntityNotFoundException(nameof(Book), loan.BookId);

        var settings = await _settingsService.GetCurrentSettingsAsync(ct);
        var effectiveReturnDate = returnDateUtc ?? DateTime.UtcNow;

        loan.ReturnDate = effectiveReturnDate;
        loan.Status = LoanStatus.Returned;

        book.IncrementAvailableCopies();
        _uow.Books.Update(book);

        var fineAmount = _fineCalculator.CalculateFine(loan.DueDate, effectiveReturnDate, settings.FinePerDay);
        loan.FineAmount = fineAmount;

        if (fineAmount > 0m)
        {
            var fine = new Fine
            {
                LoanId = loan.Id,
                Amount = fineAmount,
                IsPaid = false
            };
            loan.Fine = fine;
            await _uow.Fines.AddAsync(fine, ct);
        }

        _uow.Loans.Update(loan);
        await _uow.SaveChangesAsync(ct);

        return MapToDto(loan, book, loan.Member, _fineCalculator, settings.FinePerDay, effectiveReturnDate);
    }

    internal static LoanDto MapToDto(
        Loan loan,
        Book? book,
        Member? member,
        IFineCalculator fineCalculator,
        decimal finePerDay,
        DateTime asOfUtc)
    {
        var isOverdue = loan.IsOverdue(asOfUtc);
        var overdueDays = loan.ReturnDate is null
            ? fineCalculator.CalculateOverdueDays(loan.DueDate, asOfUtc)
            : fineCalculator.CalculateOverdueDays(loan.DueDate, loan.ReturnDate.Value);
        var estimatedFine = loan.ReturnDate is null
            ? fineCalculator.CalculateFine(loan.DueDate, asOfUtc, finePerDay)
            : loan.FineAmount;

        var effectiveStatus = loan.ReturnDate is not null
            ? LoanStatus.Returned
            : (isOverdue ? LoanStatus.Overdue : LoanStatus.Active);

        return new LoanDto
        {
            Id = loan.Id,
            BookId = loan.BookId,
            BookTitle = book?.Title ?? string.Empty,
            BookIsbn = book?.ISBN ?? string.Empty,
            MemberId = loan.MemberId,
            MemberCode = member?.MemberCode ?? string.Empty,
            MemberName = member?.FullName ?? string.Empty,
            LoanDate = loan.LoanDate,
            DueDate = loan.DueDate,
            ReturnDate = loan.ReturnDate,
            Status = effectiveStatus,
            FineAmount = loan.FineAmount,
            IsOverdue = isOverdue,
            DaysOverdue = overdueDays,
            EstimatedFine = estimatedFine,
            FineId = loan.Fine?.Id,
            FineIsPaid = loan.Fine?.IsPaid
        };
    }
}
