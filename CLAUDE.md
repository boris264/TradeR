# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

All projects target .NET 10 (`net10.0`); the solution file is `TradeR.slnx`.

```bash
dotnet build TradeR.slnx
dotnet test TradeR.Tests
dotnet test TradeR.Tests --filter "FullyQualifiedName~SimpleMovingAverageTests"                              # one fixture
dotnet test TradeR.Tests --filter "FullyQualifiedName~SimpleMovingAverageTests.Add_WindowJustFilled_ReturnsAverage"  # one test
```

Importer (bulk-loads Kraken CSV dumps into PostgreSQL):

```bash
dotnet user-secrets set ConnectionStrings:KrakenMarketData "Host=...;Database=...;Username=...;Password=..." --project Importer
dotnet run --project Importer -c Release -- ohlcvt "<folder with CSVs>" [--parallel N]
dotnet run --project Importer -c Release -- trades "<folder with CSVs>" [--parallel N]
```

Backtester (runs the backtests listed in `Backtester/backtests.json`, or opens an interactive menu when that list is empty; writes an Excel workbook):

```bash
dotnet user-secrets set ConnectionStrings:KrakenMarketData "Host=...;Database=...;Username=...;Password=..." --project Backtester
dotnet build Backtester -c Release
cd Backtester/bin/Release/net10.0 && dotnet Backtester.dll
```

Run it from its output folder: `TradeWriter` opens `Templates/BacktestTemplate.xlsx` and saves the workbook relative to the current folder, so `dotnet run` from the repository root can't save results.

API and Blazor app (run both, with the `https` profiles, because the app calls the API at `https://localhost:7257`):

```bash
dotnet user-secrets set ConnectionStrings:KrakenMarketData "Host=...;Database=...;Username=...;Password=..." --project TradeR.Api
dotnet run --project TradeR.Api --launch-profile https
dotnet run --project TradeR.UI --launch-profile https
```

The database schema is four hand-written scripts in `TradeR.Infrastructure/Scripts/`, run manually against PostgreSQL. There is no migration tool.
- `001_initial_kraken_market_data_db_structure.sql` creates the schema and tables.
- `002_add_asset_pairs_time_range_materialized_view.sql` creates the `kraken.asset_pairs_time_range` materialized view. Run it after importing, and run `REFRESH MATERIALIZED VIEW kraken.asset_pairs_time_range;` after every later import. Nothing refreshes it automatically.
- `003_add_backtesting_related_tables.sql` creates the tables for saved backtests and their trades.
- `004_add_created_on_to_backtests.sql` adds `backtests.created_on`, which the database sets when a backtest is saved. Backtests saved before the script get the time it ran.

## Architecture

Projects and dependencies (arrows point to what is referenced):

- **TradeR.SharedKernel**: no dependencies. Contains the platform-independent building blocks:
  - `Results/`: `Result`, `Result<T>`, `Error`.
  - `Indicators/`: `IndicatorErrors`, and the indicators grouped by what they measure, each folder with its own namespace (e.g. `TradeR.SharedKernel.Indicators.Trend`).
    - `Trend/`: SMA, EMA.
    - `Momentum/`: RSI, rate of change, MACD.
    - `Volatility/`: ATR, Bollinger Bands, Donchian channels.
    - `Volume/`: VWAP.
  - `Models/`: `RiskReward`, and the indicators' result types `Macd`, `BollingerBand` and `DonchianChannel`.
  - `DataStructures/`: `RingBuffer<T>`, used by the window-based indicators.
  - `Common/PnLCalculator`: a generic P&L calculator, not tied to any exchange. The fee is passed to its constructor. A partial close pays only its share of the opening fee. Invalid input throws.
  - `Enums/`: `PositionDirection` (`Long`, `Short`) and `AnchorPoint` (`Session`, `Week`, `Month`, used by VWAP).
  - `Extensions/`: `ArgumentException.ThrowIfNotUtc`.
  - `Pagination/PagedList<T>`: one page of a list, with its page number, page size, total count and total pages.
