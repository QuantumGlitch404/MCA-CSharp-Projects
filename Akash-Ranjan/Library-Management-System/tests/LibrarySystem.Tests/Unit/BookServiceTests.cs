using FluentAssertions;
using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Exceptions;
using Moq;
using Xunit;

namespace LibrarySystem.Tests.Unit;

public class BookServiceTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IBookRepository> _books = new();
    private readonly Mock<IRepository<Author>> _authors = new();
    private readonly Mock<IRepository<Publisher>> _publishers = new();
    private readonly Mock<IRepository<Genre>> _genres = new();
    private readonly Mock<ISettingsService> _settings = new();
    private readonly BookService _service;

    public BookServiceTests()
    {
        _uow.SetupGet(x => x.Books).Returns(_books.Object);
        _uow.SetupGet(x => x.Authors).Returns(_authors.Object);
        _uow.SetupGet(x => x.Publishers).Returns(_publishers.Object);
        _uow.SetupGet(x => x.Genres).Returns(_genres.Object);
        _service = new BookService(_uow.Object, new FineCalculator(), _settings.Object);
    }

    [Fact]
    public async Task DeleteAsync_WhenBookHasLoanHistory_ThrowsBusinessRuleViolation()
    {
        _books.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Book { Id = 1, Title = "Clean Code" });
        _books.Setup(x => x.HasLoanHistoryAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => _service.DeleteAsync(1);

        await act.Should().ThrowAsync<BusinessRuleViolationException>()
            .WithMessage("*loan history*");
        _books.Verify(x => x.Remove(It.IsAny<Book>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenNoLoanHistory_RemovesBook()
    {
        var book = new Book { Id = 2, Title = "Unused Book" };
        _books.Setup(x => x.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        _books.Setup(x => x.HasLoanHistoryAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _service.DeleteAsync(2);

        _books.Verify(x => x.Remove(book), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenTotalCopiesBelowActiveLoans_ThrowsBusinessRuleViolation()
    {
        var book = new Book { Id = 1, ISBN = "978-1", Title = "Test", TotalCopies = 4, AvailableCopies = 1 };
        _books.Setup(x => x.GetByIdWithDetailsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        _authors.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new Author { Id = 1 });
        _publishers.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new Publisher { Id = 1 });
        _genres.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new Genre { Id = 1 });
        _books.Setup(x => x.GetActiveLoanCountAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(3);

        var act = () => _service.UpdateAsync(1, new UpdateBookDto
        {
            ISBN = "978-1",
            Title = "Test",
            AuthorId = 1,
            PublisherId = 1,
            GenreId = 1,
            PublishedYear = 2020,
            TotalCopies = 2
        });

        await act.Should().ThrowAsync<BusinessRuleViolationException>()
            .WithMessage("*currently on loan*");
    }

    [Fact]
    public async Task CreateAsync_WhenDuplicateIsbn_ThrowsBusinessRuleViolation()
    {
        _books.Setup(x => x.GetByIsbnAsync("978-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Book { Id = 99, ISBN = "978-1" });

        var act = () => _service.CreateAsync(new CreateBookDto
        {
            ISBN = "978-1",
            Title = "Duplicate",
            AuthorId = 1,
            PublisherId = 1,
            GenreId = 1,
            PublishedYear = 2024,
            TotalCopies = 1
        });

        await act.Should().ThrowAsync<BusinessRuleViolationException>()
            .WithMessage("*already exists*");
    }
}
