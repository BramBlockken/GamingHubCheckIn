import { useMutation, useQueryClient } from '@tanstack/react-query'
import { LogIn, LogOut, PackageCheck, TriangleAlert, Undo2 } from 'lucide-react'
import { useToast } from '../../components/toast/toastContext'
import { apiPost } from '../../lib/api'
import { dashboardKey } from '../dashboard/useDashboard'

export type CheckOutMode = 'normal' | 'returnAll' | 'force'

interface CheckInVariables {
  studentId?: number
  fullName?: string
  displayName: string
}

interface CheckOutVariables {
  sessionId: number
  studentName: string
  mode: CheckOutMode
}

interface LendVariables {
  sessionId: number
  studentName: string
  itemId: number
  itemName: string
}

interface ReturnVariables {
  itemId: number
  itemName: string
}

/**
 * Alle acties aan de balie. Na elke geslaagde actie wordt het dashboard opnieuw opgehaald
 * en verschijnt er een melding; bij een fout toont de melding de uitleg van de API.
 */
export function useFrontDesk() {
  const queryClient = useQueryClient()
  const toast = useToast()

  const refresh = () => {
    void queryClient.invalidateQueries({ queryKey: dashboardKey })
    void queryClient.invalidateQueries({ queryKey: ['students'] })
  }

  const showError = (error: Error) =>
    toast({ tone: 'missing', icon: TriangleAlert, title: 'Dat lukte niet', detail: error.message, durationMs: 10_000 })

  const checkIn = useMutation({
    mutationFn: ({ studentId, fullName }: CheckInVariables) =>
      apiPost<{ sessionId: number }>('/api/sessions', { studentId: studentId ?? null, fullName: fullName ?? null }),
    onSuccess: (_, { displayName }) => {
      refresh()
      toast({ tone: 'ok', icon: LogIn, title: `${displayName} is ingecheckt` })
    },
    onError: showError,
  })

  const checkOut = useMutation({
    mutationFn: ({ sessionId, mode }: CheckOutVariables) =>
      apiPost(`/api/sessions/${sessionId}/checkout`, { returnAll: mode === 'returnAll', force: mode === 'force' }),
    onSuccess: (_, { studentName, mode }) => {
      refresh()
      toast(
        mode === 'force'
          ? { tone: 'missing', icon: TriangleAlert, title: `${studentName} is uitgecheckt`, detail: 'Wat nog niet terug was, staat nu als vermist.' }
          : {
              tone: 'ok',
              icon: LogOut,
              title: `${studentName} is uitgecheckt`,
              detail: mode === 'returnAll' ? 'Al het materiaal is terug.' : undefined,
            },
      )
    },
    onError: showError,
  })

  const lend = useMutation({
    mutationFn: ({ sessionId, itemId }: LendVariables) => apiPost(`/api/sessions/${sessionId}/loans`, { itemId }),
    onSuccess: (_, { itemName, studentName }) => {
      refresh()
      toast({ tone: 'lent', icon: PackageCheck, title: `${itemName} uitgeleend aan ${studentName}` })
    },
    onError: showError,
  })

  const returnItem = useMutation({
    mutationFn: ({ itemId }: ReturnVariables) => apiPost(`/api/items/${itemId}/return`),
    onSuccess: (_, { itemName }) => {
      refresh()
      toast({ tone: 'ok', icon: Undo2, title: `${itemName} is terug` })
    },
    onError: showError,
  })

  return { checkIn, checkOut, lend, returnItem }
}
