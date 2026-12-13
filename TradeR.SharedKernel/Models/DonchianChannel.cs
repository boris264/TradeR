namespace TradeR.SharedKernel.Models
{
    public readonly record struct DonchianChannel(
        double High,
        double Low,
        double Middle);
}
