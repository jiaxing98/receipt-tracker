using ReceiptTracker.Domain.DTOs.Receipt;
namespace ReceiptTracker.Domain.Services.Interfaces;

public interface IReceiptService
{
    Task<IReadOnlyList<GetReceiptDTO>> ListAsync(string userId, DateTime? since, CancellationToken cancellationToken = default);
    Task<SavedReceiptDTO> CreateAsync(CreateReceiptDTO receipt, CancellationToken cancellationToken = default);
    Task<GetReceiptDTO?> GetAsync(int receiptId, string userId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int receiptId, string userId, CancellationToken cancellationToken = default);

    Task<ReceiptResult> IssueAsync(string userId, int merchantId, IssueReceiptRequest request, CancellationToken cancellationToken = default);
    /// <summary>Null when the user doesn't own the merchant.</summary>
    Task<IReadOnlyList<GetReceiptDTO>?> ListIssuedAsync(string userId, int merchantId, DateTime? since, CancellationToken cancellationToken = default);
    Task<ReceiptResult> AssignAsync(string userId, int merchantId, int receiptId, string memberNo, CancellationToken cancellationToken = default);
}
