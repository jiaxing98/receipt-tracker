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
    /// <summary>
    /// The caller's receipts: their own plus those shops assigned to them. With
    /// <paramref name="since"/>, only receipts created or assigned after that time.
    /// </summary>
    [HttpGet(Name = nameof(ListReceipts))]
    public async Task<ActionResult<IReadOnlyList<GetReceiptDTO>>> ListReceipts([FromQuery] DateTimeOffset? since, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        return Ok(await receiptService.ListAsync(userId, since?.UtcDateTime, cancellationToken));
    }

    /// <summary>201 when new; 200 with the existing receipt when one with the same external id was already saved.</summary>
    [HttpPost(Name = nameof(CreateReceipt))]
    public async Task<ActionResult<GetReceiptDTO>> CreateReceipt(CreateReceiptRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid) return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));

        var saved = await receiptService.CreateAsync(new CreateReceiptDTO(userId, request.MerchantId, request.Content, request.ExternalId), cancellationToken);
        var receipt = saved.ToReceipt();
        return saved.Created
            ? CreatedAtAction(nameof(GetReceipt), new { receiptId = receipt.ReceiptId, version = RouteData.Values["version"] }, receipt)
            : Ok(receipt);
    }

    [HttpGet("{receiptId:int}", Name = nameof(GetReceipt))]
    public async Task<ActionResult<GetReceiptDTO>> GetReceipt(int receiptId, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        var receipt = await receiptService.GetAsync(receiptId, userId, cancellationToken);
        return receipt is null ? NotFound() : Ok(receipt);
    }

    /// <summary>Deletes the caller's receipt. A shop-issued receipt is only removed from their account.</summary>
    [HttpDelete("{receiptId:int}", Name = nameof(DeleteReceipt))]
    public async Task<IActionResult> DeleteReceipt(int receiptId, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        return await receiptService.DeleteAsync(receiptId, userId, cancellationToken) ? NoContent() : NotFound();
    }
}
