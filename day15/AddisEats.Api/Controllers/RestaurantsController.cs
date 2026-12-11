/// <summary>Adds a new menu item to a restaurant (Verified owner restaurant only).</summary>
/// <response code="201">Menu item created.</response>
/// <response code="400">Validation failed.</response>
/// <response code="401">Missing or invalid Bearer token.</response>
/// <response code="403">Caller is not a verified owner of this restaurant.</response>
/// <response code="404">Restaurant does not exist.</response>
[HttpPost("{id:int}/menu-items")]
[Authorize(Policy = "VerifiedRestaurant")]
[ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<ActionResult<MenuItemDto>> AddMenuItem(int id, [FromBody] CreateMenuItemRequest request)
{
    var auth = await _authorizationService.AuthorizeAsync(User, id, "CanManageRestaurant");
    if (!auth.Succeeded)
    {
        return Forbid();
    }

    var result = _restaurantService.AddMenuItem(id, request);
    if (!result.IsSuccess)
    {
        return ApiProblem.FromError(HttpContext, result.Error!);
    }

    return StatusCode(StatusCodes.Status201Created, result.Value);
}