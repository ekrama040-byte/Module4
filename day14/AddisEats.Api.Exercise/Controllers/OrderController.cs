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
}