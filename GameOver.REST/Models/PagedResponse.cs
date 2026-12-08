namespace GameOver.REST.Models;

public class PagedResponse<T>
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
}
