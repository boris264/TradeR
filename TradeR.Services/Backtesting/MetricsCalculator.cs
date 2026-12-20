using System;
using System.Collections.Generic;
using TradeR.Services.Errors;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Trades;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Results;

namespace TradeR.Services.Backtesting
{
    public static class MetricsCalculator
    {
        public static Result<BacktestMetrics> Calculate(
            Guid id,
            double accountSize,
            IEnumerable<Trade> trades)
        {
            var wonTrades = new List<Trade>();
            var lostTrades = new List<Trade>();
            var breakEvenTrades = new List<Trade>();

            var metrics = new BacktestMetrics()
            {
                Id = id,
            };

            var runningAccountSize = accountSize;
            var peakAccountSize = accountSize;

            foreach (var trade in trades)
            {
                if (trade.ExitReason == "End of backtest")
                {
                    continue;
                }

                if (trade.PnL < 0)
                {
                    lostTrades.Add(trade);
                    metrics.GrossLoss += trade.PnL;
                    metrics.AverageLoss += trade.PnL;

                    if (trade.PnL < metrics.LargestLoss)
                    {
                        metrics.LargestLoss = trade.PnL;
                    }
                }
                else if (trade.PnL > 0)
                {
                    wonTrades.Add(trade);
                    metrics.GrossProfit += trade.PnL;
                    metrics.AverageWin += trade.PnL;

                    if (trade.PnL > metrics.LargestWin)
                    {
                        metrics.LargestWin = trade.PnL;
                    }
                }
                else
                {
                    breakEvenTrades.Add(trade);
                }

                if (trade.Position == PositionDirection.Long)
                {
                    metrics.LongTrades++;
                    metrics.LongProfitAndLoss += trade.PnL;
                }
                else
                {
                    metrics.ShortTrades++;
                    metrics.ShortProfitAndLoss += trade.PnL;
                }

                runningAccountSize += trade.PnL;
                peakAccountSize = Math.Max(peakAccountSize, runningAccountSize);

                var drawdown = (runningAccountSize - peakAccountSize) / peakAccountSize * 100;

                if (drawdown < metrics.MaxDrawdown)
                {
                    metrics.MaxDrawdown = drawdown;
                }

                metrics.AverageHoldTimeInMinutes += (int)(trade.CloseTime - trade.OpenTime).TotalMinutes;
                metrics.NetProfitAndLoss += trade.PnL;
                metrics.TotalFees += trade.Fees;
                metrics.Expectancy += trade.PnL;
                metrics.TradesCount++;
            }

            if (metrics.TradesCount == 0)
            {
                return BacktestErrors.NoTrades(id);
            }

            metrics.PercentageWinrate = wonTrades.Count / (double)metrics.TradesCount * 100.0;
            metrics.ProfitFactor = lostTrades.Count == 0 ? null : metrics.GrossProfit / -metrics.GrossLoss;

            metrics.AverageWin = wonTrades.Count == 0 ? 0 : metrics.AverageWin / wonTrades.Count;
            metrics.AverageLoss = lostTrades.Count == 0 ? 0 : metrics.AverageLoss / lostTrades.Count;

            metrics.PayoffRatio = lostTrades.Count == 0 ? null : metrics.AverageWin / -metrics.AverageLoss;
            metrics.Expectancy /= metrics.TradesCount;

            metrics.AverageHoldTimeInMinutes /= metrics.TradesCount;

            metrics.PercentageReturn = (runningAccountSize - accountSize) / accountSize * 100;

            return metrics;
        }
    }
}
