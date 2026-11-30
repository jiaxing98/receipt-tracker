using ReceiptTracker.Domain.DTOs.Merchant;
namespace ReceiptTracker.Data.Repositories.Interfaces;

public interface IMerchantRepository
{
    Task<GetMerchantDTO> CreateAsync(CreateMerchantDTO merchant, string ownerUserId, CancellationToken cancellationToken = default);
    Task<GetMerchantDTO?> GetAsync(int merchantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GetMerchantDTO>> ListOwnedAsync(string ownerUserId, CancellationToken cancellationToken = default);
    Task<bool> IsOwnerAsync(int merchantId, string userId, CancellationToken cancellationToken = default);
}
