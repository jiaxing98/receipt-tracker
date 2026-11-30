using Dapper;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Merchant;

namespace ReceiptTracker.Data.Repositories;

public class MerchantRepository(ApplicationDbContext context) : IMerchantRepository
{
    public async Task<GetMerchantDTO> CreateAsync(CreateMerchantDTO merchant, string ownerUserId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition(
            "SELECT * FROM sp_create_merchant(@MerchantName, @OwnerUserId)",
            new { merchant.MerchantName, OwnerUserId = ownerUserId },
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(),
            cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<GetMerchantDTO>(command);
    }

    public async Task<GetMerchantDTO?> GetAsync(int merchantId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition(
            "SELECT * FROM sp_get_merchant(@MerchantId)",
            new { MerchantId = merchantId },
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(),
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<GetMerchantDTO>(command);
    }

    public async Task<IReadOnlyList<GetMerchantDTO>> ListOwnedAsync(string ownerUserId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition(
            "SELECT * FROM sp_list_owned_merchants(@OwnerUserId)",
            new { OwnerUserId = ownerUserId },
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(),
            cancellationToken: cancellationToken);

        return (await connection.QueryAsync<GetMerchantDTO>(command)).ToList();
    }

    public async Task<bool> IsOwnerAsync(int merchantId, string userId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition(
            "SELECT sp_is_merchant_owner(@MerchantId, @UserId)",
            new { MerchantId = merchantId, UserId = userId },
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(),
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(command);
    }
}
