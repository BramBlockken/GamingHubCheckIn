export type PeriodPreset = 'today' | 'yesterday' | 'week' | 'month' | 'custom'

export interface Period {
  /** Begin, inclusief (lokale tijd) */
  from: Date
  /** Einde, exclusief (lokale tijd) */
  to: Date
}

const DAY_MS = 24 * 60 * 60 * 1000

function startOfDay(date: Date): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate())
}

function addDays(date: Date, days: number): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate() + days)
}

export function presetPeriod(preset: Exclude<PeriodPreset, 'custom'>, now = new Date()): Period {
  const today = startOfDay(now)
  switch (preset) {
    case 'today':
      return { from: today, to: addDays(today, 1) }
    case 'yesterday':
      return { from: addDays(today, -1), to: today }
    case 'week':
      return { from: addDays(today, -6), to: addDays(today, 1) }
    case 'month':
      return { from: addDays(today, -29), to: addDays(today, 1) }
  }
}

/** "2026-12-16" (zoals een <input type="date"> het verwacht) */
export function toDateInputValue(date: Date): string {
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const d = String(date.getDate()).padStart(2, '0')
  return `${y}-${m}-${d}`
}

/** Datumveld → begin van die dag in lokale tijd */
export function fromDateInputValue(value: string): Date | null {
  const [y, m, d] = value.split('-').map(Number)
  if (!y || !m || !d) return null
  return new Date(y, m - 1, d)
}

/** Het datumveld "tot" is inclusief; intern is het einde exclusief. */
export function inclusiveEnd(period: Period): Date {
  return new Date(period.to.getTime() - DAY_MS)
}

export function addDay(date: Date): Date {
  return addDays(date, 1)
}
