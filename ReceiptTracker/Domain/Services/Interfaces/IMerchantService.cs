using ReceiptTracker.Domain.DTOs.Merchant;
namespace ReceiptTracker.Domain.Services.Interfaces;

public interface IMerchantService
{
    Task<GetMerchantDTO> CreateAsync(CreateMerchantDTO merchant, CancellationToken cancellationToken = default);
    Task<GetMerchantDTO?> GetAsync(int merchantId, CancellationToken cancellationToken = default);
}
