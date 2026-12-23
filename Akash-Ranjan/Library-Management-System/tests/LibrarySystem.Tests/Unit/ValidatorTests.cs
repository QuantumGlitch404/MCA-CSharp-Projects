using FluentAssertions;
using LibrarySystem.Application.DTOs.Books;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.DTOs.Members;
using LibrarySystem.Application.Validation;
using Xunit;

namespace LibrarySystem.Tests.Unit;

public class ValidatorTests
{
    [Fact]
    public void CreateBookValidator_WithEmptyTitleAndInvalidCopies_Fails()
    {
        var validator = new CreateBookDtoValidator();
        var result = validator.Validate(new CreateBookDto
        {
            ISBN = "",
            Title = "",
            AuthorId = 0,
            PublisherId = 0,
            GenreId = 0,
            PublishedYear = 900,
            TotalCopies = 0
        });

        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(5);
    }

    [Fact]
    public void CreateMemberValidator_WithInvalidEmail_Fails()
    {
        var validator = new CreateMemberDtoValidator();
        var result = validator.Validate(new CreateMemberDto
        {
            FirstName = "Alice",
            LastName = "Smith",
            Email = "not-an-email"
        });

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMemberDto.Email));
    }

    [Fact]
    public void BorrowBookValidator_WithValidIds_Passes()
    {
        var validator = new BorrowBookDtoValidator();
        var result = validator.Validate(new BorrowBookDto { BookId = 1, MemberId = 2, LoanPeriodDays = 14 });

        result.IsValid.Should().BeTrue();
    }
}
