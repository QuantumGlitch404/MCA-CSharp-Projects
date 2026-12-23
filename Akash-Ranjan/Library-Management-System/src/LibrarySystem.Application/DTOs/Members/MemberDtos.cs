using LibrarySystem.Domain.Enums;

namespace LibrarySystem.Application.DTOs.Members;

public class MemberDto
{
    public int Id { get; set; }
    public string MemberCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public DateTime MembershipDate { get; set; }
    public MemberStatus Status { get; set; }
    public string? UserId { get; set; }
    public int ActiveLoanCount { get; set; }
}

public class CreateMemberDto
{
    public string? MemberCode { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
}

public class UpdateMemberDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
}

public class UpdateMemberStatusDto
{
    public MemberStatus Status { get; set; }
}
