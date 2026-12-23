using FluentValidation;
using LibrarySystem.Application.DTOs.Books;

namespace LibrarySystem.Application.Validation;

public sealed class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookDtoValidator()
    {
        RuleFor(x => x.ISBN)
            .NotEmpty().WithMessage("ISBN is required.")
            .MaximumLength(32).WithMessage("ISBN cannot exceed 32 characters.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.AuthorId).GreaterThan(0).WithMessage("Author is required.");
        RuleFor(x => x.PublisherId).GreaterThan(0).WithMessage("Publisher is required.");
        RuleFor(x => x.GenreId).GreaterThan(0).WithMessage("Genre is required.");

        RuleFor(x => x.PublishedYear)
            .InclusiveBetween(1000, DateTime.UtcNow.Year + 1)
            .WithMessage($"Published year must be between 1000 and {DateTime.UtcNow.Year + 1}.");

        RuleFor(x => x.TotalCopies)
            .GreaterThanOrEqualTo(1).WithMessage("Total copies must be at least 1.");

        RuleFor(x => x.Language).MaximumLength(50);
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}

public sealed class UpdateBookDtoValidator : AbstractValidator<UpdateBookDto>
{
    public UpdateBookDtoValidator()
    {
        RuleFor(x => x.ISBN)
            .NotEmpty().WithMessage("ISBN is required.")
            .MaximumLength(32).WithMessage("ISBN cannot exceed 32 characters.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.AuthorId).GreaterThan(0).WithMessage("Author is required.");
        RuleFor(x => x.PublisherId).GreaterThan(0).WithMessage("Publisher is required.");
        RuleFor(x => x.GenreId).GreaterThan(0).WithMessage("Genre is required.");

        RuleFor(x => x.PublishedYear)
            .InclusiveBetween(1000, DateTime.UtcNow.Year + 1)
            .WithMessage($"Published year must be between 1000 and {DateTime.UtcNow.Year + 1}.");

        RuleFor(x => x.TotalCopies)
            .GreaterThanOrEqualTo(1).WithMessage("Total copies must be at least 1.");

        RuleFor(x => x.Language).MaximumLength(50);
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}
