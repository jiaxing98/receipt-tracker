using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Receipt;

namespace ReceiptTracker.Data.Repositories;

public class ReceiptRepository(ApplicationDbContext context) : IReceiptRepository
{
    public async Task<IReadOnlyList<GetReceiptDTO>> ListAsync(string userId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition("SELECT * FROM sp_list_receipts(@UserId)", new { UserId = userId },
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(), cancellationToken: cancellationToken);
        return (await connection.QueryAsync<GetReceiptDTO>(command)).ToList();
    }

    public async Task<GetReceiptDTO> CreateAsync(CreateReceiptDTO receipt, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition("SELECT * FROM sp_create_receipt(@UserId, @MerchantId, @Content)", receipt,
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(), cancellationToken: cancellationToken);
        return await connection.QuerySingleAsync<GetReceiptDTO>(command);
    }

    public async Task<GetReceiptDTO?> GetAsync(int receiptId, string userId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition("SELECT * FROM sp_get_receipt(@ReceiptId, @UserId)", new { ReceiptId = receiptId, UserId = userId },
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(), cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<GetReceiptDTO>(command);
    }
}
