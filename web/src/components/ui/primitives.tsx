import type { LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'
import './ui.css'

export type Tone = 'neutral' | 'info' | 'ok' | 'lent' | 'missing'

/* ---------- Panel: een vlak met titel, zonder kader ---------- */

interface PanelProps {
  title: string
  /** Klein getal naast de titel, bv. het aantal studenten binnen */
  count?: number
  actions?: ReactNode
  className?: string
  children: ReactNode
}

export function Panel({ title, count, actions, className = '', children }: PanelProps) {
  return (
    <section className={`panel ${className}`}>
      <header className="panel__header">
        <h2 className="panel__title">
          {title}
          {count !== undefined && <span className="panel__count">{count}</span>}
        </h2>
        {actions && <div className="panel__actions">{actions}</div>}
      </header>
      {children}
    </section>
  )
}

/* ---------- Badge ---------- */

interface BadgeProps {
  tone?: Tone
  icon?: LucideIcon
  title?: string
  children: ReactNode
}

export function Badge({ tone = 'neutral', icon: Icon, title, children }: BadgeProps) {
  return (
    <span className={`badge tone-${tone}`} title={title}>
      {Icon && <Icon size={14} aria-hidden />}
      {children}
    </span>
  )
}

/* ---------- Avatar met initialen ---------- */

export function Avatar({ name }: { name: string }) {
  const initials = name
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0])
    .join('')
    .toUpperCase()

  return (
    <span className="avatar" aria-hidden>
      {initials}
    </span>
  )
}

/* ---------- Lege toestand: zegt wat je kan doen ---------- */

interface EmptyStateProps {
  icon: LucideIcon
  title: string
  description?: string
}

export function EmptyState({ icon: Icon, title, description }: EmptyStateProps) {
  return (
    <div className="empty">
      <Icon size={28} strokeWidth={1.5} aria-hidden />
      <p className="empty__title">{title}</p>
      {description && <p className="empty__text">{description}</p>}
    </div>
  )
}

/* ---------- Melding in de pagina ---------- */

interface AlertProps {
  tone: Tone
  icon: LucideIcon
  title: string
  children?: ReactNode
  action?: ReactNode
}

export function Alert({ tone, icon: Icon, title, children, action }: AlertProps) {
  return (
    <div className={`alert tone-${tone}`} role={tone === 'missing' ? 'alert' : 'status'}>
      <Icon size={20} aria-hidden />
      <div className="alert__body">
        <p className="alert__title">{title}</p>
        {children && <p className="alert__text">{children}</p>}
      </div>
      {action && <div className="alert__action">{action}</div>}
    </div>
  )
}

/* ---------- Skeleton tijdens het laden ---------- */

export function Skeleton({ height = 16, width = '100%' }: { height?: number | string; width?: number | string }) {
  return <span className="skeleton" style={{ height, width }} aria-hidden />
}
