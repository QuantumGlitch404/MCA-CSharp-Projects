using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Application.DTOs.Catalog;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Web.Components.Pages.Books;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using MudBlazor.Services;
using Xunit;

namespace LibrarySystem.Tests.Components;

public class BookListTests : TestContext
{
    public BookListTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        this.AddTestAuthorization();
    }

    [Fact]
    public void BookList_RendersBooksAndAvailabilityBadges()
    {
        var bookService = new Mock<IBookService>();
        var catalogService = new Mock<ICatalogService>();
        var loanService = new Mock<ILoanService>();
        var memberService = new Mock<IMemberService>();

        catalogService.Setup(x => x.GetGenresAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new GenreDto { Id = 1, Name = "Software" } });

        bookService.Setup(x => x.SearchAsync(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new BookDto
                {
                    Id = 1, Title = "Clean Code", AuthorName = "Robert Martin", ISBN = "978-0132350884",
                    GenreName = "Software", PublishedYear = 2008, TotalCopies = 5, AvailableCopies = 3, IsAvailable = true
                },
                new BookDto
                {
                    Id = 2, Title = "Rare Manuscript", AuthorName = "Unknown", ISBN = "978-0000000001",
                    GenreName = "Software", PublishedYear = 1999, TotalCopies = 1, AvailableCopies = 0, IsAvailable = false
                }
            });

        Services.AddSingleton(bookService.Object);
        Services.AddSingleton(catalogService.Object);
        Services.AddSingleton(loanService.Object);
        Services.AddSingleton(memberService.Object);

        var cut = RenderComponent<MudBlazor.MudPopoverProvider>();
        var page = RenderComponent<BookList>();

        page.Markup.Should().Contain("Clean Code");
        page.Markup.Should().Contain("Robert Martin");
        page.Markup.Should().Contain("3 / 5 Available");
        page.Markup.Should().Contain("Out of Stock");
    }

    [Fact]
    public void BookList_WhenNoBooksMatch_ShowsEmptyStateMessage()
    {
        var bookService = new Mock<IBookService>();
        var catalogService = new Mock<ICatalogService>();
        catalogService.Setup(x => x.GetGenresAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<GenreDto>());
        bookService.Setup(x => x.SearchAsync(It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<BookDto>());

        Services.AddSingleton(bookService.Object);
        Services.AddSingleton(catalogService.Object);
        Services.AddSingleton(new Mock<ILoanService>().Object);
        Services.AddSingleton(new Mock<IMemberService>().Object);

        RenderComponent<MudBlazor.MudPopoverProvider>();
        var page = RenderComponent<BookList>();

        page.Markup.Should().Contain("No books match your current search criteria.");
    }
}
