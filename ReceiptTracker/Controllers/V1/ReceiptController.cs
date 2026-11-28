using System.Security.Claims;
using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReceiptTracker.Domain.DTOs.Receipt;
using ReceiptTracker.Domain.Services.Interfaces;

namespace ReceiptTracker.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class ReceiptController(IReceiptService receiptService, IValidator<CreateReceiptRequest> validator) : ControllerBase
{
    [HttpGet(Name = nameof(ListReceipts))]
    public async Task<ActionResult<IReadOnlyList<GetReceiptDTO>>> ListReceipts(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        return Ok(await receiptService.ListAsync(userId, cancellationToken));
    }

    [HttpPost(Name = nameof(CreateReceipt))]
    public async Task<ActionResult<GetReceiptDTO>> CreateReceipt(CreateReceiptRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid) return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));

        var created = await receiptService.CreateAsync(new CreateReceiptDTO(userId, request.MerchantId, request.Content), cancellationToken);
        return CreatedAtAction(nameof(GetReceipt), new { receiptId = created.ReceiptId, version = RouteData.Values["version"] }, created);
    }

    [HttpGet("{receiptId:int}", Name = nameof(GetReceipt))]
    public async Task<ActionResult<GetReceiptDTO>> GetReceipt(int receiptId, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        var receipt = await receiptService.GetAsync(receiptId, userId, cancellationToken);
        return receipt is null ? NotFound() : Ok(receipt);
    }
}
