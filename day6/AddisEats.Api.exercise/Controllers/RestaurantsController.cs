using AddisEats.Api.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantsController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RestaurantDto>), StatusCodes.Status200OK)]
    public IActionResult Search(
        [FromQuery] string? area = null,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10)
    {
        if (page < 1) page = 1;
        if (limit < 1) limit = 10;

        var results = _restaurantService.Search(area, page, limit);
        return Ok(results);
    }

    [HttpGet("{restaurantId:int}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var restaurant = _restaurantService.GetById(id);
        if (restaurant is null)
        {
            return NotFound(new { error = $"Restaurant {id} was not found." });
        }

        return Ok(restaurant);
    }

    [HttpGet("{id:int}/menu")]
    [ProducesResponseType(typeof(IReadOnlyList<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetMenu(int id)
    {
        var menu = _restaurantService.GetMenuByRestaurantId(id);
        if (menu is null)
        {
            return NotFound(new { error = $"Restaurant {id} was not found." });
        }

        return Ok(menu);
    }
}