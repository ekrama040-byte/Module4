namespace AddisEats.Api.Dtos;

/// <summary>Standard paginated collection envelope.</summary>
public record PagedResponse<T>(
    IReadOnlyList<T> Items,
    /// <example>12</example>
    int TotalCount,
    /// <example>1</example>
    int Page,
    /// <example>10</example>
    int Limit
);