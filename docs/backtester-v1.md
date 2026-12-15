# Backtester v1 — Definition of Done

---

## 1. What v1 is

**One sentence:** A backtester that replays Kraken candle history through pluggable strategies, stores every trade, and shows the results in a web frontend, with Excel output from the console app.

**Who it's for / what question it answers:** Me. Does a strategy idea beat buy-and-hold on the same pair and period, after fees, before I risk real money on it?

## 2. Out of scope for v1

- Limit orders and trailing stop orders
- Live or paper trading (the Kraken REST client stays unused)
- Slippage, funding payments and leverage
- Multi-currency (quote currency conversion) and portfolios (several pairs sharing one balance)
- Parameter optimisation and walk-forward testing
- Finer fills: resolving a candle that hits both stop and target with smaller intervals or trade data
- Multi-timeframe strategies

---

## 3. Feature checklist

| # | Feature | Done means... | Test(s) that prove it | ✅ |
|---|---------|---------------|------------------------|----|
| F1 | Data loading (source: Kraken OHLCVT CSVs imported into PostgreSQL) | Candles for a pair, interval and period stream in time order, with the strategy's preload candles in front | None yet | ☐ |
| F2 | Engine loop | Signals fill at the next candle's open; preload candles feed the strategy but never trade; an open position closes at the last candle's close | `HistoricalDataEngineTests` | ✅ |
| F3 | Order types (list: market at the next open, stop loss, take profit) | Stop loss and take profit fill at their own price when the candle's low or high reaches it, including on the entry candle | `HistoricalDataEngineTests` | ✅ |
| F4 | Fees | One fraction (`Backtester:Fee`, now 0.035%) charged on every order's value, on open and close | `PnLCalculatorTests`, `HistoricalDataEngineTests` | ✅ |
| F5 | Config + validation | The fee is checked at startup; every `backtests.json` entry is checked (strategy exists, pair exists, period inside the stored candles) before anything runs | None yet | ☐ |
| F6 | Indicators (N = 10: SMA, EMA, RSI, VWAP built; MACD, Bollinger Bands, Donchian channel, ATR, standard deviation (for the z-score), rate of change (for time-series momentum) to build) | Warm-up returns `null`, known series give known values, no `NaN` | `SimpleMovingAverageTests`, `ExponentialMovingAverageTests`, `RelativeStrengthIndexTests`, `VolumeWeightedAveragePriceTests`; none yet for the 6 new ones | ☐ |
| F7 | Strategies (N = 11, listed in the table below) | Each strategy has tests for its entry, exit, stop loss and take profit rules | See the table below | ☐ |
| F8 | ATR stops/filter (a reusable component, not a strategy) | Any strategy can place its stop at N × ATR and/or skip entries when ATR is above or below a threshold | None yet | ☐ |
| F9 | Benchmark (buy-and-hold) | The Buy and hold strategy exists, and each run's equity chart shows buy-and-hold on the same pair and period | None yet | ☐ |
| F10 | Output / ITradeWriter | The console app writes the Excel workbook; the web API registers an `ITradeWriter` that saves to the database. Same trades either way | None yet | ☐ |
| F11 | Metrics reported (list: trades, win rate, net P&L, return %, profit factor, fees, average and largest win/loss, payoff ratio, expectancy, long/short split, average hold time, max drawdown) | The same numbers appear in the Excel template and in the frontend for the same run | None yet | ☐ |
| F12 | Results in the database | Every run is stored with its settings (pair, interval, period, strategy, balance, risk, fee) and its trades | ____ | ☐ |
| F13 | Web API | Endpoints to start a backtest, list runs, and get one run's metrics and trades | ____ | ☐ |
| F14 | Blazor frontend | A runs list with metrics, a trades table for one run, and a form that starts a backtest | ____ | ☐ |
| F15 | Charts (Chart.js through JS interop) | For one run: equity vs buy-and-hold, drawdown, and P&L per trade (green/red bars) | ____ | ☐ |
| F16 | Async-run decision | The largest realistic batch has been timed and compared with the limit (____ s). A queue is added only if it's over the limit | The measurement, written down | ☐ |

### F7 — strategies required for v1

| Strategy | Status | Test(s) | ✅ |
|----------|--------|---------|----|
| 50/200 EMA cross | Built | None yet | ☐ |
| Donchian breakout | To build | — | ☐ |
| MACD | To build | — | ☐ |
| Bollinger reversion | To build | — | ☐ |
| RSI(2) (Connors) | To build (uses the existing RSI) | — | ☐ |
| Z-score reversion | To build | — | ☐ |
| Time-series momentum | To build | — | ☐ |
| Opening-range breakout (UTC) | To build | — | ☐ |
| 200 EMA Following | Built | None yet | ☐ |
| 9 EMA + VWAP Cross with RSI confirmation | Built | `EmaVwapCrossAndRsiConfirmationTests` | ✅ |
| Triple RSI | Built | None yet | ☐ |

