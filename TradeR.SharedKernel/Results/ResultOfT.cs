namespace TradeR.SharedKernel.Results
{
    /// <summary>The outcome of an operation that returns a <typeparamref name="TValue"/> on success.</summary>
    public sealed class Result<TValue> : Result
    {
        private readonly TValue? _value;

        internal Result(TValue? value, bool isSuccess, Error error)
            : base(isSuccess, error)
        {
            _value = value;
        }

        public TValue Value => _value!;

        public static implicit operator Result<TValue>(TValue value)
        {
            return Success(value);
        }

        public static implicit operator Result<TValue>(Error error)
        {
            return Failure<TValue>(error);
        }
    }
}
