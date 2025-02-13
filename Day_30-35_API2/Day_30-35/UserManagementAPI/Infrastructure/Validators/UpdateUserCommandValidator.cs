using Application.Services.UserServices.Commands;
using FluentValidation;

namespace UserManagementAPI.Infrastructure.Validators
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(user => user.FirstName).NotEmpty();
            RuleFor(user => user.LastName).NotEmpty();
            RuleFor(user => user.Email).EmailAddress();
            RuleFor(user => user.Age).InclusiveBetween(18, 120);
        }
    }

}
