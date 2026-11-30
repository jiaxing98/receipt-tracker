using ReceiptTracker.Domain.DTOs.Member;
namespace ReceiptTracker.Data.Repositories.Interfaces;

public interface IMemberRepository
{
    Task<GetMemberDTO?> GetAsync(string userId, CancellationToken cancellationToken = default);
    /// <summary>Null when the number is taken or the user already has one.</summary>
    Task<GetMemberDTO?> CreateAsync(string userId, string memberNo, CancellationToken cancellationToken = default);
    Task<string?> FindUserIdAsync(string memberNo, CancellationToken cancellationToken = default);
}
