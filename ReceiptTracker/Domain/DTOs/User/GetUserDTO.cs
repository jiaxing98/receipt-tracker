namespace ReceiptTracker.Domain.DTOs.User;

public sealed record GetUserDTO(
    string Id,
    string? UserName,
    string? Email,
    bool EmailConfirmed,
    string? MemberNo = null);
