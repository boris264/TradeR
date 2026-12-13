namespace TradeR.SharedKernel.Models
{
    public record struct BollingerBands(
        double Middle,
        double UpperBand,
        double LowerBand);
}
