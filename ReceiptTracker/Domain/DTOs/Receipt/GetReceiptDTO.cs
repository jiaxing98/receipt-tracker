namespace ReceiptTracker.Domain.DTOs.Receipt;

/// <summary>
/// A receipt. <see cref="Issued"/> receipts were issued by a shop; <see cref="Assigned"/>
/// says whether a customer has one yet. <see cref="UserId"/> is null when a shop lists
/// its receipts, so customers stay private.
/// </summary>
public sealed record GetReceiptDTO(
    int ReceiptId,
    Guid ReceiptUid,
    string? UserId,
    int MerchantId,
    string Content,
    string? ExternalId,
    bool Issued,
    bool Assigned,
    DateTime CreatedAt,
    DateTime UpdatedAt);

/// <summary>A saved receipt, and whether it is new (false: one with the same external id already existed).</summary>
public sealed record SavedReceiptDTO(
    int ReceiptId,
    Guid ReceiptUid,
    string? UserId,
    int MerchantId,
    string Content,
    string? ExternalId,
    bool Issued,
    bool Assigned,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    bool Created)
{
    public GetReceiptDTO ToReceipt() =>
        new(ReceiptId, ReceiptUid, UserId, MerchantId, Content, ExternalId, Issued, Assigned, CreatedAt, UpdatedAt);
}

public enum ReceiptOutcome
{
    Ok,
    NotOwner,
    ReceiptNotFound,
    MemberNotFound,
    AssignedToSomeoneElse,
}

public sealed record ReceiptResult(ReceiptOutcome Outcome, GetReceiptDTO? Receipt = null, bool Created = false);
