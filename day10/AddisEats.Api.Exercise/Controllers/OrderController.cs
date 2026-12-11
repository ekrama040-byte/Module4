using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
[Tags("Orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>Fetches a single order by its integer ID.</summary>
    /// <response code="200">Returns the matching order.</response>
    /// <response code="404">Order does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> GetById(int id)
    {
        var result = _orderService.GetById(id);
        return result.IsSuccess ? Ok(result.Value) : ApiProblem.FromError(HttpContext, result.Error!);
    }

    /// <summary>Places a new order and computes the total in ETB server-side.</summary>
    /// <response code="201">Order created; Location header points to the new order.</response>
    /// <response code="400">Validation failed or restaurantId does not exist.</response>
    /// <response code="404">One or more requested menu items were not found.</response>
    /// <response code="409">The target restaurant has an empty menu.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest request)
    {
        var result = _orderService.Place(request);
        if (!result.IsSuccess)
        {
            return ApiProblem.FromError(HttpContext, result.Error!);
        }

        var dto = result.Value!.ToDto();
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    /// <summary>Updates the lifecycle status of an existing order.</summary>
    /// <response code="200">Order status updated.</response>
    /// <response code="400">Invalid status value.</response>
    /// <response code="404">Order does not exist.</response>
    /// <response code="409">Invalid status transition (e.g., cancelling a delivered order).</response>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var result = _orderService.UpdateStatus(id, request.Status!.Value);
        return result.IsSuccess ? Ok(result.Value) : ApiProblem.FromError(HttpContext, result.Error!);
    }

    /// <summary>Deletes an order by its integer ID.</summary>
    /// <response code="204">Order deleted successfully.</response>
    /// <response code="404">Order does not exist.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var result = _orderService.Delete(id);
        return result.IsSuccess ? NoContent() : ApiProblem.FromError(HttpContext, result.Error!);
    }
}