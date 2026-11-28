using ReceiptTracker.Domain.DTOs.Merchant;
namespace ReceiptTracker.Data.Repositories.Interfaces;

public interface IMerchantRepository
{
    Task<GetMerchantDTO> CreateAsync(CreateMerchantDTO merchant, CancellationToken cancellationToken = default);
    Task<GetMerchantDTO?> GetAsync(int merchantId, CancellationToken cancellationToken = default);
}
