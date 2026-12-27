import {
  addDay,
  fromDateInputValue,
  inclusiveEnd,
  toDateInputValue,
  type Period,
  type PeriodPreset,
} from '../../lib/period'

const presets: { value: PeriodPreset; label: string }[] = [
  { value: 'today', label: 'Vandaag' },
  { value: 'yesterday', label: 'Gisteren' },
  { value: 'week', label: 'Laatste 7 dagen' },
  { value: 'month', label: 'Laatste 30 dagen' },
  { value: 'custom', label: 'Andere data' },
]

interface PeriodPickerProps {
  preset: PeriodPreset
  custom: Period
  onPresetChange: (preset: PeriodPreset) => void
  onCustomChange: (period: Period) => void
}

export function PeriodPicker({ preset, custom, onPresetChange, onCustomChange }: PeriodPickerProps) {
  const setFrom = (value: string) => {
    const from = fromDateInputValue(value)
    if (from && from < custom.to) onCustomChange({ ...custom, from })
  }

  const setTo = (value: string) => {
    const day = fromDateInputValue(value)
    if (day && day >= custom.from) onCustomChange({ ...custom, to: addDay(day) })
  }

  return (
    <div className="period">
      <div className="segmented" role="radiogroup" aria-label="Periode">
        {presets.map((option) => (
          <button
            key={option.value}
            type="button"
            role="radio"
            aria-checked={preset === option.value}
            className={`segmented__option${preset === option.value ? ' is-selected' : ''}`}
            onClick={() => onPresetChange(option.value)}
          >
            {option.label}
          </button>
        ))}
      </div>

      {preset === 'custom' && (
        <div className="period__dates">
          <label className="date">
            Van
            <input type="date" value={toDateInputValue(custom.from)} onChange={(e) => setFrom(e.target.value)} />
          </label>
          <label className="date">
            tot en met
            <input type="date" value={toDateInputValue(inclusiveEnd(custom))} onChange={(e) => setTo(e.target.value)} />
          </label>
        </div>
      )}
    </div>
  )
}
