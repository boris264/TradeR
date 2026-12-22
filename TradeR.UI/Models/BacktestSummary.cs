namespace TradeR.UI.Models
{
    public record BacktestSummary(
        Guid Id,
        string AssetPair,
        string StrategyName,
        MarketInterval Interval,
        DateTime CreatedOn);
}
