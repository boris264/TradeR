namespace TradeR.UI.Models
{
    public record PagedList<T>(
        IReadOnlyList<T> Items,
        int Page,
        int PageSize,
        int TotalCount,
        int TotalPages);
}
