using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
[Tags("Orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;

    public OrdersController(IOrderService orderService, IAuthorizationService authorizationService)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
    }

    /// <summary>Fetches a single order (owner customer or target restaurant only).</summary>
    /// <response code="200">Returns the matching order.</response>
    /// <response code="401">Missing or invalid Bearer token.</response>
    /// <response code="403">Caller is neither the order owner nor the target restaurant.</response>
    /// <response code="404">Order does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var result = _orderService.GetEntityById(id);
        if (!result.IsSuccess)
        {
            return ApiProblem.FromError(HttpContext, result.Error!);
        }

        var auth = await _authorizationService.AuthorizeAsync(User, result.Value!, "CanReadOrder");
        if (!auth.Succeeded)
        {
            return Forbid();
        }

        return Ok(result.Value!.ToDto());
    }

    /// <summary>Places a new order (Customer role only; total computed server-side).</summary>
    /// <response code="201">Order created; Location header points to the new order.</response>
    /// <response code="400">Validation failed or restaurantId does not exist.</response>
    /// <response code="401">Missing or invalid Bearer token.</response>
    /// <response code="403">Only Customer accounts can place orders.</response>
    /// <response code="404">Menu item not found.</response>
    /// <response code="409">Target restaurant has an empty menu.</response>
    [HttpPost]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest request)
    {
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(sub, out var customerId))
        {
            return Unauthorized();
        }

        var result = _orderService.Place(customerId, request);
        if (!result.IsSuccess)
        {
            return ApiProblem.FromError(HttpContext, result.Error!);
        }

        var dto = result.Value!.ToDto();
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    /// <summary>Updates order status (target restaurant or courier only).</summary>
    /// <response code="200">Order status updated.</response>
    /// <response code="400">Invalid status value.</response>
    /// <response code="401">Missing or invalid Bearer token.</response>
    /// <response code="403">Caller is not the target restaurant or a courier.</response>
    /// <response code="404">Order does not exist.</response>
    /// <response code="409">Invalid status transition.</response>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Restaurant,Courier")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderDto>> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var entityResult = _orderService.GetEntityById(id);
        if (!entityResult.IsSuccess)
        {
            return ApiProblem.FromError(HttpContext, entityResult.Error!);
        }

        var auth = await _authorizationService.AuthorizeAsync(User, entityResult.Value!, "CanUpdateOrderStatus");
        if (!auth.Succeeded)
        {
            return Forbid();
        }

        var result = _orderService.UpdateStatus(id, request.Status!.Value);
        return result.IsSuccess ? Ok(result.Value) : ApiProblem.FromError(HttpContext, result.Error!);
    }

    /// <summary>Deletes an order (order owner only).</summary>
    /// <response code="204">Order deleted.</response>
    /// <response code="401">Missing or invalid Bearer token.</response>
    /// <response code="403">Caller is not the owner of this order.</response>
    /// <response code="404">Order does not exist.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var entityResult = _orderService.GetEntityById(id);
        if (!entityResult.IsSuccess)
        {
            return ApiProblem.FromError(HttpContext, entityResult.Error!);
        }

        var auth = await _authorizationService.AuthorizeAsync(User, entityResult.Value!, "CanDeleteOrder");
        if (!auth.Succeeded)
        {
            return Forbid();
        }

        var result = _orderService.Delete(id);
        return result.IsSuccess ? NoContent() : ApiProblem.FromError(HttpContext, result.Error!);
    }
    /// <summary>Uploads a courier delivery confirmation photo (Courier role only).</summary>
