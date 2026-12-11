namespace AddisEats.Api.Dtos;

public record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int Limit
);