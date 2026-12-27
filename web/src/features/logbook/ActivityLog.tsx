import { History } from 'lucide-react'
import { EmptyState } from '../../components/ui/primitives'
import { actionStyle, describeAction } from '../../lib/activityActions'
import { formatDay, formatTime } from '../../lib/format'
import type { ActivityEntry } from '../../types/dashboard'

export function ActivityLog({ entries }: { entries: ActivityEntry[] }) {
  if (entries.length === 0) {
    return <EmptyState icon={History} title="Niets gebeurd in deze periode" description="Kies een andere periode of permanentie." />
  }

  // Per dag groeperen (de lijst is al gesorteerd van nieuw naar oud)
  const days = new Map<string, ActivityEntry[]>()
  for (const entry of entries) {
    const day = formatDay(entry.occurredAt)
    days.set(day, [...(days.get(day) ?? []), entry])
  }

  return (
    <div className="days">
      {[...days.entries()].map(([day, dayEntries]) => (
        <section key={day} className="day">
          <h3 className="day__title">{day}</h3>
          <ol className="timeline timeline--full">
            {dayEntries.map((entry) => {
              const { tone, icon: Icon } = actionStyle[entry.action]
              return (
                <li key={entry.id} className={`timeline__row timeline__row--wide tone-${tone}`}>
                  <time className="timeline__time" dateTime={entry.occurredAt}>
                    {formatTime(entry.occurredAt)}
                  </time>
                  <span className="timeline__icon">
                    <Icon size={14} aria-hidden />
                  </span>
                  <span className="timeline__text">{describeAction(entry.action, entry.studentName, entry.itemName)}</span>
                  <span className="timeline__who">{entry.volunteerName}</span>
                </li>
              )
            })}
          </ol>
        </section>
      ))}
    </div>
  )
}
