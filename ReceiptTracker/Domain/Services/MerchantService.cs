using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Merchant;
using ReceiptTracker.Domain.Services.Interfaces;

namespace ReceiptTracker.Domain.Services;

public class MerchantService(IMerchantRepository repository) : IMerchantService
{
    public Task<GetMerchantDTO> CreateAsync(CreateMerchantDTO merchant, string ownerUserId, CancellationToken cancellationToken = default) =>
        repository.CreateAsync(merchant, ownerUserId, cancellationToken);

    public Task<GetMerchantDTO?> GetAsync(int merchantId, CancellationToken cancellationToken = default) =>
        repository.GetAsync(merchantId, cancellationToken);

    public Task<IReadOnlyList<GetMerchantDTO>> ListOwnedAsync(string ownerUserId, CancellationToken cancellationToken = default) =>
        repository.ListOwnedAsync(ownerUserId, cancellationToken);
}
