namespace TradeR.UI.Api
{
    internal sealed record ApiErrorResponse(
        ApiError? Error,
        Dictionary<string, string[]>? Errors);
}
