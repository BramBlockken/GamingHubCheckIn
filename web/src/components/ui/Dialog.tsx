import { useEffect, useRef, type ReactNode } from 'react'
import { X } from 'lucide-react'
import './dialog.css'

interface DialogProps {
  title: string
  description?: ReactNode
  onClose: () => void
  children: ReactNode
}

/**
 * Een modaal venster op basis van het native <dialog>-element:
 * focus, Escape en de achtergrond worden door de browser geregeld.
 */
export function Dialog({ title, description, onClose, children }: DialogProps) {
  const ref = useRef<HTMLDialogElement>(null)

  useEffect(() => {
    const dialog = ref.current
    if (dialog && !dialog.open) dialog.showModal()
  }, [])

  return (
    <dialog ref={ref} className="dialog" onClose={onClose} aria-labelledby="dialog-title">
      <button type="button" className="dialog__close icon-btn" onClick={() => ref.current?.close()} aria-label="Sluiten">
        <X size={20} aria-hidden />
      </button>

      <header className="dialog__header">
        <h2 id="dialog-title" className="dialog__title">
          {title}
        </h2>
        {description && <p className="dialog__text">{description}</p>}
      </header>

      {children}
    </dialog>
  )
}