- **TradeR.Services** → SharedKernel, plus `Microsoft.Extensions.Logging` for the strategies' loggers. The application core:
  - the models: `OhlcvtCandle`, `MarketInterval` (its values are minutes), `Order`, `Position`, `EntrySignal`/`ExitSignal` (`Reason` is `required`);
  - the strategies:
    - `IStrategy`, and the abstract `Strategy` base class, which keeps the `state` field that `ChangeState` sets;
    - `StrategyState`: `Idle`, `LongPositionOpened`, `ShortPositionOpened`;
    - `MockStrategy`, a minimal one for tests, and `TwoHundredEmaFollowingStrategy`, a 200 EMA pullback strategy that preloads 1,200 candles;
  - `IMarketDataLoader`/`MarketDataLoader`, which validates the request and puts the preload candles in front of the stream;
  - `ICandleReader`, the candle source that Infrastructure implements;
  - `Backtesting/`:
    - `IBacktestRunner<T>`, the only public way to run backtests, and the internal simulation engine behind it. `T` is the market context, which holds the fee;
    - `IBacktestsService`, which reads saved backtests (`BacktestInformation`);
  - `IBacktestsRepository`, which saves and reads backtests (`Backtest`). Infrastructure implements it;
  - `Validators/BacktestRequestsValidator` (internal), which the runner calls before every batch;
  - `IAssetPairsRepository` and `IStrategiesRepository`, the lookups the validator needs. Infrastructure implements them;
  - `Errors/`: `ServiceError`, an `Error` with an `ErrorType` (`Failure`, `Validation`, `NotFound`, `Cancelled`), and the `BacktestErrors` factories;
  - `services.AddBacktesting()`, which registers the runner, the backtests service, the validator, the market data loader and the strategies.
