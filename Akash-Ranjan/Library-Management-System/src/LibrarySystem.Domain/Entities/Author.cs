using LibrarySystem.Domain.Common;

namespace LibrarySystem.Domain.Entities;

public class Author : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Nationality { get; set; }
    public string? Biography { get; set; }
    public DateTime? BirthDate { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
