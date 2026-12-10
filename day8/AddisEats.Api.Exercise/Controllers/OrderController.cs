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
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            return ApiProblem.Create(
                StatusCodes.Status400BadRequest,
                "CUSTOMER_NAME_REQUIRED",
                "Customer name is required",
                "CustomerName must not be empty.",
                HttpContext.Request.Path);
        }

        if (request.TotalEtb <= 0m)
        {
            return ApiProblem.Create(
                StatusCodes.Status400BadRequest,
                "INVALID_ORDER_TOTAL",
                "Invalid order total",
                "TotalEtb must be greater than 0.",
                HttpContext.Request.Path);
        }

        if (_restaurantService.GetById(request.RestaurantId) is null)
        {
            return ApiProblem.Create(
                StatusCodes.Status400BadRequest,
                "UNKNOWN_RESTAURANT_REFERENCE",
                "Unknown restaurant",
                $"Restaurant {request.RestaurantId} does not exist.",
                HttpContext.Request.Path);
        }

        var created = _orderService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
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