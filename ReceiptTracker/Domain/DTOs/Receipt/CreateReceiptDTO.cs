using FluentValidation;

namespace ReceiptTracker.Domain.DTOs.Receipt;

public sealed record CreateReceiptDTO(
    string UserId,
    int MerchantId,
    string Content,
    string? ExternalId = null)
{
    public sealed class Validator : AbstractValidator<CreateReceiptDTO>
    {
        public Validator()
        {
            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.MerchantId).GreaterThan(0);
            RuleFor(x => x.Content).NotEmpty();
            RuleFor(x => x.ExternalId).MaximumLength(64);
        }
    }
}

/// <param name="ExternalId">
/// Optional client id for the receipt. Sending the same one again returns the
/// receipt saved the first time instead of creating a duplicate.
/// </param>
public sealed record CreateReceiptRequest(int MerchantId, string Content, string? ExternalId = null)
{
    public sealed class Validator : AbstractValidator<CreateReceiptRequest>
    {
        public Validator()
        {
            RuleFor(x => x.MerchantId).GreaterThan(0);
            RuleFor(x => x.Content).NotEmpty();
            RuleFor(x => x.ExternalId).MaximumLength(64);
        }
    }
}

/// <summary>A shop issues a receipt, optionally straight to a customer's member number.</summary>
public sealed record IssueReceiptRequest(string Content, string? ExternalId = null, string? MemberNo = null)
{
    public sealed class Validator : AbstractValidator<IssueReceiptRequest>
    {
        public Validator()
        {
            RuleFor(x => x.Content).NotEmpty();
            RuleFor(x => x.ExternalId).MaximumLength(64);
            RuleFor(x => x.MemberNo)
                .Must(MemberNumber.IsValid)
                .When(x => !string.IsNullOrEmpty(x.MemberNo))
                .WithMessage("'Member No' is not a valid member number.");
        }
    }
}

public sealed record AssignReceiptRequest(string MemberNo)
{
    public sealed class Validator : AbstractValidator<AssignReceiptRequest>
    {
        public Validator()
        {
            RuleFor(x => x.MemberNo)
                .NotEmpty()
                .Must(MemberNumber.IsValid)
                .WithMessage("'Member No' is not a valid member number.");
        }
    }
}
