namespace TradeR.SharedKernel.Models
{
    public record struct Macd(
        double MacdLine,
        double SignalLine,
        double Histogram,
        double BaseLine = 0.0);
}
