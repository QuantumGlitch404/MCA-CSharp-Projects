using FluentAssertions;
using LibrarySystem.Application.Common;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using LibrarySystem.Domain.Exceptions;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Xunit;

namespace LibrarySystem.Tests.Integration;

public sealed class SqliteTestFixture : IDisposable
{
    private readonly SqliteConnection _connection;
    public LibraryDbContext Context { get; }
    public UnitOfWork UnitOfWork { get; }

    public SqliteTestFixture()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new LibraryDbContext(options);
        Context.Database.EnsureCreated();
        UnitOfWork = new UnitOfWork(Context);
    }

    public async Task<(Book Book, Member Member, Member SuspendedMember)> SeedBasicAsync()
    {
        var author = new Author { FirstName = "Martin", LastName = "Fowler" };
        var publisher = new Publisher { Name = "Addison-Wesley" };
        var genre = new Genre { Name = "Architecture" };
        Context.AddRange(author, publisher, genre);
        await Context.SaveChangesAsync();

        var book = new Book
        {
            ISBN = "978-0321127426",
            Title = "Patterns of Enterprise Application Architecture",
            AuthorId = author.Id,
            PublisherId = publisher.Id,
            GenreId = genre.Id,
            PublishedYear = 2002,
            TotalCopies = 2,
            AvailableCopies = 2
        };
        var active = new Member
        {
            MemberCode = "M100",
            FirstName = "Active",
            LastName = "Reader",
            Email = "active@test.local",
            Status = MemberStatus.Active
        };
        var suspended = new Member
        {
            MemberCode = "M101",
            FirstName = "Blocked",
            LastName = "Reader",
            Email = "blocked@test.local",
            Status = MemberStatus.Suspended
        };

        Context.AddRange(book, active, suspended);
        await Context.SaveChangesAsync();

        return (book, active, suspended);
    }

    public void Dispose()
    {
        UnitOfWork.Dispose();
        _connection.Dispose();
    }
}

public class BorrowReturnFineFlowTests
{
    [Fact]
    public async Task FullFlow_BorrowThenLateReturnThenPayFine_PersistsCorrectly()
    {
        using var fixture = new SqliteTestFixture();
        var (book, member, _) = await fixture.SeedBasicAsync();

        var options = Options.Create(new LibraryOptions { LoanPeriodDays = 14, FinePerDay = 5.00m });
        var fineCalc = new FineCalculator();
        var settings = new SettingsService(fixture.UnitOfWork, options);
        var loanService = new LoanService(fixture.UnitOfWork, fineCalc, settings);
        var fineService = new FineService(fixture.UnitOfWork);

        // 1. Borrow
        var loan = await loanService.BorrowAsync(new BorrowBookDto { BookId = book.Id, MemberId = member.Id });
        loan.Status.Should().Be(LoanStatus.Active);
        (await fixture.Context.Books.FindAsync(book.Id))!.AvailableCopies.Should().Be(1);

        // 2. Simulate returning 3 days after due date
        var returned = await loanService.ReturnAsync(loan.Id, loan.DueDate.AddDays(3));
        returned.Status.Should().Be(LoanStatus.Returned);
        returned.FineAmount.Should().Be(15.00m);
        (await fixture.Context.Books.FindAsync(book.Id))!.AvailableCopies.Should().Be(2);

        // 3. Verify Fine record persisted & pay it
        var fines = await fineService.GetAllAsync(isPaid: false);
        fines.Should().ContainSingle(f => f.LoanId == loan.Id && f.Amount == 15.00m);

        var paid = await fineService.PayAsync(fines[0].Id);
        paid.IsPaid.Should().BeTrue();
        paid.PaidDate.Should().NotBeNull();
    }

    [Fact]
    public async Task BookRepository_CrudAndDeletionGuard_WorksWithRealSqliteConstraints()
    {
        using var fixture = new SqliteTestFixture();
        var (book, member, _) = await fixture.SeedBasicAsync();

        var options = Options.Create(new LibraryOptions { LoanPeriodDays = 14, FinePerDay = 5.00m });
        var fineCalc = new FineCalculator();
        var settings = new SettingsService(fixture.UnitOfWork, options);
        var loanService = new LoanService(fixture.UnitOfWork, fineCalc, settings);
        var bookService = new BookService(fixture.UnitOfWork, fineCalc, settings);

        var results = await bookService.SearchAsync(searchTerm: "Enterprise");
        results.Should().ContainSingle(b => b.ISBN == book.ISBN);

        // Create a loan → book deletion must be blocked
        await loanService.BorrowAsync(new BorrowBookDto { BookId = book.Id, MemberId = member.Id });
        var act = () => bookService.DeleteAsync(book.Id);
        await act.Should().ThrowAsync<BusinessRuleViolationException>();
    }

    [Fact]
    public async Task OverdueLoans_QueryReturnsOnlyUnreturnedPastDueLoans()
    {
        using var fixture = new SqliteTestFixture();
        var (book, member, _) = await fixture.SeedBasicAsync();

        var pastLoan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = DateTime.UtcNow.AddDays(-20),
            DueDate = DateTime.UtcNow.AddDays(-5),
            Status = LoanStatus.Active
        };
        var currentLoan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = DateTime.UtcNow.AddDays(-2),
            DueDate = DateTime.UtcNow.AddDays(12),
            Status = LoanStatus.Active
        };
        fixture.Context.Loans.AddRange(pastLoan, currentLoan);
        await fixture.Context.SaveChangesAsync();

        var overdue = await fixture.UnitOfWork.Loans.GetOverdueLoansAsync(DateTime.UtcNow);
        overdue.Should().ContainSingle(l => l.Id == pastLoan.Id);
    }

    [Fact]
    public async Task MemberRepository_GeneratesSequentialCodes()
    {
        using var fixture = new SqliteTestFixture();
        await fixture.SeedBasicAsync(); // seeds M100, M101

        var nextCode = await fixture.UnitOfWork.Members.GenerateNextMemberCodeAsync();
        nextCode.Should().Be("M102");
    }
}
