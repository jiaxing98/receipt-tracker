using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Receipt;
using ReceiptTracker.Domain.Services.Interfaces;

namespace ReceiptTracker.Domain.Services;

public class ReceiptService(IReceiptRepository repository, IMerchantRepository merchants, IMemberRepository members) : IReceiptService
{
    public Task<IReadOnlyList<GetReceiptDTO>> ListAsync(string userId, DateTime? since, CancellationToken cancellationToken = default) =>
        repository.ListAsync(userId, since, cancellationToken);

    public Task<SavedReceiptDTO> CreateAsync(CreateReceiptDTO receipt, CancellationToken cancellationToken = default) =>
        repository.CreateAsync(receipt, cancellationToken);

    public Task<GetReceiptDTO?> GetAsync(int receiptId, string userId, CancellationToken cancellationToken = default) =>
        repository.GetAsync(receiptId, userId, cancellationToken);

    public Task<bool> DeleteAsync(int receiptId, string userId, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(receiptId, userId, cancellationToken);

    /// <summary>
    /// A shop issues a receipt. With a member number it goes straight to that
    /// customer; an unknown member number still issues it, unassigned.
    /// </summary>
    public async Task<ReceiptResult> IssueAsync(string userId, int merchantId, IssueReceiptRequest request, CancellationToken cancellationToken = default)
    {
        if (!await merchants.IsOwnerAsync(merchantId, userId, cancellationToken)) return new(ReceiptOutcome.NotOwner);

        var saved = await repository.IssueAsync(merchantId, request.Content, request.ExternalId, cancellationToken);
        var receipt = saved.ToReceipt();
        if (!string.IsNullOrEmpty(request.MemberNo) && !receipt.Assigned)
        {
            var customerId = await members.FindUserIdAsync(request.MemberNo, cancellationToken);
            if (customerId is not null)
            {
                receipt = await repository.AssignAsync(merchantId, receipt.ReceiptId, customerId, cancellationToken) ?? receipt;
            }
        }
        return new(ReceiptOutcome.Ok, receipt, saved.Created);
    }

    public async Task<IReadOnlyList<GetReceiptDTO>?> ListIssuedAsync(string userId, int merchantId, DateTime? since, CancellationToken cancellationToken = default)
    {
        if (!await merchants.IsOwnerAsync(merchantId, userId, cancellationToken)) return null;
        return await repository.ListIssuedAsync(merchantId, since, cancellationToken);
    }

    public async Task<ReceiptResult> AssignAsync(string userId, int merchantId, int receiptId, string memberNo, CancellationToken cancellationToken = default)
    {
        if (!await merchants.IsOwnerAsync(merchantId, userId, cancellationToken)) return new(ReceiptOutcome.NotOwner);

        var customerId = await members.FindUserIdAsync(memberNo, cancellationToken);
        if (customerId is null) return new(ReceiptOutcome.MemberNotFound);

        var receipt = await repository.AssignAsync(merchantId, receiptId, customerId, cancellationToken);
        if (receipt is not null) return new(ReceiptOutcome.Ok, receipt);

        return await repository.IssuedReceiptExistsAsync(merchantId, receiptId, cancellationToken)
            ? new(ReceiptOutcome.AssignedToSomeoneElse)
            : new(ReceiptOutcome.ReceiptNotFound);
    }
}
