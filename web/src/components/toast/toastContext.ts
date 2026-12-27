import { createContext, useContext } from 'react'
import type { NewToast } from '../../hooks/useToasts'

export const ToastContext = createContext<((toast: NewToast) => void) | null>(null)

/** Toon een melding rechtsonder, vanuit elke component. */
export function useToast(): (toast: NewToast) => void {
  const push = useContext(ToastContext)
  if (!push) throw new Error('useToast moet binnen een <ToastProvider> gebruikt worden.')
  return push
}
