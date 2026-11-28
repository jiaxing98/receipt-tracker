using Asp.Versioning;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using ReceiptTracker.Domain.DTOs.User;

namespace ReceiptTracker.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserController(UserManager<IdentityUser> userManager) : ControllerBase
{
    [HttpGet("me", Name = nameof(GetCurrentUser))]
    public async Task<ActionResult<GetUserDTO>> GetCurrentUser()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        return Ok(new GetUserDTO(user.Id, user.UserName, user.Email, user.EmailConfirmed));
    }
}
