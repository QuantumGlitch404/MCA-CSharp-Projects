using LibrarySystem.Application.DTOs.Loans;

namespace LibrarySystem.Application.DTOs.Books;

public class BookDto
{
    public int Id { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public int PublisherId { get; set; }
    public string PublisherName { get; set; } = string.Empty;
    public int GenreId { get; set; }
    public string GenreName { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public string? Language { get; set; }
    public string? Description { get; set; }
    public bool IsAvailable { get; set; }
    public int ActiveLoanCount { get; set; }
}

public class BookDetailDto : BookDto
{
    public IReadOnlyList<LoanDto> LoanHistory { get; set; } = Array.Empty<LoanDto>();
}

public class CreateBookDto
{
    public string ISBN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public int PublisherId { get; set; }
    public int GenreId { get; set; }
    public int PublishedYear { get; set; } = DateTime.UtcNow.Year;
    public int TotalCopies { get; set; } = 1;
    public string? Language { get; set; } = "English";
    public string? Description { get; set; }
}

public class UpdateBookDto
{
    public string ISBN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public int PublisherId { get; set; }
    public int GenreId { get; set; }
    public int PublishedYear { get; set; }
    public int TotalCopies { get; set; }
    public string? Language { get; set; }
    public string? Description { get; set; }
}
