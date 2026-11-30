using ReceiptTracker.Domain.DTOs.Member;
namespace ReceiptTracker.Domain.Services.Interfaces;

public interface IMemberService
{
    Task<GetMemberDTO?> GetAsync(string userId, CancellationToken cancellationToken = default);
    Task<GetMemberDTO> GetOrCreateAsync(string userId, CancellationToken cancellationToken = default);
}
