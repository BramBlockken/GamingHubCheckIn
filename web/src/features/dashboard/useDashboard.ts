import { useQuery } from '@tanstack/react-query'
import { apiGet } from '../../lib/api'
import type { DashboardOverview } from '../../types/dashboard'

export const dashboardKey = ['dashboard'] as const

export function useDashboard() {
  return useQuery({
    queryKey: dashboardKey,
    queryFn: ({ signal }) => apiGet<DashboardOverview>('/api/dashboard', signal),
    // Na elke actie wordt meteen opnieuw opgehaald (zie useFrontDesk).
    // Dit is alleen een vangnet, bv. als de pagina lang openstaat.
    refetchInterval: 30_000,
  })
}
