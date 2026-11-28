namespace ReceiptTracker.Domain.DTOs.Receipt;

public sealed record GetReceiptDTO(
    int ReceiptId,
    Guid ReceiptUid,
    string UserId,
    int MerchantId,
    string Content,
    DateTime CreatedAt);
