using Asp.Versioning;
using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using ReceiptTracker.Domain.DTOs.Merchant;
using ReceiptTracker.Domain.Services.Interfaces;

namespace ReceiptTracker.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class MerchantController(IMerchantService merchantService, IValidator<CreateMerchantDTO> validator) : ControllerBase
{
    [HttpPost(Name = nameof(CreateMerchant))]
    public async Task<ActionResult<GetMerchantDTO>> CreateMerchant(CreateMerchantDTO merchant, CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(merchant, cancellationToken);
        if (!validation.IsValid) return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));

        var created = await merchantService.CreateAsync(merchant, cancellationToken);
        return CreatedAtAction(nameof(GetMerchant), new { merchantId = created.MerchantId, version = RouteData.Values["version"] }, created);
    }

    [HttpGet("{merchantId:int}", Name = nameof(GetMerchant))]
    public async Task<ActionResult<GetMerchantDTO>> GetMerchant(int merchantId, CancellationToken cancellationToken)
    {
        var merchant = await merchantService.GetAsync(merchantId, cancellationToken);
        return merchant is null ? NotFound() : Ok(merchant);
    }
}
