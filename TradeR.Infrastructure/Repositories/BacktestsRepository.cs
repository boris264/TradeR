using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradeR.Infrastructure.Models.Db;
using TradeR.Infrastructure.Repositories.Interfaces;
using TradeR.SharedKernel.Results;

namespace TradeR.Infrastructure.Repositories
{
    public class BacktestsRepository : IBacktestsRepository
    {
        private const string InsertBacktestSql = """
        INSERT INTO public.backtests (instrument, strategy_name, interval_minutes, "from", "to", initial_balance, risk_size)
        VALUES (@Instrument, @StrategyName, @IntervalMinutes, @From, @To, @InitialBalance, @RiskSize)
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
            @OpenTime,
            @CloseTime,
            @EntryReason,
            @ExitReason
        )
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
                            Direction = t.Direction.ToString().ToLower(),
                            t.Amount,
                            t.BoughtAmount,
                            t.Currency,
                            t.OpenPrice,
                            t.ClosePrice,
                            t.TotalFees,
                            t.ProfitAndLoss,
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
    }
}
