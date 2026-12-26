import assert from "node:assert/strict";
import test from "node:test";
import { exchangeState, exchangeStatusLabel } from "../../../src/features/arbitrage/exchangeStatusModel.ts";

const NOW = Date.parse("2026-12-26T12:00:00Z");
const status = (exchange, fields = {}) =>
  ({ exchange, responding: true, lastSuccessOnUtc: "2026-12-26T12:00:00Z", errorCode: null, ...fields });

test("a working exchange is only a green dot, even after a failed poll", () => {
  assert.deepEqual(exchangeState(status("Bybit", { errorCode: "Exchange.Timeout" }), NOW),
    { color: "var(--tg-positive)", state: "работает", problem: null });
});

test("an exchange that is down has a red dot, the reason and how long there is no data", () => {
  assert.deepEqual(exchangeState(status("Bybit", {
    responding: false, errorCode: "Exchange.GeoRestricted", lastSuccessOnUtc: "2026-12-26T11:57:00Z",
  }), NOW), {
    color: "var(--tg-negative)", state: "не отвечает",
    problem: "доступ заблокирован для региона, проверьте VPN · нет данных 3 мин",
  });
});

test("a hanging poll, an unknown code and no data at all are explained too", () => {
  const down = { responding: false, lastSuccessOnUtc: null };
  assert.equal(exchangeState(status("OKX", down), NOW).problem, "нет ответа на запрос · данных ещё не было");
  assert.equal(exchangeState(status("OKX", { ...down, errorCode: "Exchange.New" }), NOW).problem, "неизвестная ошибка · данных ещё не было");
});

test("before the first quotes the dot is neither green nor red", () => {
  assert.deepEqual(exchangeState(status("OKX", { lastSuccessOnUtc: null }), NOW),
    { color: "var(--tg-text-tertiary)", state: "ждём первые данные", problem: null });
});

test("the label names only the exchanges that are down", () => {
  assert.equal(exchangeStatusLabel([status("Binance")]), "Состояние бирж");
  assert.equal(exchangeStatusLabel([status("Binance"), status("Bybit", { responding: false }), status("OKX", { responding: false })]),
    "Состояние бирж, не отвечают: Bybit, OKX");
});
