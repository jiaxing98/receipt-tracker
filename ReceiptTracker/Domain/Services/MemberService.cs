using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Member;
using ReceiptTracker.Domain.Services.Interfaces;

namespace ReceiptTracker.Domain.Services;

public class MemberService(IMemberRepository repository) : IMemberService
{
    private const int MaxAttempts = 20;

    public Task<GetMemberDTO?> GetAsync(string userId, CancellationToken cancellationToken = default) =>
        repository.GetAsync(userId, cancellationToken);

    /// <summary>The user's member number, created the first time it is asked for.</summary>
    public async Task<GetMemberDTO> GetOrCreateAsync(string userId, CancellationToken cancellationToken = default)
    {
        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            var existing = await repository.GetAsync(userId, cancellationToken);
            if (existing is not null) return existing;

            // No row back: the number was taken (try another) or a parallel request created one (found above next time).
            var created = await repository.CreateAsync(userId, MemberNumber.Generate(), cancellationToken);
            if (created is not null) return created;
        }
        throw new InvalidOperationException("Could not allocate a member number.");
    }
}
