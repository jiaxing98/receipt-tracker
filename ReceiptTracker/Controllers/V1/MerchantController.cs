using System.Security.Claims;

using Asp.Versioning;
using FluentValidation;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using ReceiptTracker.Domain.DTOs.Merchant;
using ReceiptTracker.Domain.DTOs.Receipt;
using ReceiptTracker.Domain.Services.Interfaces;

namespace ReceiptTracker.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class MerchantController(
    IMerchantService merchantService,
    IReceiptService receiptService,
    IValidator<CreateMerchantDTO> validator,
    IValidator<IssueReceiptRequest> issueValidator,
    IValidator<AssignReceiptRequest> assignValidator) : ControllerBase
{
    /// <summary>Creates a merchant owned by the caller (only the owner can issue its receipts).</summary>
    [HttpPost(Name = nameof(CreateMerchant))]
    public async Task<ActionResult<GetMerchantDTO>> CreateMerchant(CreateMerchantDTO merchant, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        var validation = await validator.ValidateAsync(merchant, cancellationToken);
        if (!validation.IsValid) return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));

        var created = await merchantService.CreateAsync(merchant, userId, cancellationToken);
        return CreatedAtAction(nameof(GetMerchant), new { merchantId = created.MerchantId, version = RouteData.Values["version"] }, created);
    }

    /// <summary>The merchants the caller owns.</summary>
    [HttpGet(Name = nameof(ListMerchants))]
    public async Task<ActionResult<IReadOnlyList<GetMerchantDTO>>> ListMerchants(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        return Ok(await merchantService.ListOwnedAsync(userId, cancellationToken));
    }

    [HttpGet("{merchantId:int}", Name = nameof(GetMerchant))]
    public async Task<ActionResult<GetMerchantDTO>> GetMerchant(int merchantId, CancellationToken cancellationToken)
    {
        var merchant = await merchantService.GetAsync(merchantId, cancellationToken);
        return merchant is null ? NotFound() : Ok(merchant);
    }

    /// <summary>
    /// Issues a receipt from the caller's merchant: 201 when new, 200 when a receipt
    /// with the same external id was already issued. With a member number it goes
    /// straight to that customer.
    /// </summary>
    [HttpPost("{merchantId:int}/receipt", Name = nameof(IssueReceipt))]
    public async Task<ActionResult<GetReceiptDTO>> IssueReceipt(int merchantId, IssueReceiptRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        var validation = await issueValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid) return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));

        var result = await receiptService.IssueAsync(userId, merchantId, request, cancellationToken);
        if (result.Outcome != ReceiptOutcome.Ok) return Failure(result.Outcome);
        return result.Created ? StatusCode(StatusCodes.Status201Created, result.Receipt) : Ok(result.Receipt);
    }

    /// <summary>Receipts issued by the caller's merchant, optionally only those created or assigned after <paramref name="since"/>.</summary>
    [HttpGet("{merchantId:int}/receipt", Name = nameof(ListIssuedReceipts))]
    public async Task<ActionResult<IReadOnlyList<GetReceiptDTO>>> ListIssuedReceipts(int merchantId, [FromQuery] DateTimeOffset? since, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        var receipts = await receiptService.ListIssuedAsync(userId, merchantId, since?.UtcDateTime, cancellationToken);
        return receipts is null ? Forbid() : Ok(receipts);
    }

    /// <summary>Gives an issued receipt to the customer with this member number.</summary>
    [HttpPost("{merchantId:int}/receipt/{receiptId:int}/assign", Name = nameof(AssignReceipt))]
    public async Task<ActionResult<GetReceiptDTO>> AssignReceipt(int merchantId, int receiptId, AssignReceiptRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        var validation = await assignValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid) return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));

        var result = await receiptService.AssignAsync(userId, merchantId, receiptId, request.MemberNo, cancellationToken);
        return result.Outcome == ReceiptOutcome.Ok ? Ok(result.Receipt) : Failure(result.Outcome);
    }

    private ActionResult Failure(ReceiptOutcome outcome) => outcome switch
    {
        ReceiptOutcome.NotOwner => Forbid(),
        ReceiptOutcome.MemberNotFound => Problem(title: "Member not found.", statusCode: StatusCodes.Status404NotFound),
        ReceiptOutcome.AssignedToSomeoneElse => Problem(title: "The receipt already belongs to another customer.", statusCode: StatusCodes.Status409Conflict),
        _ => NotFound(),
    };
}
