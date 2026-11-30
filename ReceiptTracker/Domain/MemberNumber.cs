using System.Security.Cryptography;

namespace ReceiptTracker.Domain;

/// <summary>
/// Member numbers: 7 random digits plus a Luhn check digit, so a mistyped or
/// misread number at the till is rejected instead of reaching a stranger.
/// </summary>
public static class MemberNumber
{
    public static string Generate()
    {
        var digits = RandomNumberGenerator.GetInt32(1_000_000, 10_000_000).ToString();
        return digits + CheckDigit(digits);
    }

    public static bool IsValid(string? memberNo) =>
        memberNo is { Length: 8 } && memberNo.All(char.IsAsciiDigit) && CheckDigit(memberNo[..7]) == memberNo[7];

    private static char CheckDigit(string digits)
    {
        var total = 0;
        for (var i = 0; i < digits.Length; i++)
        {
            var d = digits[digits.Length - 1 - i] - '0';
            if (i % 2 == 0)
            {
                d = d > 4 ? (d * 2) - 9 : d * 2;
            }
            total += d;
        }
        return (char)('0' + ((10 - (total % 10)) % 10));
    }
}