---

## 4. Correctness

- Hand-checked cases (which, how many):
  - `PnLCalculatorTests`: expected values worked out by hand with a 1% fee.
  - RSI: checked against a published calculation sheet (LiteFinance).
  - Engine: position size and the balance cap, worked out by hand in `HistoricalDataEngineTests`.
- Matches TradingView for: the 200 EMA, with 1,200 preload candles. Tolerance accepted: ____. Gap explained? Yes: with only 200 preload candles the EMA starts from its seed (the simple average) right before the period, while TradingView has run it over thousands of candles. The gap (1891 vs 1886) closed once the seed had about 1,000 candles to fade.
- Indicator edge cases tested (warm-up, flat prices, divide-by-zero, ____):
  - warm-up returns `null` (SMA, EMA, RSI);
  - a constant series stays constant (EMA);
  - only gains or only losses give RSI 100 or 0, never `NaN`;
  - VWAP restarts at session, week, month and year boundaries, and ignores candles outside the session.
- Test count / what's still untested: 144 tests, all passing. Untested: data loading (F1), config validation (F5), the 6 new indicators (F6), 10 of the 11 strategies (F7), the ATR component (F8), the benchmark (F9), both trade writers (F10), the metrics (F11), and VWAP with zero volume, where the code divides 0 by 0.

---

## 5. Decisions that must be made before v1

For each: **Decision** / **Alternatives I considered** / **Why this one** / **What it costs me**

1. Stop + target hit in the same candle → **Decision:** the stop loss wins. **Alternatives:** the take profit wins, or look at smaller-interval candles to see which came first. **Why:** a candle doesn't say which came first, and assuming the worst keeps results from looking better than they are. **Cost:** some real winners are counted as losers.
2. Position still open on the last candle → **Decision:** close it at the last candle's close with the exit reason "End of backtest". The template leaves those rows out of the totals. **Alternatives:** drop it, or count it like any other trade. **Why:** the trade stays visible without an exit the strategy never chose. **Cost:** the totals ignore whatever that position made or lost.
3. Missing candles mid-range → **Decision:** no special handling; the engine processes the candles that exist. **Alternatives:** fill gaps with flat candles, or stop the run. **Why:** Kraken skips intervals with no trades, so a gap means nothing happened. **Cost:** the preload is a time window, so gaps mean fewer warm-up candles than requested.
4. Indicator returns NaN / infinity → SMA, EMA and RSI never return `NaN` (tested). VWAP over zero volume divides 0 by 0 → decide: ____
5. Output file already open, or run N of M fails → **Decision:** a run that throws is logged and the others continue; only real cancellation stops everything. A failed save is logged. **Alternatives:** stop the whole batch. **Why:** one bad configuration shouldn't throw away the other runs. **Cost:** a failure is easy to miss in the log.
6. Overwrite vs append; telling runs apart → **Decision:** each batch writes a new workbook, `Backtest-HH_mm_dd-MM-yyyy.xlsx`, and never overwrites. In the database, every run gets its own id and stored settings. **Cost:** two batches started in the same minute get the same file name.
7. Slippage and funding: in v1 or out? → **Out.** Fills are exact, and funding isn't simulated, even though the fee is Kraken's perpetual futures fee. **Cost:** results look better than live trading would, most on short intervals with many trades.
8. Queue or run inside the HTTP request → **Decision:** measure first. Time the largest realistic batch; if it finishes within ____ s, run it inside the request, otherwise start it from a queue message. **Why:** backtests already run fast, so a queue may be complexity for nothing.
9. Frontend stack → **Decision:** Blazor WebAssembly (standalone), calling the web API over HTTP. **Alternatives:** Blazor Server, Angular, React. **Why:** a contrast with the Angular project; the API contracts are shared C# types; and the web API stays the real boundary, the same shape as an Angular app. **Cost:** a smaller ecosystem than JS, especially for charts.
10. Charts → **Decision:** Chart.js through JS interop. **Alternatives:** a native Blazor chart library (ApexCharts, MudBlazor), or a JS framework for the whole frontend. **Why:** Chart.js covers line, area and bar charts, the rest of the frontend stays C#, and it's practice with JS interop. **Cost:** a small JS module to maintain, and a date adapter (e.g. `chartjs-adapter-date-fns`) for the time axis. The equity series has one point per closed trade, and buy-and-hold is sampled once a day, so the charts stay small.
