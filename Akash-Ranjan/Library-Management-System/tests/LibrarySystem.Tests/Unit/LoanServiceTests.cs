using FluentAssertions;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.Interfaces.Persistence;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Enums;
using LibrarySystem.Domain.Exceptions;
using Moq;
using Xunit;

namespace LibrarySystem.Tests.Unit;

public class LoanServiceTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IBookRepository> _books = new();
    private readonly Mock<IMemberRepository> _members = new();
    private readonly Mock<ILoanRepository> _loans = new();
    private readonly Mock<IFineRepository> _fines = new();
    private readonly Mock<ISettingsService> _settings = new();
    private readonly LoanService _service;

    public LoanServiceTests()
    {
        _uow.SetupGet(x => x.Books).Returns(_books.Object);
        _uow.SetupGet(x => x.Members).Returns(_members.Object);
        _uow.SetupGet(x => x.Loans).Returns(_loans.Object);
        _uow.SetupGet(x => x.Fines).Returns(_fines.Object);

        _settings.Setup(x => x.GetCurrentSettingsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LibrarySettings { LoanPeriodDays = 14, FinePerDay = 5.00m, ReservationExpiryDays = 3 });

        _service = new LoanService(_uow.Object, new FineCalculator(), _settings.Object);
    }

    [Fact]
    public async Task BorrowAsync_WhenNoCopiesAvailable_ThrowsBusinessRuleViolation()
    {
        _books.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Book { Id = 1, Title = "Clean Code", TotalCopies = 1, AvailableCopies = 0 });
        _members.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Member { Id = 1, FirstName = "A", LastName = "B", Status = MemberStatus.Active });

        var act = () => _service.BorrowAsync(new BorrowBookDto { BookId = 1, MemberId = 1 });

        await act.Should().ThrowAsync<BusinessRuleViolationException>()
            .WithMessage("*no available copies*");
    }

    [Fact]
    public async Task BorrowAsync_WhenMemberIsSuspended_ThrowsBusinessRuleViolation()
    {
        _books.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Book { Id = 1, Title = "Clean Code", TotalCopies = 2, AvailableCopies = 2 });
        _members.Setup(x => x.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Member { Id = 2, MemberCode = "M002", FirstName = "Sam", LastName = "Suspended", Status = MemberStatus.Suspended });

        var act = () => _service.BorrowAsync(new BorrowBookDto { BookId = 1, MemberId = 2 });

        await act.Should().ThrowAsync<BusinessRuleViolationException>()
            .WithMessage("*suspended*");
    }

    [Fact]
    public async Task BorrowAsync_WhenValid_DecrementsAvailableCopiesAndSetsDueDate()
    {
        var book = new Book { Id = 1, Title = "Dune", ISBN = "123", TotalCopies = 3, AvailableCopies = 3 };
        var member = new Member { Id = 1, MemberCode = "M001", FirstName = "Jane", LastName = "Doe", Status = MemberStatus.Active };

        _books.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        _members.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(member);
        _loans.Setup(x => x.AddAsync(It.IsAny<Loan>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _service.BorrowAsync(new BorrowBookDto { BookId = 1, MemberId = 1 });

        book.AvailableCopies.Should().Be(2);
        result.Status.Should().Be(LoanStatus.Active);
        (result.DueDate.Date - result.LoanDate.Date).Days.Should().Be(14);
        _loans.Verify(x => x.AddAsync(It.IsAny<Loan>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReturnAsync_WhenAlreadyReturned_ThrowsBusinessRuleViolation()
    {
        var loan = new Loan
        {
            Id = 5,
            BookId = 1,
            MemberId = 1,
            ReturnDate = DateTime.UtcNow.AddDays(-1),
            Status = LoanStatus.Returned
        };
        _loans.Setup(x => x.GetByIdWithDetailsAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(loan);

        var act = () => _service.ReturnAsync(5);

        await act.Should().ThrowAsync<BusinessRuleViolationException>()
            .WithMessage("*already been returned*");
    }

    [Fact]
    public async Task ReturnAsync_WhenLate_CreatesFineAndIncrementsCopies()
    {
        var book = new Book { Id = 1, Title = "1984", TotalCopies = 2, AvailableCopies = 1 };
        var member = new Member { Id = 1, MemberCode = "M001", FirstName = "A", LastName = "B" };
        var loanDate = DateTime.UtcNow.AddDays(-18);
        var dueDate = loanDate.AddDays(14); // 4 days overdue
        var returnDate = dueDate.AddDays(4);

        var loan = new Loan
        {
            Id = 10,
            BookId = 1,
            MemberId = 1,
            Book = book,
            Member = member,
            LoanDate = loanDate,
            DueDate = dueDate,
            Status = LoanStatus.Active
        };

        _loans.Setup(x => x.GetByIdWithDetailsAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(loan);
        _fines.Setup(x => x.AddAsync(It.IsAny<Fine>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _service.ReturnAsync(10, returnDate);

        book.AvailableCopies.Should().Be(2);
        result.Status.Should().Be(LoanStatus.Returned);
        result.FineAmount.Should().Be(20.00m);
        _fines.Verify(x => x.AddAsync(It.Is<Fine>(f => f.Amount == 20.00m && !f.IsPaid), It.IsAny<CancellationToken>()), Times.Once);
    }
}
