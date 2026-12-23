using LibrarySystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace LibrarySystem.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public int? MemberId { get; set; }
    public bool IsAdmin { get; set; }

    public Member? Member { get; set; }
}
