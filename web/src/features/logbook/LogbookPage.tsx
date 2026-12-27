import { useDeferredValue, useState } from 'react'
import { Download, Search, TriangleAlert } from 'lucide-react'
import { AppShell } from '../../components/AppShell'
import { Alert, Skeleton } from '../../components/ui/primitives'
import { presetPeriod, toDateInputValue, type Period, type PeriodPreset } from '../../lib/period'
import { ActivityLog } from './ActivityLog'
import { downloadLoansCsv } from './exportCsv'
import { LoansTable } from './LoansTable'
import { PeriodPicker } from './PeriodPicker'
import { ShiftList } from './ShiftList'
import { useActivityHistory, useLoanHistory, useShifts } from './useHistory'
import '../dashboard/dashboard.css'
import './logbook.css'

type View = 'loans' | 'activity'

export function LogbookPage() {
  const [preset, setPreset] = useState<PeriodPreset>('today')
  const [custom, setCustom] = useState<Period>(() => presetPeriod('week'))
  const [shiftId, setShiftId] = useState<number | null>(null)
  const [search, setSearch] = useState('')
  const [view, setView] = useState<View>('loans')

  const deferredSearch = useDeferredValue(search.trim())
  const period = preset === 'custom' ? custom : presetPeriod(preset)
  const filter = { period, shiftId, search: deferredSearch }

  const shifts = useShifts(period)
  const loans = useLoanHistory(filter, view === 'loans')
  const activity = useActivityHistory(filter, view === 'activity')

  // Een andere periode: de gekozen permanentie ligt er misschien niet meer in
  const changePreset = (value: PeriodPreset) => {
    setPreset(value)
    setShiftId(null)
  }

  const changeCustom = (value: Period) => {
    setCustom(value)
    setShiftId(null)
  }

  const loanList = loans.data ?? []
  const openCount = loanList.filter((l) => l.status === 'Open').length
  const missingCount = loanList.filter((l) => l.status === 'Missing').length
  const activeQuery = view === 'loans' ? loans : activity

  return (
    <AppShell>
      <div className="logbook">
        <header className="logbook__intro">
          <h1 className="logbook__title">Logboek</h1>
          <p className="logbook__lead">Wie leende wat, wanneer, en tijdens wiens permanentie.</p>
        </header>

        <div className="logbook__filters">
          <PeriodPicker preset={preset} custom={custom} onPresetChange={changePreset} onCustomChange={changeCustom} />

          <label className="input logbook__search">
            <Search size={16} aria-hidden />
            <input
              type="search"
              placeholder="Zoek op student of item"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              aria-label="Zoek op student of item"
            />
          </label>
        </div>

        <section className="logbook__shifts" aria-labelledby="shifts-title">
          <h2 id="shifts-title" className="logbook__subtitle">
            Permanenties
          </h2>
          {shifts.isPending ? (
            <Skeleton height={76} />
          ) : (
            <ShiftList shifts={shifts.data ?? []} selectedId={shiftId} onSelect={setShiftId} />
          )}
        </section>

        <section className="logbook__results">
          <div className="logbook__bar">
            <div className="tabs" role="tablist" aria-label="Weergave">
              <button
                type="button"
                role="tab"
                aria-selected={view === 'loans'}
                className={`tabs__tab${view === 'loans' ? ' is-active' : ''}`}
                onClick={() => setView('loans')}
              >
                Uitleningen
              </button>
              <button
                type="button"
                role="tab"
                aria-selected={view === 'activity'}
                className={`tabs__tab${view === 'activity' ? ' is-active' : ''}`}
                onClick={() => setView('activity')}
              >
                Alles wat gebeurde
              </button>
            </div>

            {view === 'loans' && loanList.length > 0 && (
              <p className="logbook__summary">
                <span>
                  <strong>{loanList.length}</strong> {loanList.length === 1 ? 'uitlening' : 'uitleningen'}
                </span>
                {openCount > 0 && (
                  <span className="text-lent">
                    <strong>{openCount}</strong> nog weg
                  </span>
                )}
                {missingCount > 0 && (
                  <span className="text-missing">
                    <strong>{missingCount}</strong> vermist
                  </span>
                )}
              </p>
            )}

            {view === 'loans' && (
              <button
                type="button"
                className="btn btn--quiet btn--sm logbook__export"
                disabled={loanList.length === 0}
                onClick={() => downloadLoansCsv(loanList, `uitleningen-${toDateInputValue(period.from)}.csv`)}
              >
                <Download size={14} aria-hidden />
                Exporteren naar Excel
              </button>
            )}
          </div>

          {activeQuery.isError && (
            <Alert tone="missing" icon={TriangleAlert} title="Het logboek kan niet geladen worden">
              {activeQuery.error.message}
            </Alert>
          )}

          {activeQuery.isPending ? (
            <Skeleton height={280} />
          ) : view === 'loans' ? (
            <LoansTable loans={loanList} />
          ) : (
            <ActivityLog entries={activity.data ?? []} />
          )}
        </section>
      </div>
    </AppShell>
  )
}
