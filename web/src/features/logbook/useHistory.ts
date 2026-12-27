import { useQuery } from '@tanstack/react-query'
import { apiGet } from '../../lib/api'
import type { Period } from '../../lib/period'
import type { ActivityEntry } from '../../types/dashboard'
import type { LoanHistory, ShiftSummary } from '../../types/history'

interface HistoryFilter {
  period: Period
  shiftId: number | null
  search: string
}

function toParams({ period, shiftId, search }: HistoryFilter): string {
  const params = new URLSearchParams({
    from: period.from.toISOString(),
    to: period.to.toISOString(),
  })
  if (shiftId !== null) params.set('shiftId', String(shiftId))
  if (search) params.set('search', search)
  return params.toString()
}

export function useShifts(period: Period) {
  const from = period.from.toISOString()
  const to = period.to.toISOString()

  return useQuery({
    queryKey: ['history', 'shifts', from, to],
    queryFn: ({ signal }) =>
      apiGet<ShiftSummary[]>(`/api/history/shifts?${new URLSearchParams({ from, to })}`, signal),
  })
}

export function useLoanHistory(filter: HistoryFilter, enabled: boolean) {
  const params = toParams(filter)

  return useQuery({
    queryKey: ['history', 'loans', params],
    queryFn: ({ signal }) => apiGet<LoanHistory[]>(`/api/history/loans?${params}`, signal),
    enabled,
    placeholderData: (previous) => previous,
  })
}

export function useActivityHistory(filter: HistoryFilter, enabled: boolean) {
  const params = toParams(filter)

  return useQuery({
    queryKey: ['history', 'activity', params],
    queryFn: ({ signal }) => apiGet<ActivityEntry[]>(`/api/history/activity?${params}`, signal),
    enabled,
    placeholderData: (previous) => previous,
  })
}
