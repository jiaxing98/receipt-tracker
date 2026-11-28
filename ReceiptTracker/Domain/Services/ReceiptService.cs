using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Receipt;
using ReceiptTracker.Domain.Services.Interfaces;

namespace ReceiptTracker.Domain.Services;

public class ReceiptService(IReceiptRepository repository) : IReceiptService
{
    public Task<IReadOnlyList<GetReceiptDTO>> ListAsync(string userId, CancellationToken cancellationToken = default) =>
        repository.ListAsync(userId, cancellationToken);

    public Task<GetReceiptDTO> CreateAsync(CreateReceiptDTO receipt, CancellationToken cancellationToken = default) =>
        repository.CreateAsync(receipt, cancellationToken);

    public Task<GetReceiptDTO?> GetAsync(int receiptId, string userId, CancellationToken cancellationToken = default) =>
        repository.GetAsync(receiptId, userId, cancellationToken);
}
