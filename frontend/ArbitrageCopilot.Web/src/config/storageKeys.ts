// Every browser storage key of the app. The values are what users already have saved:
// renaming one resets that setting for everyone.
export const STORAGE_KEYS = {
  /** Pair last opened from the table, highlighted on return (sessionStorage). */
  lastPair: "arbitrageCopilot.lastPair",
  /** Table scroll per tab, `<prefix>.funding` / `<prefix>.futures` (sessionStorage). */
  arbitrageScrollPrefix: "arbitrageCopilot.arbitrageScroll",
  arbitrageFilters: "arbitrageCopilot.arbitrageFilters",
  /** Coins starred in the arbitrage tables, shared by both tabs. */
  favoriteCoins: "arbitrageCopilot.favoriteCoins",
  /** Coins hidden from the arbitrage tables (blacklist), shared by both tabs. */
  hiddenCoins: "arbitrageCopilot.hiddenCoins",
  /** Auto-refresh interval of live pages, ms; shared by every page. */
  refreshInterval: "arbitrageCopilot.refreshInterval",
  /** Entry terminal on the pair page: open or collapsed, leg size, taker fees per exchange, leverage, risk section expanded. */
  terminalOpen: "arbitrageCopilot.terminalOpen",
  terminalSize: "arbitrageCopilot.terminalSize",
  terminalFees: "arbitrageCopilot.terminalFees",
  terminalLeverage: "arbitrageCopilot.terminalLeverage",
  terminalRiskOpen: "arbitrageCopilot.terminalRiskOpen",
  /** Exit terminal on the position page: open or collapsed. */
  exitTerminalOpen: "arbitrageCopilot.exitTerminalOpen",
  historyViewMode: "arbitrageCopilot.historyViewMode",
  /** Position page: the history chart starts at the entry instead of the chosen period. */
  historyFromEntry: "arbitrageCopilot.historyFromEntry",
  timeRange: "arbitrageCopilot.timeRange",
  arbitrageSort: "arbitrageCopilot.arbitrageSort",
  arbitragePage: "arbitrageCopilot.arbitragePage",
  arbitragePageSize: "arbitrageCopilot.arbitragePageSize",
  futuresFilters: "arbitrage.futures.filters",
  futuresSort: "arbitrage.futures.tableSort",
  futuresPage: "arbitrage.futures.page",
  futuresPageSize: "arbitrage.futures.pageSize",
} as const;
