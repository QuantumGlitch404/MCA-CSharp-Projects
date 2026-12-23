using LibrarySystem.Application.DTOs.Members;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Application.Services;

public sealed class MemberService : IMemberService
{
    private readonly IUnitOfWork _uow;

    public MemberService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IReadOnlyList<MemberDto>> SearchAsync(
        string? searchTerm = null,
        MemberStatus? status = null,
        CancellationToken ct = default)
    {
        var members = await _uow.Members.SearchAsync(searchTerm, status, ct);
        return members.Select(MapToDto).ToList();
    }

    public async Task<MemberDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var member = await _uow.Members.GetByIdWithLoansAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Member), id);

        return MapToDto(member);
    }

    public async Task<MemberDto?> GetByUserIdAsync(string userId, CancellationToken ct = default)
    {
        var member = await _uow.Members.GetByUserIdAsync(userId, ct);
        return member is null ? null : MapToDto(member);
    }

    public async Task<MemberDto> CreateAsync(CreateMemberDto dto, string? userId = null, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var existingByEmail = await _uow.Members.GetByEmailAsync(email, ct);
        if (existingByEmail is not null)
        {
            throw new BusinessRuleViolationException($"A member with email '{dto.Email}' already exists.");
        }

        var code = string.IsNullOrWhiteSpace(dto.MemberCode)
            ? await _uow.Members.GenerateNextMemberCodeAsync(ct)
            : dto.MemberCode.Trim().ToUpperInvariant();

        var existingByCode = await _uow.Members.GetByMemberCodeAsync(code, ct);
        if (existingByCode is not null)
        {
            throw new BusinessRuleViolationException($"A member with code '{code}' already exists.");
        }

        var member = new Member
        {
            MemberCode = code,
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = email,
            Phone = dto.Phone?.Trim(),
            Address = dto.Address?.Trim(),
            MembershipDate = DateTime.UtcNow,
            Status = MemberStatus.Active,
            UserId = userId
        };

        await _uow.Members.AddAsync(member, ct);
        await _uow.SaveChangesAsync(ct);

        return MapToDto(member);
    }

    public async Task<MemberDto> UpdateAsync(int id, UpdateMemberDto dto, CancellationToken ct = default)
    {
        var member = await _uow.Members.GetByIdWithLoansAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Member), id);

        var email = dto.Email.Trim().ToLowerInvariant();
        if (!string.Equals(member.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            var existing = await _uow.Members.GetByEmailAsync(email, ct);
            if (existing is not null && existing.Id != id)
            {
                throw new BusinessRuleViolationException($"A member with email '{dto.Email}' already exists.");
            }
        }

        member.FirstName = dto.FirstName.Trim();
        member.LastName = dto.LastName.Trim();
        member.Email = email;
        member.Phone = dto.Phone?.Trim();
        member.Address = dto.Address?.Trim();

        _uow.Members.Update(member);
        await _uow.SaveChangesAsync(ct);

        return MapToDto(member);
    }

    public async Task<MemberDto> UpdateStatusAsync(int id, MemberStatus status, CancellationToken ct = default)
    {
        var member = await _uow.Members.GetByIdWithLoansAsync(id, ct)
            ?? throw new EntityNotFoundException(nameof(Member), id);

        member.Status = status;
        _uow.Members.Update(member);
        await _uow.SaveChangesAsync(ct);

        return MapToDto(member);
    }

    private static MemberDto MapToDto(Member member) => new()
    {
        Id = member.Id,
        MemberCode = member.MemberCode,
        FirstName = member.FirstName,
        LastName = member.LastName,
        FullName = member.FullName,
        Email = member.Email,
        Phone = member.Phone,
        Address = member.Address,
        MembershipDate = member.MembershipDate,
        Status = member.Status,
        UserId = member.UserId,
        ActiveLoanCount = member.Loans?.Count(l => l.ReturnDate is null && l.Status != LoanStatus.Returned) ?? 0
    };
}
