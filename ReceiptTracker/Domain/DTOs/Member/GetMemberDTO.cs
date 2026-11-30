namespace ReceiptTracker.Domain.DTOs.Member;

public sealed record GetMemberDTO(
    string MemberNo,
    DateTime CreatedAt);
