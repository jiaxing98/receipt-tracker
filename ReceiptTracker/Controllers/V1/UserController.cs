using Asp.Versioning;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using ReceiptTracker.Domain.DTOs.Member;
using ReceiptTracker.Domain.DTOs.User;
using ReceiptTracker.Domain.Services.Interfaces;

namespace ReceiptTracker.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserController(UserManager<IdentityUser> userManager, IMemberService memberService) : ControllerBase
{
    [HttpGet("me", Name = nameof(GetCurrentUser))]
    public async Task<ActionResult<GetUserDTO>> GetCurrentUser(CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var member = await memberService.GetAsync(user.Id, cancellationToken);
        return Ok(new GetUserDTO(user.Id, user.UserName, user.Email, user.EmailConfirmed, member?.MemberNo));
    }

    /// <summary>
    /// The caller's member number (shown as a barcode and scanned at the till),
    /// created on the first call. Calling again returns the same number.
    /// </summary>
    [HttpPost("me/member", Name = nameof(GetOrCreateMember))]
    public async Task<ActionResult<GetMemberDTO>> GetOrCreateMember(CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        return Ok(await memberService.GetOrCreateAsync(user.Id, cancellationToken));
    }
}
