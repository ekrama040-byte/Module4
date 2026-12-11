using AddisEats.Api.Dtos;
using AddisEats.Api.Errors;
using AddisEats.Api.Filters;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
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
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<PagedResponse<RestaurantDto>> Search([FromQuery] RestaurantQuery query)
    {
        return Ok(_restaurantService.Search(query));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> GetById(int id)
    {
        var result = _restaurantService.GetById(id);
        return result.IsSuccess ? Ok(result.Value) : ApiProblem.FromError(HttpContext, result.Error!);
    }

    [HttpGet("{id:int}/menu-items")]
    [RejectUnknownQueryParams("page", "limit")]
    [ProducesResponseType(typeof(PagedResponse<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<PagedResponse<MenuItemDto>> GetMenuItems(
        int id,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10)
    {
        var result = _restaurantService.GetMenuByRestaurantId(id, page, limit);
        return result.IsSuccess ? Ok(result.Value) : ApiProblem.FromError(HttpContext, result.Error!);
    }
}