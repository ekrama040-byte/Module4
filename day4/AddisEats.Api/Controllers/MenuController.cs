using AddisEats.Api.Models;
using AddisEats.Api.Options;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menuService;
    private readonly MenuOptions _menuOptions;

    public MenuController(IMenuService menuService, IOptions<MenuOptions> menuOptions)
    {
        _menuService = menuService;
        _menuOptions = menuOptions.Value;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MenuItem>), StatusCodes.Status200OK)]
    public IActionResult GetAll([FromQuery] string? category = null, [FromQuery] int? pageSize = null)
    {
        var effectivePageSize = pageSize is > 0 ? pageSize.Value : _menuOptions.DefaultPageSize;
        var items = _menuService.GetAll(category, effectivePageSize);
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MenuItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var item = _menuService.GetById(id);
        if (item is null)
        {
            return NotFound(new { error = $"Menu item with id {id} was not found." });
        }

        return Ok(item);
    }

    [HttpPost]
    [ProducesResponseType(typeof(MenuItem), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] CreateMenuItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { error = "Name is required." });
        }

        if (string.IsNullOrWhiteSpace(request.Category))
        {
            return BadRequest(new { error = "Category is required." });
        }

        if (request.PriceEtb <= 0m)
        {
            return BadRequest(new { error = "PriceEtb must be greater than 0." });
        }

        var created = _menuService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}