using ReceiptTracker.Domain.DTOs.Receipt;
namespace ReceiptTracker.Data.Repositories.Interfaces;

public interface IReceiptRepository
{
    Task<IReadOnlyList<GetReceiptDTO>> ListAsync(string userId, CancellationToken cancellationToken = default);
    Task<GetReceiptDTO> CreateAsync(CreateReceiptDTO receipt, CancellationToken cancellationToken = default);
    Task<GetReceiptDTO?> GetAsync(int receiptId, string userId, CancellationToken cancellationToken = default);
}
