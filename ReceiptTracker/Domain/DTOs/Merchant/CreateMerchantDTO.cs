using FluentValidation;

namespace ReceiptTracker.Domain.DTOs.Merchant;

public sealed record CreateMerchantDTO(string MerchantName)
{
    public sealed class Validator : AbstractValidator<CreateMerchantDTO>
    {
        public Validator() => RuleFor(x => x.MerchantName).NotEmpty();
    }
}
