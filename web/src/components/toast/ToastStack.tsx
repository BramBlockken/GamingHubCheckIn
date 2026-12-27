import { X } from 'lucide-react'
import type { Toast } from '../../hooks/useToasts'
import './toast-stack.css'

interface ToastStackProps {
  toasts: Toast[]
  onDismiss: (id: number) => void
}

export function ToastStack({ toasts, onDismiss }: ToastStackProps) {
  return (
    <div className="toast-stack" aria-live="polite" aria-relevant="additions">
      {toasts.map((toast) => {
        const Icon = toast.icon
        return (
          <div key={toast.id} className={`toast tone-${toast.tone}`} role="status">
            <Icon size={20} className="toast__icon" aria-hidden />
            <div className="toast__body">
              <p className="toast__title">{toast.title}</p>
              {toast.detail && <p className="toast__detail">{toast.detail}</p>}
            </div>
            <button type="button" className="toast__close icon-btn" onClick={() => onDismiss(toast.id)} aria-label="Melding sluiten">
              <X size={16} aria-hidden />
            </button>
            <span className="toast__timer" style={{ animationDuration: `${toast.durationMs}ms` }} />
          </div>
        )
      })}
    </div>
  )
}
