using FluentValidation;

namespace ReceiptTracker.Domain.DTOs.User;

public sealed record CreateUserDTO(string Email, string Password)
{
    public sealed class Validator : AbstractValidator<CreateUserDTO>
    {
        public Validator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
        }
    }
}
