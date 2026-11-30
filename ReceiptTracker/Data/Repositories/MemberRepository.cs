using Dapper;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

using ReceiptTracker.Data.Repositories.Interfaces;
using ReceiptTracker.Domain.DTOs.Member;

namespace ReceiptTracker.Data.Repositories;

public class MemberRepository(ApplicationDbContext context) : IMemberRepository
{
    public async Task<GetMemberDTO?> GetAsync(string userId, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition(
            "SELECT * FROM sp_get_member(@UserId)",
            new { UserId = userId },
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(),
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<GetMemberDTO>(command);
    }

    public async Task<GetMemberDTO?> CreateAsync(string userId, string memberNo, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition(
            "SELECT * FROM sp_create_member(@UserId, @MemberNo)",
            new { UserId = userId, MemberNo = memberNo },
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(),
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<GetMemberDTO>(command);
    }

    public async Task<string?> FindUserIdAsync(string memberNo, CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var command = new CommandDefinition(
            "SELECT sp_find_member_user(@MemberNo)",
            new { MemberNo = memberNo },
            transaction: context.Database.CurrentTransaction?.GetDbTransaction(),
            cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<string?>(command);
    }
}