[HttpPost("{id:int}/delivery-photo")]
[Authorize(Roles = "Courier")]
[RequestSizeLimit(5 * 1024 * 1024)]
[Consumes("multipart/form-data")]
[ProducesResponseType(StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status413PayloadTooLarge)]
public async Task<IActionResult> UploadDeliveryPhoto(int id, IFormFile file, CancellationToken ct)
{
    var entityResult = _orderService.GetEntityById(id);
    if (!entityResult.IsSuccess)
    {
        return ApiProblem.FromError(HttpContext, entityResult.Error!);
    }

    var validationError = await ImageFileValidator.ValidateAsync(file, ct);
    if (validationError is not null)
    {
        return ApiProblem.FromError(HttpContext, validationError);
    }

    await using var stream = file.OpenReadStream();
    var signatureError = await ImageFileValidator.ValidateSignatureAndRewindAsync(stream, ct);
    if (signatureError is not null)
    {
        return ApiProblem.FromError(HttpContext, signatureError);
    }

    var order = entityResult.Value!;
    var oldFile = order.DeliveryPhotoStoredName;
    var storedName = await _fileStorage.SaveAsync(stream, Path.GetExtension(file.FileName), ct);

    order.DeliveryPhotoStoredName = storedName;
    order.DeliveryPhotoOriginalName = Path.GetFileName(file.FileName);
    order.DeliveryPhotoContentType = file.ContentType;

    if (!string.IsNullOrWhiteSpace(oldFile))
    {
        await _fileStorage.DeleteAsync(oldFile, ct);
    }

    Response.Headers["Cache-Control"] = "private, no-store";
    return CreatedAtAction(nameof(GetDeliveryPhoto), new { id }, new
    {
        orderId = id,
        originalFileName = order.DeliveryPhotoOriginalName,
        contentType = order.DeliveryPhotoContentType,
        sizeBytes = file.Length
    });
}

/// <summary>Reads a delivery confirmation photo (order owner, target restaurant, or courier; never cached).</summary>
[HttpGet("{id:int}/delivery-photo")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetDeliveryPhoto(int id, CancellationToken ct)
{
    var entityResult = _orderService.GetEntityById(id);
    if (!entityResult.IsSuccess)
    {
        return ApiProblem.FromError(HttpContext, entityResult.Error!);
    }

    var order = entityResult.Value!;
    var isCourier = User.IsInRole("Courier");
    var auth = await _authorizationService.AuthorizeAsync(User, order, "CanReadOrder");
    if (!isCourier && !auth.Succeeded)
    {
        return Forbid();
    }

    if (string.IsNullOrWhiteSpace(order.DeliveryPhotoStoredName))
    {
        return ApiProblem.Create(HttpContext, StatusCodes.Status404NotFound,
            "PHOTO_NOT_FOUND", "Photo not found", $"No delivery photo found for order {id}.");
    }

    var stream = await _fileStorage.OpenReadAsync(order.DeliveryPhotoStoredName, ct);
    if (stream is null)
    {
        return ApiProblem.Create(HttpContext, StatusCodes.Status404NotFound,
            "PHOTO_NOT_FOUND", "Photo not found", $"Stored delivery photo for order {id} is missing.");
    }

    Response.Headers["Cache-Control"] = "private, no-store";
    return File(stream, order.DeliveryPhotoContentType ?? "image/jpeg");
}
/// <summary>Submits a complaint for an order (order owner only) and returns 201 immediately.</summary>
[HttpPost("{id:int}/complaints")]
[Authorize(Roles = "Customer")]
[ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<ActionResult<ComplaintDto>> CreateComplaint(
    int id, [FromBody] CreateComplaintRequest request, CancellationToken ct)
{
    var entityResult = _orderService.GetEntityById(id);
    if (!entityResult.IsSuccess)
    {
        return ApiProblem.FromError(HttpContext, entityResult.Error!);
    }

    var auth = await _authorizationService.AuthorizeAsync(User, entityResult.Value!, "CanDeleteOrder");
    if (!auth.Succeeded)
    {
        return Forbid();
    }

    var created = await _complaintService.CreateAsync(id, entityResult.Value!.CustomerId, request, ct);
    return StatusCode(StatusCodes.Status201Created, created);
}
}