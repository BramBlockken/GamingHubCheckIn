import { useState } from 'react'
import { DoorOpen, LogOut, Plus, Search, Undo2 } from 'lucide-react'
import { Avatar, EmptyState, Panel } from '../../components/ui/primitives'
import { formatDuration, formatTime } from '../../lib/format'
import type { ActiveSession, ItemStatusModel } from '../../types/dashboard'
import { CheckOutDialog } from '../frontdesk/CheckOutDialog'
import { LendItemDialog } from '../frontdesk/LendItemDialog'
import { useFrontDesk } from '../frontdesk/useFrontDesk'
import { itemNumber, itemTypeInfo } from './itemTypes'

interface Props {
  sessions: ActiveSession[]
  items: ItemStatusModel[]
  now: number
}

/** Wie er binnen is, met wat ze bij zich hebben. Nieuwste bovenaan. */
export function PeopleInside({ sessions, items, now }: Props) {
  const [search, setSearch] = useState('')
  const [lendingId, setLendingId] = useState<number | null>(null)
  const [checkingOutId, setCheckingOutId] = useState<number | null>(null)
  const { checkOut, returnItem } = useFrontDesk()

  const term = search.trim().toLowerCase()
  const visible = [...sessions].reverse().filter((s) => !term || s.studentName.toLowerCase().includes(term))

  const lending = sessions.find((s) => s.sessionId === lendingId)
  const checkingOut = sessions.find((s) => s.sessionId === checkingOutId)

  const handleCheckOut = (session: ActiveSession) => {
    if (session.items.length > 0) setCheckingOutId(session.sessionId)
    else checkOut.mutate({ sessionId: session.sessionId, studentName: session.studentName, mode: 'normal' })
  }

  return (
    <Panel
      title="Binnen"
      count={sessions.length}
      className="people"
      actions={
        sessions.length > 6 && (
          <label className="input input--compact">
            <Search size={15} aria-hidden />
            <input
              type="search"
              placeholder="Zoeken"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              aria-label="Zoek bij wie er binnen is"
            />
          </label>
        )
      }
    >
      {sessions.length === 0 ? (
        <EmptyState icon={DoorOpen} title="Nog niemand binnen" description="Typ hierboven een naam om de eerste student in te checken." />
      ) : visible.length === 0 ? (
        <p className="muted">Niemand binnen met “{search}” in de naam.</p>
      ) : (
        <ul className="people__list">
          {visible.map((session) => (
            <li key={session.sessionId} className="person">
              <Avatar name={session.studentName} />

              <div className="person__main">
                <div className="person__line">
                  <span className="person__name">{session.studentName}</span>
                  <span className="person__time" title={`Ingecheckt om ${formatTime(session.checkedInAt)}`}>
                    {formatDuration(session.checkedInAt, now)}
                  </span>
                </div>

                {session.items.length > 0 ? (
                  <div className="person__gear">
                    {session.items.map((item) => {
                      const Icon = itemTypeInfo[item.type].icon
                      return (
                        <button
                          key={item.itemId}
                          type="button"
                          className="gear-chip"
                          title={`${item.name} terugnemen`}
                          aria-label={`${item.name} terugnemen`}
                          disabled={returnItem.isPending}
                          onClick={() => returnItem.mutate({ itemId: item.itemId, itemName: item.name })}
                        >
                          {/* Bij hover wordt het icoon een "terug"-pijl: zo zie je wat een klik doet */}
                          <Icon size={14} className="gear-chip__type" aria-hidden />
                          <Undo2 size={14} className="gear-chip__undo" aria-hidden />
                          {itemNumber(item.name)}
                        </button>
                      )
                    })}
                  </div>
                ) : (
                  <span className="person__nogear">geen materiaal</span>
                )}
              </div>

              <div className="person__actions">
                <button
                  type="button"
                  className="btn btn--accent btn--sm"
                  onClick={() => setLendingId(session.sessionId)}
                  aria-label={`Materiaal meegeven aan ${session.studentName}`}
                  title="Materiaal meegeven"
                >
                  <Plus size={14} aria-hidden />
                  <span className="person__lend-label">Materiaal</span>
                </button>
                <button
                  type="button"
                  className="icon-btn"
                  onClick={() => handleCheckOut(session)}
                  disabled={checkOut.isPending}
                  title={`${session.studentName} uitchecken`}
                  aria-label={`${session.studentName} uitchecken`}
                >
                  <LogOut size={17} aria-hidden />
                </button>
              </div>
            </li>
          ))}
        </ul>
      )}

      {lending && (
        <LendItemDialog
          sessionId={lending.sessionId}
          studentName={lending.studentName}
          currentItems={lending.items}
          items={items}
          onClose={() => setLendingId(null)}
        />
      )}

      {checkingOut && <CheckOutDialog session={checkingOut} onClose={() => setCheckingOutId(null)} />}
    </Panel>
  )
}
