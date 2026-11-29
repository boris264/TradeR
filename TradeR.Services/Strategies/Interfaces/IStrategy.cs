using TradeR.Services.Models.Candles;
using TradeR.Services.Models.Signals;
using TradeR.Services.Strategies.Enums;

namespace TradeR.Services.Strategies.Interfaces
{
    public interface IStrategy
    {
        /// <summary>
        /// Name of the strategy, e.g. VWAP x 9 EMA Cross
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// The amount of candles that need to be loaded beforehand, for the strategy
        /// to run succesfully
        /// </summary>
        public int CandlesToPreload { get; }

        /// <summary>
        /// Provides the next candle for the strategy
        /// </summary>
        /// <param name="candle">The OHLCVT candle</param>
        /// <returns>A signal, if the strategy's conditions are met, null otherwise</returns>
        Signal? Next(OhlcvtCandle candle);
        void ChangeState(StrategyState newState);
    }
}
