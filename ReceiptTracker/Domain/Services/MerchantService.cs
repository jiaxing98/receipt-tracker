using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Merchant;
using ReceiptTracker.Domain.Services.Interfaces;

namespace ReceiptTracker.Domain.Services;

public class MerchantService(IMerchantRepository repository) : IMerchantService
{
    public Task<GetMerchantDTO> CreateAsync(CreateMerchantDTO merchant, CancellationToken cancellationToken = default) =>
        repository.CreateAsync(merchant, cancellationToken);

    public Task<GetMerchantDTO?> GetAsync(int merchantId, CancellationToken cancellationToken = default) =>
        repository.GetAsync(merchantId, cancellationToken);
}
