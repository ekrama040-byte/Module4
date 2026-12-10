using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IMenuService
{
    IReadOnlyList<MenuItem> GetAll(string? category, int pageSize);
    MenuItem? GetById(int id);
    MenuItem Create(CreateMenuItemRequest request);
}