- **TradeR.Infrastructure** → Services, SharedKernel. **Everything that talks to the outside world goes here** (HTTP APIs, database, Excel). Today it holds:
  - the Kraken REST client (`IKrakenRESTApiClient`, `GET /0/public/OHLC` only), which no app uses yet;
  - its DI registration, `services.AddKrakenRESTApi(configuration)`, which sets up a named `HttpClient` (`KrakenRESTApiClient.HttpClientName`) with `AddStandardResilienceHandler()` and an optional `Kraken:BaseUrl` setting;
  - `services.AddInfrastructureServices(configuration)`, which registers the data source, the repositories, the candle reader and the trade writer. It throws if the `KrakenMarketData` connection string is missing;
  - `KrakenOhlcvtRepository` (Dapper) and `KrakenCandleReader`, which maps its rows to `OhlcvtCandle`;
  - `Models/Dtos/`: `KrakenAssetPairInterval` (the repository's input when it looks up time ranges) and `KrakenAssetPairTimeRange` (its output);
  - `TradeWriter` (ClosedXML) and `Templates/BacktestTemplate.xlsx`;
  - the SQL scripts.
- **Importer** (console) → Infrastructure, Services. Loads Kraken's historical CSV dumps.
- **Backtester** (console) → Infrastructure, Services. The menu, reading `backtests.json`, and saving the workbook. See the Backtester section below.
- **TradeR.Api** (web API) → Infrastructure, Services.
  - The origins allowed to call it from a browser are in `Cors:AllowedOrigins`, which is only set in `appsettings.Development.json`.
  - `POST /api/kraken-backtests` runs one backtest, saves it with its trades and returns its id.
  - `GET /api/backtests?page=1&pageSize=50` returns one page of saved backtests, newest first, as a `PagedList<BacktestSummary>` (id, pair, strategy, interval, creation time). It returns 400 for an invalid page or page size.
  - `GET /api/backtests/{id}` returns a saved backtest's pair, strategy, interval, period, number of trades, initial balance and creation time, or 404.
  - `GET /api/backtests/{id}/metrics` returns a saved backtest's metrics (win rate, P&L, profit factor, max drawdown and so on), or 404 when it doesn't exist or has no trades to count. Trades closed at the end of the backtest don't count.
  - `GET /api/backtests/{id}/trades?page=1&pageSize=50` returns one page of a saved backtest's trades, ordered by close time, as a `PagedList<Trade>`. The page size is at most 100. It returns 400 for an invalid page or page size, and 404 when the backtest doesn't exist.
- **TradeR.UI** (Blazor WebAssembly) → no other project. **Never add a project reference to it**, not even SharedKernel, because everything it references is downloaded to the user's browser.
  - `Models/` has its own copies of the API's request and response models. When you change one in the API, change the copy too: a mismatch doesn't fail the build.
  - Pages call the API through `IBacktestsApiClient` (`Api/`), a typed `HttpClient` registered by `services.AddApiClients(configuration)`. It returns `ApiResult<T>`, with the API's own error when there is one, or one from `ApiErrors`.
  - The API's address is `Api:BaseUrl` in `wwwroot/appsettings.json`. That file is public, so it must not hold secrets.
- **Layering rule:**
  - Services is the application core. It owns the models and the interfaces it consumes, e.g. `ICandleReader`.
  - Infrastructure implements those interfaces, so the references run Infrastructure → Services → SharedKernel. Services never references Infrastructure.
  - An interface lives with the code that consumes it. Exchange-specific clients such as `IKrakenRESTApiClient` stay in Infrastructure.
- **TradeR.Tests** (NUnit): one test project for the whole solution, with folders mirroring the area under test (e.g. `SharedKernel/Indicators/`, `Backtester/Engine/`). Test doubles are hand-written fakes; there is no mocking library. The internal types in Services and the Backtester are exposed to it with `InternalsVisibleTo`.
- The `Screener/` folder is untracked and only contains leftover `bin`/`obj`. That project was removed.

### Conventions that span the codebase
- **Implicit usings are disabled everywhere except TradeR.Api and TradeR.UI.** In the other projects, every file needs explicit `using`s. The style is block-scoped namespaces. Both `var` and explicit types are fine; match the file you are editing.
- **Result pattern instead of exceptions for expected failures.**
  - Methods return `Result`/`Result<T>`. Errors are `Error(Code, Message)`, built by static factory classes (`KrakenErrors`, `IndicatorErrors`) with codes prefixed by area (`Kraken.EQuery`, `Indicators.NotEnoughData`).
  - `Result<T>` converts implicitly from `T` and from `Error`, so methods can `return value;` or `return SomeErrors.X();`.
  - Exceptions stay for programmer errors (e.g. `ArgumentException` on an empty pair) and for cancellation from the caller's token, which is rethrown, not converted.
- **Data access uses Dapper + Npgsql. No EF Core.** Bulk loads use Npgsql binary `COPY`.
- **Prices and volumes are `double` everywhere**, matching the `DOUBLE PRECISION` columns.

### Indicators (`TradeR.SharedKernel/Indicators`)
- They're grouped into `Trend/`, `Momentum/`, `Volatility/` and `Volume/`, with matching namespaces. A new indicator goes in the folder for what it measures, and its tests go in the same category folder under `TradeR.Tests/SharedKernel/Indicators/`.
- They take raw `double` values, never platform models like `ApiKrakenOhlcCandle`, so they work with any data source.
- Values must only depend on inputs up to their own index, to avoid look-ahead bias in backtests.

**SMA and EMA:**
- Each is a class with two ways to use it, which must give identical results (a test checks this):
  - `Create(period)`, then `Add(value)`, for candle-by-candle use in a backtest loop or live trading.
  - The static `Calculate(ReadOnlySpan<double>, period)` for a whole series.
- Output is `double?`, with `null` during warm-up (the first `period - 1` values). It's never `NaN`. Batch output has the same length as the input, so index `i` always matches candle `i`.

**VWAP (`VolumeWeightedAveragePrice`):**
- It's streaming only: `Create(sessionOpen, sessionClose, anchorPoint)`, then `Add(close, high, low, volume, date)`. There's no batch `Calculate` yet.
- `Add` returns `double`, not `double?`, and `Vwap` holds the latest value.
- It uses the typical price, (high + low + close) / 3, weighted by volume.
- It only counts candles whose time of day is in the session range, open inclusive and close exclusive. `TimeOnly.MinValue`–`TimeOnly.MaxValue` means all day. A candle outside the range leaves the value unchanged.
- It restarts at each new `AnchorPoint` period (session, week or month).

### Database (PostgreSQL, schema `kraken`)
- `asset_pairs (name PK)`.
- `order_types` and `trade_types`: seeded lookups (1 = market/limit, 1 = buy/2 = sell).
- `ohlcvt`: identity `id` PK plus `UNIQUE (asset_pair, interval_minutes, timestamp)`.
- `time_and_sales`: `PK (asset_pair, trade_id)`.
- `asset_pairs_time_range`: a materialized view (script 002) with one row per `(asset_pair, interval_minutes)` and its `oldest_time` and `newest_time`. `BacktestRequestsValidator` checks every backtest against it, and the menu reads its dates. It's only as current as its last `REFRESH`.
- Timestamps are Unix seconds: `BIGINT` for candles, `DOUBLE PRECISION` for trades (they have fractional seconds).
- The full OHLCVT import is about 100 GB. **Trades are deliberately not imported** (an estimated ~300 GB), so the Backtester is designed around OHLCVT candles only.

### Importer pipeline
1. **Discover files** in the folder (`Files/ImportFileDiscovery`). For OHLCVT, `<PAIR>_<INTERVAL>.csv` gives the pair and interval, and `<PAIR>_Daily_OHLC.csv` means interval 1440. For trades, `<PAIR>.csv` gives the pair.
2. **Parse** each file one line at a time (`Parsing/`). The CSVs have no header and may use scientific notation.
3. **Write** each file in one transaction (`Data/StagedCopy`): binary `COPY` into a temp staging table, then `INSERT ... SELECT ... ON CONFLICT DO NOTHING`. That makes re-runs and overlapping quarterly dumps safe; a direct `COPY` would abort on the first duplicate.
4. **Run in parallel** over files (`Importing/FileImportRunner`). A file that fails is logged and the rest continue.

The command-line parser accepts option flags anywhere and rebuilds unquoted folder paths that contain spaces.

### Backtester
The design is in `docs/backtester.md`, which covers more than what's built. Not built yet: more strategies beyond the basic 200 EMA one, quote currencies (the Currency column stays empty and nothing is converted).

- **Flow:**
  1. `Program` resolves `ConsoleWorker` and calls `StartAsync`.
  2. When `Backtests:Configurations` (from `backtests.json`) has entries, `ConsoleWorker` turns them into `StartBacktestRequest`s, with `From`/`To` marked as UTC. When the list is empty, it prompts `BacktestingMenu` instead.
  3. `HistoricalDataBacktester` passes all the requests to `IBacktestRunner<KrakenMarketContext>.RunAsync(requests, token)`.
  4. The runner validates the whole batch, then runs each request in parallel, in its own DI scope, with its own `SimulationEngine` and strategy instance. It returns one `BacktestResult` per request, in request order.
  5. `HistoricalDataBacktester` logs the runs that failed and saves all trades to one workbook. The runner itself never saves anything.
- **Validation** lives in Services (`BacktestRequestsValidator`), so no project can run a backtest without it. **One invalid request rejects the whole batch.** It checks:
  - the values: names filled in, a known interval, UTC dates, `From` before `To`, risk above 0 and at most 1, a positive balance;
  - the strategy name exists, and the pair is in `kraken.asset_pairs`;
  - `From`/`To` are within the range in `kraken.asset_pairs_time_range` for that pair and interval, in whole UTC days: from the oldest candle's day to the end of the newest candle's day.
- **`backtests.json`** is copied to the output folder on every build (`Always`), so edit the one in `Backtester/`.
- **A run that fails or throws fails only its own `BacktestResult`, and the others continue.** Only real cancellation ends everything, with an `ErrorType.Cancelled` error.
- **Strategies** are matched by `Name`, so it must be unique. To add one, derive from `Strategy` and register it in `AddBacktesting` (`TradeR.Services/DependencyInjection/ServiceCollectionExtensions.cs`) with `AddScoped<IStrategy, ...>()`. Keep it scoped: strategies are stateful and must not be shared between runs.
- **Preload:** `MarketDataLoader` streams the candles from `From − interval × CandlesToPreload` up to `From` ahead of the period. It's a time window, not a candle count, so intervals Kraken skipped (no trades) mean fewer candles.
- **Engine rules** (mostly covered by `SimulationEngineTests`):
  - Candles before `From` only feed the strategy. No trades are taken on them.
  - After opening a position, the engine calls `strategy.ChangeState` with `LongPositionOpened` or `ShortPositionOpened`. After a signal exit, stop loss or take profit, it calls it with `Idle`.
  - Entry and exit signals fill at the next candle's open. An entry while a position is open, or an exit while flat, is ignored.
  - Stop loss and take profit fill at their own price when the candle's low or high reaches it, including on the entry candle. If one candle reaches both, the stop loss is used (not tested; an open question in the design doc).
  - An entry is skipped when its fill price is already at or past the stop, or (not tested) when the balance is zero or less.
  - Size = current balance × risk ÷ distance to the stop, capped so the value plus the opening fee fits in the current balance. The current balance includes realized P&L.
  - A position still open at the end closes at the last candle's close, at that candle's timestamp.
  - The engine writes the exit reasons `Stop Loss`, `Take Profit` and `End of backtest`.
  - `Trade` holds only the trade itself. `ToTradeRow` fills the Excel row's asset pair, interval, strategy and account size from the run's `StartBacktestRequest`, so `TradeRow.AccountSize` is the initial balance on every row.
- **`TradeRow` property order is the Excel column order**, because `TradeWriter` inserts the rows by reflection. Changing it means changing the template's `Trades` sheet and the table in `docs/backtester.md` too.
- **Edit the template in Excel**, not with openpyxl, which drops the Summary chart. ClosedXML keeps it when saving.
- **Fee:** a fraction charged on every order's value. It comes from the market context (`KrakenMarketContext.Fee`, 0.00035), not from a setting.
- **Settings order:** `appsettings.json` (copied to the output folder), then environment variables, then user secrets, then `backtests.json` (optional), which is added last and wins.
- **Dates are UTC.** `EngineConfiguration`, `MarketDataLoadRequest` and the candle reader reject any other `DateTimeKind`. The period is `From` inclusive, `To` exclusive. The date columns in `public.backtests` and `public.backtests_trades` are `TIMESTAMP` without a time zone and hold UTC, so inserts use `AT TIME ZONE 'UTC'` and reads mark the dates as UTC. `created_on` defaults to `now() AT TIME ZONE 'UTC'`, so the insert doesn't set it.

### Kraken REST API quirks
These were confirmed against the live API:
- **Candle format:** each OHLC row is `[time, "open", "high", "low", "close", "vwap", "volume", count]`, with prices as strings. Inside `result`, the pair key varies per request, next to a fixed `last` key. `KrakenOhlcResultConverter` handles this with System.Text.Json, and `KrakenResponse<T>` is the shared `{error, result}` envelope.
- **Only recent data:** it returns at most 720 closed candles **plus the current, still-changing candle as the last entry**. `since` can't reach older data, and passing `last` as `since` returns that candle again.
- **Asset version:** the parameter is `assetVersion` (camelCase); `asset_version` is silently ignored. The client defaults to `ApiKrakenAssetVersion.Version1`, which returns display names like `BTC/USD`. `Legacy` omits the parameter and returns internal names like `XXBTZUSD`. The candle data is identical either way.
- **Errors:** Kraken returns errors as HTTP 200 with `error: ["EQuery:Unknown asset pair"]`. Only `E…` entries fail the call; `W…` entries are warnings.
