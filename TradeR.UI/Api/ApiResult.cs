using System.Diagnostics.CodeAnalysis;

namespace TradeR.UI.Api
{
    public sealed class ApiResult<T>
    {
        private ApiResult(T? value, ApiError? error)
        {
            Value = value;
            Error = error;
        }

        [MemberNotNullWhen(true, nameof(Value))]
        [MemberNotNullWhen(false, nameof(Error))]
        public bool IsSuccess => Error is null;

        public T? Value { get; }

        public ApiError? Error { get; }

        public static implicit operator ApiResult<T>(T value)
        {
            return new ApiResult<T>(value, null);
        }

        public static implicit operator ApiResult<T>(ApiError error)
        {
            return new ApiResult<T>(default, error);
        }
    }
}
