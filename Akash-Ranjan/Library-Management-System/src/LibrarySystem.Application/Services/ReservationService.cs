using LibrarySystem.Application.DTOs.Reservations;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Application.Services;

public sealed class ReservationService : IReservationService
{
    private readonly IUnitOfWork _uow;
    private readonly ISettingsService _settingsService;

    public ReservationService(IUnitOfWork uow, ISettingsService settingsService)
    {
        _uow = uow;
        _settingsService = settingsService;
    }

    public async Task<IReadOnlyList<ReservationDto>> GetAllAsync(CancellationToken ct = default)
    {
        var reservations = await _uow.Reservations.GetAllWithDetailsAsync(ct);
        return reservations.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<ReservationDto>> GetByMemberIdAsync(int memberId, CancellationToken ct = default)
    {
        var reservations = await _uow.Reservations.GetByMemberIdAsync(memberId, ct);
        return reservations.Select(MapToDto).ToList();
    }

    public async Task<ReservationDto> CreateAsync(CreateReservationDto dto, CancellationToken ct = default)
    {
        var book = await _uow.Books.GetByIdAsync(dto.BookId, ct)
            ?? throw new EntityNotFoundException(nameof(Book), dto.BookId);
        var member = await _uow.Members.GetByIdAsync(dto.MemberId, ct)
            ?? throw new EntityNotFoundException(nameof(Member), dto.MemberId);

        if (member.Status != MemberStatus.Active)
        {
            throw new BusinessRuleViolationException("Suspended members cannot place reservations.");
        }

        var exists = await _uow.Reservations.HasPendingReservationAsync(dto.BookId, dto.MemberId, ct);
        if (exists)
        {
            throw new BusinessRuleViolationException("Member already has a pending reservation for this book.");
        }

        var settings = await _settingsService.GetCurrentSettingsAsync(ct);
        var now = DateTime.UtcNow;

        var reservation = new Reservation
        {
            BookId = book.Id,
            MemberId = member.Id,
            ReservationDate = now,
            ExpiryDate = now.AddDays(settings.ReservationExpiryDays),
            Status = ReservationStatus.Pending
        };

        await _uow.Reservations.AddAsync(reservation, ct);
        await _uow.SaveChangesAsync(ct);

        reservation.Book = book;
        reservation.Member = member;
        return MapToDto(reservation);
    }

    public async Task<ReservationDto> CancelAsync(int id, CancellationToken ct = default)
    {
        var reservation = await _uow.Reservations.GetByIdAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Reservation), id);

        reservation.Status = ReservationStatus.Cancelled;
        _uow.Reservations.Update(reservation);
        await _uow.SaveChangesAsync(ct);

        var loaded = (await _uow.Reservations.GetAllWithDetailsAsync(ct)).FirstOrDefault(r => r.Id == id) ?? reservation;
        return MapToDto(loaded);
    }

    private static ReservationDto MapToDto(Reservation r) => new()
    {
        Id = r.Id,
        BookId = r.BookId,
        BookTitle = r.Book?.Title ?? string.Empty,
        MemberId = r.MemberId,
        MemberName = r.Member?.FullName ?? string.Empty,
        ReservationDate = r.ReservationDate,
        ExpiryDate = r.ExpiryDate,
        Status = r.Status
    };
}
