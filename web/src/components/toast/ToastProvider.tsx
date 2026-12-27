import type { ReactNode } from 'react'
import { useToasts } from '../../hooks/useToasts'
import { ToastContext } from './toastContext'
import { ToastStack } from './ToastStack'

export function ToastProvider({ children }: { children: ReactNode }) {
  const { toasts, push, dismiss } = useToasts()

  return (
    <ToastContext.Provider value={push}>
      {children}
      <ToastStack toasts={toasts} onDismiss={dismiss} />
    </ToastContext.Provider>
  )
}
