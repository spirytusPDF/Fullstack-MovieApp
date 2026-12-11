using FluentValidation;
using MoviesWeb.Server.Contracts.User;

namespace MoviesWeb.Server.Contracts.Validators.UserValidators
{
    public class UserParamsValidation : AbstractValidator<UserParamsContract>
    {
        public UserParamsValidation()
        {
            RuleFor(u => u.Login).MinimumLength(1);
            RuleFor(u => u.Email).MinimumLength(1);
            RuleFor(u => u.Role).MinimumLength(1);
            RuleFor(m => m.Sort).MinimumLength(3);

            RuleFor(m => m.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
            RuleFor(m => m.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
        }
    }
}
