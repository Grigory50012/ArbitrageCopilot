import type { components } from "../../types/generated/api";
import { formatAge } from "./arbitrageTableModel";

export type ExchangeStatus = components["schemas"]["ExchangeStatusDto"];

const REASONS: Record<string, string> = {
  "Exchange.GeoRestricted": "доступ заблокирован для региона, проверьте VPN",
  "Exchange.AccessDenied": "биржа запретила доступ",
  "Exchange.Authentication": "биржа запретила доступ",
  "Exchange.RateLimited": "превышен лимит запросов",
  "Exchange.Timeout": "биржа не успевает ответить",
  "Exchange.Network": "нет соединения с биржей",
  "Exchange.UpstreamUnavailable": "ошибка на стороне биржи",
  "Exchange.InvalidResponse": "биржа прислала непонятный ответ",
  "Exchange.InvalidRequest": "биржа отклонила запрос",
  "Exchange.NoRates": "биржа ответила без котировок",
};

/** A line of the exchange list: the colour of its dot, its meaning in words and, only for a problem, the details. */
export function exchangeState({ responding, errorCode, lastSuccessOnUtc }: ExchangeStatus, now: number) {
  if (responding) {
    return lastSuccessOnUtc
      ? { color: "var(--tg-positive)", state: "работает", problem: null }
      : { color: "var(--tg-text-tertiary)", state: "ждём первые данные", problem: null };
  }
  const reason = errorCode ? REASONS[errorCode] ?? "неизвестная ошибка" : "нет ответа на запрос";
  const age = lastSuccessOnUtc
    ? `нет данных ${formatAge(Math.max(0, now - Date.parse(lastSuccessOnUtc)))}` : "данных ещё не было";
  return { color: "var(--tg-negative)", state: "не отвечает", problem: `${reason} · ${age}` };
}

/** Name of the button for screen readers: the outage is told without opening the list. */
export function exchangeStatusLabel(statuses: readonly ExchangeStatus[]) {
  const down = statuses.filter(({ responding }) => !responding).map(({ exchange }) => exchange);
  return down.length ? `Состояние бирж, не отвечают: ${down.join(", ")}` : "Состояние бирж";
}
