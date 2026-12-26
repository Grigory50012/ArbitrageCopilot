import { useQuery } from "@tanstack/react-query";
import { useNow } from "../../shared/hooks/useNow";
import { getExchangeStatuses } from "./api/getExchangeStatuses";
import { exchangeState, exchangeStatusLabel } from "./exchangeStatusModel";

const REFRESH_MS = 5_000;

/** Signal icon, red while an exchange is not responding; hover or focus lists the exchanges with a green or red dot. */
export function ExchangeStatusButton() {
  const now = useNow(1_000);
  const { data, isError } = useQuery({
    queryKey: ["exchange-status"],
    queryFn: ({ signal }) => getExchangeStatuses(signal),
    refetchInterval: REFRESH_MS,
    staleTime: REFRESH_MS,
  });
  // Without an answer from our own server the state of the exchanges is unknown, whatever it was before.
  const statuses = data && !isError ? data : [];
  const outage = statuses.some(({ responding }) => !responding);
  return (
    <div className="group relative">
      <button type="button" className="icon-button" aria-label={exchangeStatusLabel(statuses)}
        aria-describedby="exchange-status" style={outage ? { color: "var(--tg-negative)" } : undefined}>
        <svg aria-hidden="true" className="size-3.5" viewBox="0 0 14 14" fill="currentColor">
          <rect x="1" y="9" width="3" height="4" rx="1" />
          <rect x="5.5" y="5" width="3" height="8" rx="1" />
          <rect x="10" y="1" width="3" height="12" rx="1" />
        </svg>
      </button>
      <div id="exchange-status" role="tooltip"
        className="pointer-events-none absolute top-full right-0 z-[60] w-max max-w-64 pt-1 opacity-0 transition-opacity group-hover:opacity-100 group-focus-within:opacity-100">
        <div className="space-y-1.5 rounded-xl border border-[var(--tg-border)] bg-[var(--tg-bg-secondary)] p-3 panel-text leading-snug text-[var(--tg-text)] shadow-lg">
          {statuses.length === 0 && <p className="text-[var(--tg-text-secondary)]">Состояние бирж неизвестно</p>}
          {statuses.map((status) => {
            const { color, state, problem } = exchangeState(status, now);
            return (
              <div key={status.exchange} className="flex gap-2">
                <span aria-hidden="true" className="mt-1 size-2 shrink-0 rounded-full" style={{ backgroundColor: color }} />
                <div>
                  {status.exchange}<span className="sr-only">: {state}</span>
                  {problem && <p className="tabular-nums text-[var(--tg-text-secondary)]">{problem}</p>}
                </div>
              </div>
            );
          })}
        </div>
      </div>
    </div>
  );
}
