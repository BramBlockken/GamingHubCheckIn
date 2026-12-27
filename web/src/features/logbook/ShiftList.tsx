import { formatShortDate, formatTime } from '../../lib/format'
import type { ShiftSummary } from '../../types/history'

interface ShiftListProps {
  shifts: ShiftSummary[]
  selectedId: number | null
  onSelect: (shiftId: number | null) => void
}

/** De permanenties in de gekozen periode; klik er een aan om alleen die te zien. */
export function ShiftList({ shifts, selectedId, onSelect }: ShiftListProps) {
  if (shifts.length === 0) {
    return <p className="muted">Geen permanenties in deze periode.</p>
  }

  return (
    <div className="shifts" role="radiogroup" aria-label="Permanentie">
      <button
        type="button"
        role="radio"
        aria-checked={selectedId === null}
        className={`shift${selectedId === null ? ' is-selected' : ''}`}
        onClick={() => onSelect(null)}
      >
        <span className="shift__name">Iedereen</span>
        <span className="shift__meta">{shifts.length} permanenties</span>
      </button>

      {shifts.map((shift) => (
        <button
          key={shift.id}
          type="button"
          role="radio"
          aria-checked={selectedId === shift.id}
          className={`shift${selectedId === shift.id ? ' is-selected' : ''}`}
          onClick={() => onSelect(shift.id)}
        >
          <span className="shift__name">
            {shift.volunteerName}
            {!shift.endedAt && <span className="shift__live">nu bezig</span>}
          </span>
          <span className="shift__meta">
            {formatShortDate(shift.startedAt)}, {formatTime(shift.startedAt)} tot {shift.endedAt ? formatTime(shift.endedAt) : 'nu'}
          </span>
          <span className="shift__meta">
            {shift.loanCount} {shift.loanCount === 1 ? 'uitlening' : 'uitleningen'}
          </span>
        </button>
      ))}
    </div>
  )
}
