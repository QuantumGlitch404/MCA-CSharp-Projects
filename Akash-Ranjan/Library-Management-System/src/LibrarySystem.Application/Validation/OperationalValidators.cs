using FluentValidation;
using LibrarySystem.Application.DTOs.Auth;
using LibrarySystem.Application.DTOs.Catalog;
using LibrarySystem.Application.DTOs.Loans;
using LibrarySystem.Application.DTOs.Reservations;

namespace LibrarySystem.Application.Validation;

public sealed class BorrowBookDtoValidator : AbstractValidator<BorrowBookDto>
{
    public BorrowBookDtoValidator()
    {
        RuleFor(x => x.BookId).GreaterThan(0).WithMessage("A valid book must be selected.");
        RuleFor(x => x.MemberId).GreaterThan(0).WithMessage("A valid member must be selected.");
        RuleFor(x => x.LoanPeriodDays)
            .InclusiveBetween(1, 365)
            .When(x => x.LoanPeriodDays.HasValue)
            .WithMessage("Loan period must be between 1 and 365 days.");
    }
}

public sealed class CreateReservationDtoValidator : AbstractValidator<CreateReservationDto>
{
    public CreateReservationDtoValidator()
    {
        RuleFor(x => x.BookId).GreaterThan(0);
        RuleFor(x => x.MemberId).GreaterThan(0);
    }
}

public sealed class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class RegisterRequestDtoValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterRequestDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
        RuleFor(x => x.Phone).MaximumLength(30);
        RuleFor(x => x.Address).MaximumLength(300);
    }
}

public sealed class CreateAuthorDtoValidator : AbstractValidator<CreateAuthorDto>
{
    public CreateAuthorDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Nationality).MaximumLength(80);
    }
}

public sealed class CreatePublisherDtoValidator : AbstractValidator<CreatePublisherDto>
{
    public CreatePublisherDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}

public sealed class CreateGenreDtoValidator : AbstractValidator<CreateGenreDto>
{
    public CreateGenreDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Description).MaximumLength(400);
    }
}
