using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Enums;
using LibrarySystem.Web.Components.Pages.Loans;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using MudBlazor.Services;
using Xunit;

namespace LibrarySystem.Tests.Components;

public class LoanListTests : TestContext
{
    public LoanListTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        var auth = this.AddTestAuthorization();
        auth.SetAuthorized("librarian@library.local");
        auth.SetRoles("Librarian");
    }

    [Fact]
    public void LoanList_HighlightsOverdueLoanRows()
    {
        var loanService = new Mock<ILoanService>();
        loanService.Setup(x => x.GetAllAsync(It.IsAny<LoanStatus?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new LoanDto
                {
                    Id = 1,
                    BookId = 10,
                    BookTitle = "Designing Data-Intensive Applications",
                    MemberId = 2,
                    MemberCode = "M002",
                    MemberName = "Priya Nair",
                    LoanDate = DateTime.UtcNow.AddDays(-20),
                    DueDate = DateTime.UtcNow.AddDays(-6),
                    Status = LoanStatus.Overdue,
                    IsOverdue = true,
                    DaysOverdue = 6,
                    EstimatedFine = 30.00m
                },
                new LoanDto
                {
                    Id = 2,
                    BookId = 11,
                    BookTitle = "Clean Code",
                    MemberId = 1,
                    MemberCode = "M001",
                    MemberName = "Aarav Sharma",
                    LoanDate = DateTime.UtcNow.AddDays(-3),
                    DueDate = DateTime.UtcNow.AddDays(11),
                    Status = LoanStatus.Active,
                    IsOverdue = false,
                    DaysOverdue = 0,
                    EstimatedFine = 0m
                }
            });

        Services.AddSingleton(loanService.Object);

        RenderComponent<MudBlazor.MudPopoverProvider>();
        var page = RenderComponent<LoanList>();

        page.Markup.Should().Contain("overdue-row");
        page.Markup.Should().Contain("Designing Data-Intensive Applications");
        page.Markup.Should().Contain("Overdue");
        page.Markup.Should().Contain("Return");
    }
}
