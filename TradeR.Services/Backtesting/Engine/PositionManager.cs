using System;
using TradeR.Services.Models.Market;
using TradeR.Services.Models.User;
using TradeR.SharedKernel.Common;
using TradeR.SharedKernel.Enums;
using TradeR.SharedKernel.Results;

namespace Backtester.Engine
{
    internal class PositionManager
    {
        private readonly PnLCalculator pnLCalculator;
        private readonly Account account;
        private readonly double fee;

        public double Balance => account.Balance;

        public PositionManager(double fee, double accountBalance, double riskSize)
        {
            this.fee = fee;

            account = new Account()
            {
                Balance = accountBalance,
                RiskSize = riskSize
            };
            pnLCalculator = new PnLCalculator(fee);
        }

        public Result<Position> OpenPosition(
            double price,
            double? takeProfitPrice,
            double? stopLossPrice,
            PositionDirection direction,
            long timestamp,
            string reason)
        {
            var canOpenPositonResult = CanOpenPosition(direction, price, stopLossPrice);
            if (canOpenPositonResult.IsFailure)
            {
                return Result.Failure<Position>(canOpenPositonResult.Error);
            }

            var amountToBuyBasedOnRiskSize = Math.Abs(account.RiskAmount / (price - (stopLossPrice ?? 0)));
            var maxAmountAffordable = account.Balance / (price * (1 + fee));
            var amountToBuy = Math.Min(amountToBuyBasedOnRiskSize, maxAmountAffordable);
            var mainOrder = new Order()
            {
                Type = direction == PositionDirection.Long
                           ? OrderType.Buy
                           : OrderType.Sell,
                Amount = amountToBuy,
                Price = price
            };
            var position = new Position(
                direction,
                mainOrder,
                timestamp,
                reason);

            if (takeProfitPrice != null)
            {
                position.PlaceTakeProfit(amountToBuy, takeProfitPrice.Value);
            }

            if (stopLossPrice != null)
            {
                position.PlaceStopLoss(amountToBuy, stopLossPrice.Value);
            }

            return position;
        }

        public (double pnL, double fees) ClosePosition(
            Position position,
            double price,
            long timestamp,
            string reason)
        {
            var closeOrder = new Order()
            {
                Type = position.Direction == PositionDirection.Long
                           ? OrderType.Sell
                           : OrderType.Buy,
                Amount = position.OpenOrder.Amount,
                Price = price
            };
            position.Close(closeOrder, timestamp, reason);

            var pnl = pnLCalculator.Calculate(
                position!.OpenOrder.Price,
                position.OpenOrder.Amount,
                position.CloseOrder!.Price,
                position.CloseOrder.Amount,
                position.Direction);
            var fees = pnLCalculator.CalculateFees(
                position!.OpenOrder.Price,
                position.OpenOrder.Amount,
                position.CloseOrder!.Price,
                position.CloseOrder.Amount);

            account.Balance += pnl;

            return (pnl, fees);
        }

        private Result CanOpenPosition(
            PositionDirection direction,
            double price,
            double? stopLossPrice)
        {
            if (account.Balance <= 0)
            {
                return Result.Failure(new Error(
                    "PositionManager.position",
                    "Position cannot be opened, account balance is empty"));
            }

            var fillIsPastStop = direction == PositionDirection.Long
                                     ? price <= stopLossPrice
                                     : price >= stopLossPrice;
            if (fillIsPastStop)
            {
                return Result.Failure(new Error(
                    "PositionManager.position",
                    "Position cannot be opened, price is already below or above the stop price"));
            }

            return Result.Success();
        }
    }
}
