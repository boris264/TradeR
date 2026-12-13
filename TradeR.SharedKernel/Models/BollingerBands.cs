namespace TradeR.SharedKernel.Models
{
    public readonly record struct BollingerBands(
        double Middle,
        double UpperBand,
        double LowerBand);
}
