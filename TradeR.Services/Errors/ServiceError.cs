using TradeR.SharedKernel.Results;

namespace TradeR.Services.Errors
{
    public sealed record ServiceError(string Code, string Message, ErrorType Type)
        : Error(Code, Message);
}
