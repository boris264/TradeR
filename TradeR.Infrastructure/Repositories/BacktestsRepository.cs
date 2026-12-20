using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Services.Interfaces;
using TradeR.Services.Models.Backtesting;
using TradeR.Services.Models.Trades;
using TradeR.SharedKernel.Results;

namespace TradeR.Infrastructure.Repositories
{
    public class BacktestsRepository : IBacktestsRepository
    {
        private const string InsertBacktestSql = """
        INSERT INTO public.backtests (instrument, strategy_name, interval_minutes, "from", "to", initial_balance, risk_size)
        VALUES (@Instrument, @StrategyName, @IntervalMinutes, @From AT TIME ZONE 'UTC', @To AT TIME ZONE 'UTC', @InitialBalance, @RiskSize)
        RETURNING id
        """;

        private const string InsertBacktestTradesSql = """
        INSERT INTO public.backtests_trades (
            backtest_id,
            direction,
            amount,
            bought_amount,
            currency,
            open_price,
            close_price,
            total_fees,
            profit_and_loss,
            open_time,
            close_time,
            entry_reason,
            exit_reason
        )
        VALUES (
            @BacktestId,
            CAST(@Direction AS position_direction),
            @Amount,
            @BoughtAmount,
            @Currency,
            @OpenPrice,
            @ClosePrice,
            @TotalFees,
            @ProfitAndLoss,
            @OpenTime AT TIME ZONE 'UTC',
            @CloseTime AT TIME ZONE 'UTC',
            @EntryReason,
            @ExitReason
        )
        """;

        private const string GetBacktestInformationSql = """
        SELECT b.id AS Id,
               b.instrument AS AssetPair,
               b.strategy_name AS StrategyName,
               b.interval_minutes AS Interval,
               b."from" AS "From",
               b."to" AS "To",
               CAST((SELECT COUNT(*) FROM public.backtests_trades t WHERE t.backtest_id = b.id) AS INT) AS TradesCount,
               b.initial_balance AS InitialBalance
        FROM public.backtests b
        WHERE b.id = @Id
        """;

        private const string GetBacktestTradesSql = """
        SELECT b.instrument AS AssetPair,
               b.interval_minutes AS Interval,
               b.strategy_name AS Strategy,
               CAST(t.direction AS TEXT) AS Position,
               t.amount AS CoinAmount,
               t.bought_amount AS BoughtAmount,
               t.currency AS Currency,
               t.open_price AS OpenPrice,
               t.close_price AS ClosePrice,
               t.total_fees AS Fees,
               t.profit_and_loss AS PnL,
               t.open_time AT TIME ZONE 'UTC' AS OpenTime,
               t.close_time AT TIME ZONE 'UTC' AS CloseTime,
               t.entry_reason AS EntryReason,
               t.exit_reason AS ExitReason,
               b.initial_balance AS AccountSize
        FROM public.backtests_trades t
        JOIN public.backtests b ON b.id = t.backtest_id
        WHERE t.backtest_id = @BacktestId
        ORDER BY t.close_time
        """;

        private readonly ILogger<BacktestsRepository> logger;
        private readonly NpgsqlDataSource dataSource;

        public BacktestsRepository(
            ILogger<BacktestsRepository> logger,
            NpgsqlDataSource npgsqlDataSource)
        {
            this.logger = logger;
            this.dataSource = npgsqlDataSource;
        }

        public async Task<Result<Guid>> CreateAsync(
            Backtest backtest,
            CancellationToken cancellationToken = default)
        {
            using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
            using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                var insertedBacktestId = await connection.ExecuteScalarAsync<Guid>(new CommandDefinition(
                    InsertBacktestSql,
                    new
                    {
                        backtest.Instrument,
                        backtest.StrategyName,
                        backtest.IntervalMinutes,
                        backtest.From,
                        backtest.To,
                        backtest.InitialBalance,
                        backtest.RiskSize,
                    },
                    cancellationToken: cancellationToken));

                if (insertedBacktestId == Guid.Empty)
                {
                    return Result.Failure<Guid>(new Error(
                        "BacktestsRepository.Create",
                        "Failed to create backtest"));
                }

                if (backtest.Trades.Count > 0)
                {
                    var insertedTrades = await connection.ExecuteAsync(new CommandDefinition(
                        InsertBacktestTradesSql,
                        backtest.Trades.Select(t => new
                        {
                            BacktestId = insertedBacktestId,
                            Direction = t.Position.ToString().ToLower(),
                            Amount = t.CoinAmount,
                            t.BoughtAmount,
                            t.Currency,
                            t.OpenPrice,
                            t.ClosePrice,
                            TotalFees = t.Fees,
                            ProfitAndLoss = t.PnL,
                            t.OpenTime,
                            t.CloseTime,
                            t.EntryReason,
                            t.ExitReason
                        }),
                        cancellationToken: cancellationToken));

                    if (insertedTrades != backtest.Trades.Count)
                    {
                        logger.LogError(
                            "Failed to insert some of the trades, backtest trades: {BacktestTrades}, inserted trades: {InsertedTrades}",
                            backtest.Trades.Count,
                            insertedTrades);

                        await transaction.RollbackAsync(cancellationToken);
                        return Result.Failure<Guid>(new Error(
                            "BacktestsRepository.Create",
                            "Some of the backtest's trades couldn't be inserted"));
                    }
                }

                await transaction.CommitAsync(cancellationToken);
                return Result.Success(insertedBacktestId);
            }
            catch (Exception e)
            {
                logger.LogError(e, "An error occurred while saving backtest and its trades");
                transaction.Rollback();

                return Result.Failure<Guid>(new Error(
                    "BacktestsRepository.Create",
                    "An error occurred while saving backtest and its trades"));
            }
        }

        public async Task<BacktestInformation?> GetInformationAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
            var information = await connection.QuerySingleOrDefaultAsync<BacktestInformation>(new CommandDefinition(
                GetBacktestInformationSql,
                new { Id = id },
                cancellationToken: cancellationToken));

            if (information == null)
            {
                return null;
            }

            return information with
            {
                From = DateTime.SpecifyKind(information.From, DateTimeKind.Utc),
                To = DateTime.SpecifyKind(information.To, DateTimeKind.Utc)
            };
        }

        public async Task<IEnumerable<Trade>> GetTradesAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
            var trades = await connection.QueryAsync<Trade>(new CommandDefinition(
                GetBacktestTradesSql,
                new { BacktestId = id },
                cancellationToken: cancellationToken));

            return trades;
        }
    }
}
