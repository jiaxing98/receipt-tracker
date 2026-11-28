using FluentValidation;

namespace ReceiptTracker.Domain.DTOs.Receipt;

public sealed record CreateReceiptDTO(
    string UserId,
    int MerchantId,
    string Content)
{
    public sealed class Validator : AbstractValidator<CreateReceiptDTO>
    {
        public Validator()
        {
            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.MerchantId).GreaterThan(0);
            RuleFor(x => x.Content).NotEmpty();
        }
    }
}

public sealed record CreateReceiptRequest(int MerchantId, string Content)
{
    public sealed class Validator : AbstractValidator<CreateReceiptRequest>
    {
        public Validator()
        {
            RuleFor(x => x.MerchantId).GreaterThan(0);
            RuleFor(x => x.Content).NotEmpty();
        }
    }
}
