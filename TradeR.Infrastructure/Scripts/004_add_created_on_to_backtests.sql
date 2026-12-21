ALTER TABLE public.backtests
	ADD COLUMN created_on TIMESTAMP NOT NULL DEFAULT (now() AT TIME ZONE 'UTC');

CREATE INDEX backtests_created_on ON public.backtests (created_on DESC, id);
