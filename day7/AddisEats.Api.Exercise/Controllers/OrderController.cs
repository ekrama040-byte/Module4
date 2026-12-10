using AddisEats.Api.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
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
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> GetById(int id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
        {
            return NotFound(new { error = $"Order {id} was not found." });
        }

        return Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            return BadRequest(new { error = "CustomerName is required." });
        }

        if (request.TotalEtb <= 0m)
        {
            return BadRequest(new { error = "TotalEtb must be greater than 0." });
        }

        if (_restaurantService.GetById(request.RestaurantId) is null)
        {
            return BadRequest(new { error = $"Restaurant {request.RestaurantId} does not exist." });
        }

        var created = _orderService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        var updated = _orderService.UpdateStatus(id, request.Status);
        if (updated is null)
        {
            return NotFound(new { error = $"Order {id} was not found." });
        }

        return Ok(updated);
    }
}