import { ArrowRight } from 'lucide-react'
import { Link } from 'react-router'
import { Panel } from '../../components/ui/primitives'
import { actionStyle, describeAction } from '../../lib/activityActions'
import { formatTime } from '../../lib/format'
import type { ActivityEntry } from '../../types/dashboard'

export function RecentActivity({ entries }: { entries: ActivityEntry[] }) {
  return (
    <Panel
      title="Net gebeurd"
      className="recent"
      actions={
        <Link to="/logboek" className="text-link">
          Logboek <ArrowRight size={14} aria-hidden />
        </Link>
      }
    >
      {entries.length === 0 ? (
        <p className="muted">Hier verschijnt alles wat je aan de balie doet.</p>
      ) : (
        <ol className="timeline">
          {entries.map((entry) => {
            const { tone, icon: Icon } = actionStyle[entry.action]
            return (
              <li key={entry.id} className={`timeline__row tone-${tone}`}>
                <time className="timeline__time" dateTime={entry.occurredAt}>
                  {formatTime(entry.occurredAt)}
                </time>
                <span className="timeline__icon">
                  <Icon size={14} aria-hidden />
                </span>
                <span className="timeline__text">{describeAction(entry.action, entry.studentName, entry.itemName)}</span>
              </li>
            )
          })}
        </ol>
      )}
    </Panel>
  )
}
