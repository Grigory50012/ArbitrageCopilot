import { apiClient } from "../../../shared/api/client";
import type { ExchangeStatus } from "../exchangeStatusModel";

export async function getExchangeStatuses(signal?: AbortSignal): Promise<ExchangeStatus[]> {
  const response = await apiClient.get<ExchangeStatus[]>("/ExchangeStatus", { signal });
  return Array.isArray(response.data) ? response.data : [];
}
