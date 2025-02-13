using Application.Services.UserServices.Commands;
using FluentValidation;
using UserManagementAPI.Infrastructure.Resources;
namespace UserManagementAPI.Infrastructure.Validators
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        const int _minAge = 18;
        const int _maxAge = 120;
        public CreateUserCommandValidator()
        {
            RuleFor(user => user.FirstName).NotEmpty().WithMessage(Locale.FirstNameRequired);
            RuleFor(user => user.LastName).NotEmpty().WithMessage(Locale.LastNameRequired);
            RuleFor(user => user.Email).EmailAddress().WithMessage(Locale.Email);
            RuleFor(user => user.Age).InclusiveBetween(_minAge, _maxAge).WithMessage(string.Format(Locale.ValidAge, _minAge, _maxAge));
        }
    }
}
