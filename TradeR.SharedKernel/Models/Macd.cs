namespace TradeR.SharedKernel.Models
{
    public readonly record struct Macd(
        double MacdLine,
        double SignalLine,
        double Histogram,
        double BaseLine = 0.0);
}
