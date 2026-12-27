const timeFormatter = new Intl.DateTimeFormat('nl-BE', {
  hour: '2-digit',
  minute: '2-digit',
})

/** "2026-12-16T15:07:28Z" → "16:07" (in de tijdzone van de browser) */
export function formatTime(isoDate: string): string {
  return timeFormatter.format(new Date(isoDate))
}

/** Hoe lang geleden: "12 min" of "1u 05m" */
export function formatDuration(isoDate: string, now: number): string {
  const totalMinutes = Math.max(0, Math.floor((now - new Date(isoDate).getTime()) / 60_000))
  const hours = Math.floor(totalMinutes / 60)
  const minutes = totalMinutes % 60

  return hours > 0 ? `${hours}u ${minutes.toString().padStart(2, '0')}m` : `${minutes} min`
}
const clockFormatter = new Intl.DateTimeFormat('nl-BE', { hour: '2-digit', minute: '2-digit' })
const dateFormatter = new Intl.DateTimeFormat('nl-BE', { weekday: 'long', day: 'numeric', month: 'long' })

export function formatClock(date: Date): string {
  return clockFormatter.format(date)
}

export function formatLongDate(date: Date): string {
  return dateFormatter.format(date)
}
const shortDateFormatter = new Intl.DateTimeFormat('nl-BE', { day: 'numeric', month: 'short' })

/** "2026-12-12T15:07:28Z" → "12 dec." */
export function formatShortDate(isoDate: string): string {
  return shortDateFormatter.format(new Date(isoDate))
}

const dayFormatter = new Intl.DateTimeFormat('nl-BE', { weekday: 'long', day: 'numeric', month: 'long' })
const dateTimeFormatter = new Intl.DateTimeFormat('nl-BE', {
  day: 'numeric',
  month: 'short',
  hour: '2-digit',
  minute: '2-digit',
})

/** "woensdag 16 december" */
export function formatDay(isoDate: string): string {
  return dayFormatter.format(new Date(isoDate))
}

/** "16 dec. 14:05" */
export function formatDateTime(isoDate: string): string {
  return dateTimeFormatter.format(new Date(isoDate))
}

/** Duur tussen twee tijdstippen: "45 min" of "2u 10m" */
export function formatSpan(fromIso: string, toIso: string): string {
  return formatDuration(fromIso, new Date(toIso).getTime())
}
