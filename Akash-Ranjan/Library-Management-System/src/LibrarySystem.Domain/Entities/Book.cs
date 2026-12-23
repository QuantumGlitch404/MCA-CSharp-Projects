using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Exceptions;

namespace LibrarySystem.Domain.Entities;

public class Book : BaseEntity
{
    public string ISBN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public int PublisherId { get; set; }
    public int GenreId { get; set; }
    public int PublishedYear { get; set; }
    public int TotalCopies { get; set; } = 1;
    public int AvailableCopies { get; set; } = 1;
    public string? Language { get; set; }
    public string? Description { get; set; }

    public bool IsAvailable => AvailableCopies > 0;

    public Author Author { get; set; } = null!;
    public Publisher Publisher { get; set; } = null!;
    public Genre Genre { get; set; } = null!;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public void DecrementAvailableCopies()
    {
        if (AvailableCopies <= 0)
        {
            throw new BusinessRuleViolationException($"No copies of '{Title}' are currently available for borrowing.");
        }

        AvailableCopies--;
    }

    public void IncrementAvailableCopies()
    {
        if (AvailableCopies < TotalCopies)
        {
            AvailableCopies++;
        }
    }
}
