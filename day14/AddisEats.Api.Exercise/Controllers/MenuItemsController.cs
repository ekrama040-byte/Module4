using AddisEats.Api.Errors;
using AddisEats.Api.Services;
using AddisEats.Api.Storage;
using AddisEats.Api.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/menu-items")]
[Tags("Menu Items")]
[Authorize]
public class MenuItemsController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;
    private readonly IAuthorizationService _authorizationService;
    private readonly IFileStorage _fileStorage;

    public MenuItemsController(
        IRestaurantService restaurantService,
        IAuthorizationService authorizationService,
        IFileStorage fileStorage)
    {
        _restaurantService = restaurantService;
        _authorizationService = authorizationService;
        _fileStorage = fileStorage;
    }
    /// <summary>Serves a menu item photograph with public caching.</summary>
[HttpGet("{id:int}/photo")]
[AllowAnonymous]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetPhoto(int id, CancellationToken ct)
{
    var found = _restaurantService.FindMenuItem(id);
    if (found is null || string.IsNullOrWhiteSpace(found.Value.Item.PhotoStoredName))
    {
        return ApiProblem.Create(HttpContext, StatusCodes.Status404NotFound,
            "PHOTO_NOT_FOUND", "Photo not found", $"No photo found for menu item {id}.");
    }

    var stream = await _fileStorage.OpenReadAsync(found.Value.Item.PhotoStoredName, ct);
    if (stream is null)
    {
        return ApiProblem.Create(HttpContext, StatusCodes.Status404NotFound,
            "PHOTO_NOT_FOUND", "Photo not found", $"Stored photo for menu item {id} is missing.");
    }

    Response.Headers["Cache-Control"] = "public, max-age=86400";
    return File(stream, found.Value.Item.PhotoContentType ?? "image/jpeg");
}

    /// <summary>Uploads or replaces a menu item photograph (owning verified restaurant only).</summary>
    [HttpPost("{id:int}/photo")]
    [Authorize(Policy = "VerifiedRestaurant")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile file, CancellationToken ct)
    {
        var found = _restaurantService.FindMenuItem(id);
        if (found is null)
        {
            return ApiProblem.Create(HttpContext, StatusCodes.Status404NotFound,
                "MENU_ITEM_NOT_FOUND", "Menu item not found", $"Menu item {id} was not found.");
        }

        var auth = await _authorizationService.AuthorizeAsync(User, found.Value.Restaurant.Id, "CanManageRestaurant");
        if (!auth.Succeeded)
        {
            return Forbid();
        }

        // Validation, rewind, save, and cleanup wired in Exercises 3–8
        var validationError = await ImageFileValidator.ValidateAsync(file, ct);
        if (validationError is not null)
        {
            return ApiProblem.FromError(HttpContext, validationError);
        }

        await using var stream = file.OpenReadStream();
        var signatureError = await ImageFileValidator.ValidateSignatureAndRewindAsync(stream, ct);
        if (signatureError is not null)
        {
            return ApiProblem.FromError(HttpContext, signatureError);
        }

        var oldFile = found.Value.Item.PhotoStoredName;
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var storedName = await _fileStorage.SaveAsync(stream, extension, ct);

        found.Value.Item.PhotoStoredName = storedName;
        found.Value.Item.PhotoOriginalName = Path.GetFileName(file.FileName);
        found.Value.Item.PhotoContentType = file.ContentType;

        if (!string.IsNullOrWhiteSpace(oldFile))
        {
            await _fileStorage.DeleteAsync(oldFile, ct);
        }

        return CreatedAtAction(nameof(GetPhoto), new { id }, new
        {
            menuItemId = id,
            originalFileName = found.Value.Item.PhotoOriginalName,
            contentType = found.Value.Item.PhotoContentType,
            sizeBytes = file.Length
        });
    }
}