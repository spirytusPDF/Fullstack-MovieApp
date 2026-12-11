using FluentValidation;
using MoviesWeb.Server.Contracts.Comment;

namespace MoviesWeb.Server.Contracts.Validators.CommentValidators
{
    public class AddCommentValidator : AbstractValidator<AddCommentContract>
    {
        public AddCommentValidator()
        {
            RuleFor(c => c.Title).NotEmpty().MinimumLength(1).MaximumLength(50);
            RuleFor(c => c.Text).NotEmpty().MinimumLength(2).MaximumLength(250);
        }
    }
}
