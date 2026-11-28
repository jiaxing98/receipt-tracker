using Dapper;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Merchant;

namespace ReceiptTracker.Data.Repositories;

public class MerchantRepository(ApplicationDbContext context) : IMerchantRepository
{
    public async Task<GetMerchantDTO> CreateAsync(CreateMerchantDTO merchant, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition(
            "SELECT * FROM sp_create_merchant(@MerchantName)",
            merchant,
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
}
