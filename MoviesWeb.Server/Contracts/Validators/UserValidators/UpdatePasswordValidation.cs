using FluentValidation;
using MoviesWeb.Server.Contracts.User;

namespace MoviesWeb.Server.Contracts.Validators.UserValidators
{
    public class UpdatePasswordValidation : AbstractValidator<UpdatePasswordContract>
    {
        public UpdatePasswordValidation()
        {
            RuleFor(u => u.OldPassword).NotEmpty().MinimumLength(6).MaximumLength(30)
                .Matches("[A-Z]").WithMessage("Password must have at least one capital letter.")
                .Matches("[a-z]").WithMessage("Password must have at least one small letter.")
                .Matches("[0-9]").WithMessage("Password must have at least one number.")
                .Matches("[#?!@$%^&*-]").WithMessage("Password must have at least one special symbol.");
            RuleFor(u => u.NewPassword).MinimumLength(6).MaximumLength(30)
                .Matches("[A-Z]").WithMessage("Password must have at least one capital letter.")
                .Matches("[a-z]").WithMessage("Password must have at least one small letter.")
                .Matches("[0-9]").WithMessage("Password must have at least one number.")
                .Matches("[#?!@$%^&*-]").WithMessage("Password must have at least one special symbol.");

        }
    }
}
