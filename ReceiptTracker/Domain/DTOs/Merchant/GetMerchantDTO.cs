namespace ReceiptTracker.Domain.DTOs.Merchant;

public sealed record GetMerchantDTO(
    int MerchantId,
    Guid MerchantUid,
    string MerchantName,
    DateTime CreatedAt);
