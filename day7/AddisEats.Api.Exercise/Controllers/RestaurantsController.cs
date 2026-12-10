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
    [RejectUnknownQueryParams("area", "areas", "maxFeeEtb", "page", "limit")]
    [ProducesResponseType(typeof(PagedResponse<RestaurantDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<PagedResponse<RestaurantDto>> Search([FromQuery] RestaurantQuery query)
   {
    return Ok(_restaurantService.Search(query));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> GetById(int id)
    {
        var restaurant = _restaurantService.GetById(id);
        if (restaurant is null)
        {
            return NotFound(new { error = $"Restaurant {id} was not found." });
        }

        return Ok(restaurant);
    }

    [HttpGet("{id:int}/menu")]
    [ProducesResponseType(typeof(PagedResponse<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<PagedResponse<MenuItemDto>> GetMenu(int id)
    {
        var menu = _restaurantService.GetMenuByRestaurantId(id);
        if (menu is null)
        {
            return NotFound(new { error = $"Restaurant {id} was not found." });
        }

        return Ok(menu);
    }
}