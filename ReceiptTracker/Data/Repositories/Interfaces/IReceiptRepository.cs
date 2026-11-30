using ReceiptTracker.Domain.DTOs.Receipt;
namespace ReceiptTracker.Data.Repositories.Interfaces;

public interface IReceiptRepository
{
    // A customer's own receipts (personal ones and those assigned to them).
    Task<IReadOnlyList<GetReceiptDTO>> ListAsync(string userId, DateTime? since, CancellationToken cancellationToken = default);
    Task<SavedReceiptDTO> CreateAsync(CreateReceiptDTO receipt, CancellationToken cancellationToken = default);
    Task<GetReceiptDTO?> GetAsync(int receiptId, string userId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int receiptId, string userId, CancellationToken cancellationToken = default);

    // Receipts issued by a shop (merchant).
    Task<SavedReceiptDTO> IssueAsync(int merchantId, string content, string? externalId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GetReceiptDTO>> ListIssuedAsync(int merchantId, DateTime? since, CancellationToken cancellationToken = default);
    Task<GetReceiptDTO?> AssignAsync(int merchantId, int receiptId, string userId, CancellationToken cancellationToken = default);
    Task<bool> IssuedReceiptExistsAsync(int merchantId, int receiptId, CancellationToken cancellationToken = default);
}
