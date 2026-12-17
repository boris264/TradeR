CREATE TYPE public.position_direction AS ENUM ('long', 'short');

CREATE TABLE public.backtests
(
	id UUID PRIMARY KEY NOT NULL DEFAULT gen_random_uuid(),
	instrument VARCHAR(32) NOT NULL,
	strategy_name VARCHAR(200) NOT NULL,
	interval_minutes INT NOT NULL,
	"from" TIMESTAMP NOT NULL,
	"to" TIMESTAMP NOT NULL,
	initial_balance DOUBLE PRECISION NOT NULL,
	risk_size DOUBLE PRECISION NOT NULL,
	user_id UUID NULL
);

CREATE TABLE public.backtests_trades
(
	id BIGINT NOT NULL GENERATED ALWAYS AS IDENTITY,
	backtest_id UUID NOT NULL REFERENCES public.backtests(id),
	direction position_direction NOT NULL,
	amount DOUBLE PRECISION NOT NULL,
	bought_amount DOUBLE PRECISION NOT NULL,
	currency VARCHAR(50) NULL,
	open_price DOUBLE PRECISION NOT NULL,
	close_price DOUBLE PRECISION NOT NULL,
	total_fees DOUBLE PRECISION NOT NULL,
	profit_and_loss DOUBLE PRECISION NOT NULL,
	open_time TIMESTAMP NOT NULL,
	close_time TIMESTAMP NOT NULL,
	entry_reason VARCHAR(200) NOT NULL,
	exit_reason VARCHAR(200) NOT NULL
);

CREATE UNIQUE INDEX backtests_trades_backtest_id ON public.backtests_trades (backtest_id);