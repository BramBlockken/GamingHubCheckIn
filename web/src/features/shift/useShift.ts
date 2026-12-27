import { useMutation, useQueryClient } from '@tanstack/react-query'
import { apiPost } from '../../lib/api'
import type { Shift } from '../../types/dashboard'
import { dashboardKey } from '../dashboard/useDashboard'

export function useStartShift() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (volunteerName: string) => apiPost<Shift>('/api/shifts', { volunteerName }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: dashboardKey }),
  })
}

export function useEndShift() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: () => apiPost('/api/shifts/current/end'),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: dashboardKey }),
  })
}
