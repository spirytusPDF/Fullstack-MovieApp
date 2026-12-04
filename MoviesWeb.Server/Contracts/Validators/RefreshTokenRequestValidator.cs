using FluentValidation;

namespace MoviesWeb.Server.Contracts.Validators
{
    public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenRequestValidator() 
        {
            RuleFor(x => x.RefreshToken).NotEmpty().MinimumLength(64).WithMessage("Refresh token must be 32 characters long.");
        }
    }
}
