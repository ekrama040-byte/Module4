using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IRestaurantService _restaurantService;

    public OrdersController(IOrderService orderService, IRestaurantService restaurantService)
    {
        _orderService = orderService;
        _restaurantService = restaurantService;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> GetById(int id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
        {
            return ApiProblem.Create(
                StatusCodes.Status404NotFound,
                "ORDER_NOT_FOUND",
                "Order not found",
                $"Order {id} was not found.",
                HttpContext.Request.Path);
        }

        return Ok(order);
    }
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
        var err = result.Error!;
        return ApiProblem.Create(
            err.StatusCode,
            err.Code,
            err.Title,
            err.Detail,
            HttpContext.Request.Path);
    }

    var dto = result.Value!.ToDto();
    return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
}

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var (updated, conflict) = _orderService.UpdateStatus(id, request.Status);

        if (conflict)
        {
            return ApiProblem.Create(
                StatusCodes.Status409Conflict,
                "INVALID_ORDER_STATUS_TRANSITION",
                "Invalid order status transition",
                "Cannot cancel an order that has already been delivered.",
                HttpContext.Request.Path);
        }

        if (updated is null)
        {
            return ApiProblem.Create(
                StatusCodes.Status404NotFound,
                "ORDER_NOT_FOUND",
                "Order not found",
                $"Order {id} was not found.",
                HttpContext.Request.Path);
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        if (!_orderService.Delete(id))
        {
            return ApiProblem.Create(
                StatusCodes.Status404NotFound,
                "ORDER_NOT_FOUND",
                "Order not found",
                $"Order {id} was not found.",
                HttpContext.Request.Path);
        }

        return NoContent();
    }
}