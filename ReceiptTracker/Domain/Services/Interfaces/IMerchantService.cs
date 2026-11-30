using ReceiptTracker.Domain.DTOs.Merchant;
namespace ReceiptTracker.Domain.Services.Interfaces;

public interface IMerchantService
{
    Task<GetMerchantDTO> CreateAsync(CreateMerchantDTO merchant, string ownerUserId, CancellationToken cancellationToken = default);
    Task<GetMerchantDTO?> GetAsync(int merchantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GetMerchantDTO>> ListOwnedAsync(string ownerUserId, CancellationToken cancellationToken = default);
}
