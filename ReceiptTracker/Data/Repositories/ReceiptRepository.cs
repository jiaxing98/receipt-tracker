using System.Globalization;

using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Receipt;

namespace ReceiptTracker.Data.Repositories;

public class ReceiptRepository(ApplicationDbContext context) : IReceiptRepository
{
    public async Task<IReadOnlyList<GetReceiptDTO>> ListAsync(string userId, DateTime? since, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = Command("SELECT * FROM sp_list_receipts(@UserId, CAST(@Since AS timestamptz))",
            new { UserId = userId, Since = Iso(since) }, cancellationToken);
        return (await connection.QueryAsync<GetReceiptDTO>(command)).ToList();
    }

    public async Task<SavedReceiptDTO> CreateAsync(CreateReceiptDTO receipt, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = Command("SELECT * FROM sp_create_receipt(@UserId, @MerchantId, @Content, @ExternalId)", receipt, cancellationToken);
        // A concurrent request with the same external id can leave the first call
        // without a row to return; the second call then finds the saved one.
        return await connection.QuerySingleOrDefaultAsync<SavedReceiptDTO>(command)
            ?? await connection.QuerySingleAsync<SavedReceiptDTO>(command);
    }

    public async Task<GetReceiptDTO?> GetAsync(int receiptId, string userId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = Command("SELECT * FROM sp_get_receipt(@ReceiptId, @UserId)", new { ReceiptId = receiptId, UserId = userId }, cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<GetReceiptDTO>(command);
    }

    public async Task<bool> DeleteAsync(int receiptId, string userId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = Command("SELECT sp_delete_receipt(@ReceiptId, @UserId)", new { ReceiptId = receiptId, UserId = userId }, cancellationToken);
        return await connection.ExecuteScalarAsync<bool>(command);
    }

    public async Task<SavedReceiptDTO> IssueAsync(int merchantId, string content, string? externalId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = Command("SELECT * FROM sp_issue_receipt(@MerchantId, @Content, @ExternalId)",
            new { MerchantId = merchantId, Content = content, ExternalId = externalId }, cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<SavedReceiptDTO>(command)
            ?? await connection.QuerySingleAsync<SavedReceiptDTO>(command);
    }

    public async Task<IReadOnlyList<GetReceiptDTO>> ListIssuedAsync(int merchantId, DateTime? since, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = Command("SELECT * FROM sp_list_issued_receipts(@MerchantId, CAST(@Since AS timestamptz))",
            new { MerchantId = merchantId, Since = Iso(since) }, cancellationToken);
        return (await connection.QueryAsync<GetReceiptDTO>(command)).ToList();
    }

    public async Task<GetReceiptDTO?> AssignAsync(int merchantId, int receiptId, string userId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = Command("SELECT * FROM sp_assign_receipt(@MerchantId, @ReceiptId, @UserId)",
            new { MerchantId = merchantId, ReceiptId = receiptId, UserId = userId }, cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<GetReceiptDTO>(command);
    }

    public async Task<bool> IssuedReceiptExistsAsync(int merchantId, int receiptId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = Command("SELECT sp_issued_receipt_exists(@MerchantId, @ReceiptId)",
            new { MerchantId = merchantId, ReceiptId = receiptId }, cancellationToken);
        return await connection.ExecuteScalarAsync<bool>(command);
    }

    private CommandDefinition Command(string sql, object parameters, CancellationToken cancellationToken) =>
        new(sql, parameters, transaction: context.Database.CurrentTransaction?.GetDbTransaction(), cancellationToken: cancellationToken);

    // Sent as ISO 8601 text and cast in SQL, so the DateTime kind can't trip up the timestamptz mapping.
    private static string? Iso(DateTime? value) =>
        value?.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
}
