import { useNow } from '../hooks/useNow'
import { formatClock, formatLongDate } from '../lib/format'
import './clock.css'

export function Clock({ showDate = false, className = '' }: { showDate?: boolean; className?: string }) {
  const now = new Date(useNow(1000))

  return (
    <div className={`clock ${className}`}>
      <time className="clock__time" dateTime={now.toISOString()}>
        {formatClock(now)}
      </time>
      {showDate && <span className="clock__date">{formatLongDate(now)}</span>}
    </div>
  )
}