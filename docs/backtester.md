# Backtester

## Overview
The Backtester runs trading strategies against historical candle data and records every trade each strategy takes, so the results can be analysed in Excel.

## Starting a backtest
The backtests are read from `backtests.json`. When it lists none, they're built in a menu instead.

- **`backtests.json`:** every entry is checked before anything runs. If one names an unknown strategy or asset pair, or a period outside the stored candles, the error is logged and no backtest runs.
- **Menu:** used when the file's list is empty.

## Backtest configuration
Each backtest has:

- **Start period**
- **End period**
- **Strategies** to run

Each strategy in the backtest has its own settings:

- **Currency pair(s):** one or more. Different strategies can use different pairs.
- **Interval:** the candle size. Different strategies can use different intervals.
- **Account size:** the amount in US dollars the account can buy with.
  - **Every pair gets the full account size.** A strategy with $10,000 trading BTC/USD and ETH/USD has $10,000 for each pair.
  - **Pairs quoted in another currency** (e.g. ETH/EUR) use the account size converted into that currency. The conversion happens **once, at the start of the backtest**, using the **historical exchange rate at the backtest's start period**, taken from the exchange's imported candles (e.g. EUR/USD).
- **Stop loss:** every entry has a stop loss. The strategy sets it in code (the 200 EMA strategy, for example, uses the signal candle's low or high, plus 0.1% room). It isn't chosen in the menu.

Leverage is not supported for now. It may be added in the future, but a strategy can only buy with the account size it has.

**Short positions are simulated.** No coins are borrowed: a short profits when the price falls and loses when it rises, sized from the same account size as a long.

## Execution flow
1. Start the Backtester. It reads `backtests.json`, or opens the menu when the file lists no backtests.
2. Configure the backtests, in the file or the menu: start and end period, which strategies to run, and each strategy's pairs, interval and account size.
3. Start the backtest. The Excel template is copied to create this backtest's workbook, and every selected strategy begins running.
4. Each strategy runs on each of its pairs separately, in parallel with the other strategies.
5. When a strategy finishes, its trades are appended as rows to the workbook's shared data sheet.
6. The template's formulas and graphs update automatically from the written trades.

## Architecture
C4 component diagram of the Backtester:

![Backtester components (C4)](images/tradeR_c4_components_backtester.png)

The editable source, which also has the System Context and Containers pages, is [images/tradeR_c4.drawio](images/tradeR_c4.drawio).

### Layers
- **Services** is the application core. It holds:
  - the own models: candle, signal (with its reason), trade and position;
  - the strategy interface and the strategies;
  - the interfaces the core consumes, such as the historical candle source;
  - the Market Data Loader;
  - the backtesting service: it validates a batch of backtests, then runs them with the simulation engine. One invalid backtest rejects the whole batch, and the engine is internal, so no project can skip the validation.
- **Infrastructure** holds the implementations of those interfaces:
  - the database candle reader, which converts rows into the Services candle model;
  - the Excel writer;
  - all database code (the Importer's data access moves here too);
  - the Kraken REST client, which stays a Kraken-specific detail.
- **Backtester** holds the menu, the reading of `backtests.json` and the composition root (DI registration). It also saves the results, because the backtesting service only returns them.
- **Dependency rule:** Infrastructure → Services → SharedKernel. Services never references Infrastructure. An interface lives with the code that consumes it.

## Strategies
- A strategy receives **one candle at a time** and keeps only the state it needs, never the full candle history:
  - streaming indicators (`Create` + `Add`), which keep only their own window;
  - per-day values such as the previous day's high, low or VWAP. The strategy updates today's values on every candle. When a candle from a new day arrives, it saves them as the previous day's values and starts again.
- **Position state:** the engine tells the strategy whether a position is open:
  - `LongPositionOpened` or `ShortPositionOpened` after it opens one;
  - `Idle` after a signal exit, a stop loss or a take profit.

  The strategy uses it to decide whether to look for an entry or for an exit.
- **Warm-up:** indicators need candles before the start date (a 200-period EMA has no value for its first 199 candles).
  - Each strategy says how many it needs with `CandlesToPreload`. These candles feed the strategy, but no trades are taken on them.
  - An EMA also depends on where it starts, so preloading only its period gives values that differ from platforms like TradingView, which start much further back. About 5 × the period is enough; the 200 EMA strategy preloads 1,200.
  - The Market Data Loader turns the number into a time window: `From − interval × CandlesToPreload`. Kraken skips intervals with no trades, so a window can hold fewer candles than asked for.

## Parallel strategy execution
- Multiple strategies run in parallel.
- Strategies are independent of each other. One strategy's execution does not affect another's.
- A strategy with several pairs runs on each pair separately. Each pair is traded on its own, not as one combined portfolio.

## Results
- **One Excel workbook per backtest**, created by copying the template [`TradeR.Infrastructure/Templates/BacktestTemplate.xlsx`](../TradeR.Infrastructure/Templates/BacktestTemplate.xlsx).
- **The template has one shared data sheet**, and it's the only sheet the Backtester writes to. Every strategy's trades go into it.
- **Each trade is one row**, with these columns:

| Column | Description |
|---|---|
| Asset pair | The pair traded, e.g. BTC/USD |
| Interval | The strategy's candle interval |
| Strategy name | Which strategy took the trade |
| Position | Long or Short |
| Coin amount | How many coins were bought or sold |
| Bought amount | The cost in the quote currency |
| Currency | The quote currency of the pair (EUR, CHF, USD), so results in different currencies aren't added together |
| Open price | Price per coin when the position was opened |
| Close price | Price per coin when the position was closed |
| Fees | Total fees of all executed orders of the trade (open + close) |
| P&L | Profit or loss, including the fees, in the pair's currency |
| Open time | When the position was opened (UTC) |
| Close time | When the position was closed (UTC) |
| Entry reason | What triggered the entry, as described by the strategy, e.g. "EMA 9 crossed above EMA 21" |
| Exit reason | What triggered the exit: the strategy's own description of its exit signal, Stop Loss, Take Profit, or End of backtest |
| Account size | The run's account size in the pair's currency, the same on every row of the run. Used for return % and drawdown % |

Hold time is calculated in the template from the open and close times.

- **Signals carry their reason.** A strategy's signal is more than "enter" or "exit": it also includes a description of why it fired, which becomes the Entry reason or Exit reason. Stop loss and take profit exits are detected by the engine, which writes those reasons itself.
- **Positions still open at the end date** are closed automatically when the backtest ends, at the **close price of the last candle**, with "End of backtest" as the Exit reason. They are written to the sheet like any other trade, but **don't count toward the total P&L**. The template's totals leave out rows with that Exit reason.

- The template's formulas operate on the shared data sheet and produce the aggregations and graphs automatically. The Backtester writes the trades and nothing else; all analysis lives in the template.
- Writing to the workbook must be thread-safe: strategies run in parallel and may finish at the same time, and they all write to the same sheet.

### Template
- **Sheets:**
  - **Read me:** the data contract and the limits.
  - **Summary:** one row per run (strategy × pair × interval), plus a net P&L chart. It shows trades, win rate, net P&L, return %, profit factor, fees, average and largest win/loss, payoff ratio, expectancy, the long/short split, average hold time, max drawdown (amount and %), and positions still open at the end.
  - **Exit reasons:** per run, the count and P&L of Stop loss, Take profit, signal and End of backtest exits.
  - **Trades:** the data sheet.
  - **Calc:** a hidden helper sheet.
- **Data contract:** the sheet is `Trades`, with headers in row 1 and trades from row 2, in the column order of the table above.
  - Open and close times are Excel date-times in UTC.
  - Position is exactly `Long` or `Short`.
  - The engine's exit reasons are exactly `Stop Loss`, `Take Profit` and `End of backtest`. The template's formulas compare them without regard to case.
  - The writer finds the next free row by column A. The `Trades` sheet has no formulas.
- **Limits:** 50 runs and 50,000 trades per backtest. It needs Excel 2019 or Microsoft 365, because it uses `MAXIFS` and `MINIFS`.
- **Runs aren't added together,** because they can be in different currencies.

## Fills, fees and slippage
- **Signal fills:** entries and exits triggered by a strategy's signal are filled at the **next candle's open**. A signal produced on a candle's close is executed at the open of the following candle, so a trade never uses a price that wasn't known when the decision was made.
- **Stop loss and take profit fills:** they fill **at their own price** (the stop price or the take profit price) as soon as a candle's low or high reaches it:
  - Long: the stop loss fills when the candle's low reaches the stop; the take profit when the candle's high reaches the target.
  - Short: the stop loss fills when the candle's high reaches the stop; the take profit when the candle's low reaches the target.
- **Entries past the stop are skipped:** if the next candle's open is already at or past the entry's stop loss (below it for a long, above it for a short), the entry isn't taken.
- **Position size:** the risk amount (current balance × risk per trade) divided by the distance between the fill price and the stop loss. It's capped so the position's value plus the opening fee never exceeds the current balance. The current balance is the initial balance plus the P&L of the run's closed trades.
- **Fees:** the fee is passed to the generic P&L calculator (SharedKernel) when it's created. It comes from the market context, which is 0.00035 (0.035%) for Kraken.
- **Slippage:** ignored.

## Data
- Candles come from the imported Kraken OHLCVT data (`kraken.ohlcvt`). Trade (time & sales) data is not used.
- **Candles are streamed, never fully loaded.** They're read in time order as an `IAsyncEnumerable` backed by an `NpgsqlDataReader`, so memory stays flat however long the period is. The `UNIQUE (asset_pair, interval_minutes, timestamp)` index supports this ordered range read.
- **Each run** (strategy × pair) holds one database connection while it streams. The default pool of 100 connections is enough for now.
- **Timeouts:**
  - Connection Lifetime is only checked when a connection goes back to the pool, so it doesn't cut off a running stream.
  - Command Timeout (30 s) applies to each wait for data from the server. Sitting on a debugger breakpoint is the only realistic way to exceed it.
- **A database error mid-stream** propagates as an exception.

## Open questions
- **Both levels in one candle (deferred):** if a single candle's range reaches both the stop loss and the take profit, the candle doesn't say which came first. Not decided yet. Options: count the stop loss (conservative), or look at smaller-interval candles to decide.
- **Warm-up for per-day values:** indicator warm-up is decided (see Strategies), but per-day values such as the previous day's high need a full day before the start date, and nothing guarantees one yet.
- **Day boundary:** crypto trades 24/7, so a "day" needs a definition. Not decided yet whether it's midnight UTC or a cut-off each strategy chooses. A new day should be detected by comparing candle dates, not by counting candles, because Kraken skips minutes with no trades.
