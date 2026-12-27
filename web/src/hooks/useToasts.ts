import { useCallback, useEffect, useRef, useState } from 'react'
import type { LucideIcon } from 'lucide-react'
import type { Tone } from '../components/ui/primitives'

export interface Toast {
  id: number
  tone: Tone
  icon: LucideIcon
  title: string
  detail?: string
  durationMs: number
}

export type NewToast = Omit<Toast, 'id' | 'durationMs'> & { durationMs?: number }

const DEFAULT_DURATION_MS = 6000
let nextToastId = 1

export function useToasts(maxVisible = 5) {
  const [toasts, setToasts] = useState<Toast[]>([])
  const timers = useRef(new Map<number, number>())

  const dismiss = useCallback((id: number) => {
    setToasts((current) => current.filter((toast) => toast.id !== id))
    const timer = timers.current.get(id)
    if (timer !== undefined) {
      window.clearTimeout(timer)
      timers.current.delete(id)
    }
  }, [])

  const push = useCallback(
    (toast: NewToast) => {
      const id = nextToastId++
      const durationMs = toast.durationMs ?? DEFAULT_DURATION_MS

      // Nieuwste bovenaan; oudste vallen weg als er te veel zijn
      setToasts((current) => [{ ...toast, id, durationMs }, ...current].slice(0, maxVisible))
      timers.current.set(id, window.setTimeout(() => dismiss(id), durationMs))
    },
    [dismiss, maxVisible],
  )

  // Bij het verlaten van de pagina alle timers opruimen
  useEffect(() => {
    const activeTimers = timers.current
    return () => activeTimers.forEach((timer) => window.clearTimeout(timer))
  }, [])

  return { toasts, push, dismiss }
}
