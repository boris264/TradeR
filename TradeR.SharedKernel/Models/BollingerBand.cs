namespace TradeR.SharedKernel.Models
{
    public readonly record struct BollingerBand(
        double Middle,
        double UpperBand,
        double LowerBand);
}
