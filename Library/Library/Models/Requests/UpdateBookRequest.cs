using FluentValidation;
using Library.Data;

namespace Library.Models.Requests;

public class UpdateBookRequest
{
    public string Title { get; init; }
    public int AuthorID { get; init; }
    public int PublicationYear { get; init; }
}
public class UpdateBookRequestValidator : AbstractValidator<UpdateBookRequest>
{
    public UpdateBookRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.");
        RuleFor(x => x.AuthorID).
            Must(AuthorExists).WithMessage("AuthorID does not exist.");
        RuleFor(x => x.PublicationYear)
            .Must(x => x <= DateTime.Now.Year).WithMessage($"Max {DateTime.Now.Year}.");
    }
    private bool AuthorExists(int authorID)
    {
        return DataStore.Authors.Any(a => a.ID == authorID);
    }
}