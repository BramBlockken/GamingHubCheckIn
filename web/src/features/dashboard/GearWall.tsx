import { useState } from 'react'
import type { LucideIcon } from 'lucide-react'
import { Panel } from '../../components/ui/primitives'
import { formatTime } from '../../lib/format'
import type { ActiveSession, ItemStatusModel } from '../../types/dashboard'
import { AssignItemDialog } from '../frontdesk/AssignItemDialog'
import { useFrontDesk } from '../frontdesk/useFrontDesk'
import { itemNumber, itemTypeInfo, itemTypeOrder } from './itemTypes'

interface Props {
  items: ItemStatusModel[]
  sessions: ActiveSession[]
}

/**
 * De materiaalmuur. Wat aan de muur hangt, is rustig; wat weg is, valt op.
 * Klik op een item aan de muur om het uit te lenen, of op een leeg haakje om het terug te nemen.
 */
export function GearWall({ items, sessions }: Props) {
  const [assigningId, setAssigningId] = useState<number | null>(null)
  const { returnItem } = useFrontDesk()

  const assigning = items.find((i) => i.id === assigningId)
  const presentCount = items.filter((i) => i.status === 'Available').length
  const lentCount = items.filter((i) => i.status === 'Lent').length
  const missingCount = items.filter((i) => i.status === 'Missing').length

  const racks = itemTypeOrder
    .map((type) => ({ type, items: items.filter((item) => item.type === type) }))
    .filter((rack) => rack.items.length > 0)

  const handleClick = (item: ItemStatusModel) => {
    if (item.status === 'Available') setAssigningId(item.id)
    else if (item.status === 'Lent' || item.status === 'Missing') returnItem.mutate({ itemId: item.id, itemName: item.name })
  }

  return (
    <Panel
      title="Materiaal"
      className="wall"
      actions={
        // De tellers zijn meteen ook de legende: zelfde kleur en vorm als de vakjes
        <dl className="tally">
          <Tally status="present" count={presentCount} label="aan de muur" />
          <Tally status="lent" count={lentCount} label="uitgeleend" />
          {missingCount > 0 && <Tally status="missing" count={missingCount} label="vermist" />}
        </dl>
      }
    >
      <div className="wall__racks">
        {racks.map(({ type, items: rackItems }) => {
          const { label, icon } = itemTypeInfo[type]
          const RackIcon = icon
          const present = rackItems.filter((i) => i.status === 'Available').length

          return (
            <div key={type} className="rack">
              <div className="rack__label">
                <RackIcon size={16} aria-hidden />
                <span className="rack__name">{label}</span>
                <span className="rack__count">
                  <strong>{present}</strong> van {rackItems.length}
                </span>
              </div>
              <div className="rack__pegs">
                {rackItems.map((item) => (
                  <Peg
                    key={item.id}
                    item={item}
                    icon={icon}
                    disabled={item.status === 'Inactive' || returnItem.isPending}
                    onClick={() => handleClick(item)}
                  />
                ))}
              </div>
            </div>
          )
        })}
      </div>

      <p className="wall__hint">Klik op een vakje om het uit te lenen of terug te nemen.</p>

      {assigning && <AssignItemDialog item={assigning} sessions={sessions} onClose={() => setAssigningId(null)} />}
    </Panel>
  )
}

function Tally({ status, count, label }: { status: 'present' | 'lent' | 'missing'; count: number; label: string }) {
  return (
    <div className={`tally__item tally__item--${status}`}>
      <dt className="visually-hidden">{label}</dt>
      <dd>
        <strong>{count}</strong> {label}
      </dd>
    </div>
  )
}

interface PegProps {
  item: ItemStatusModel
  icon: LucideIcon
  disabled: boolean
  onClick: () => void
}

function Peg({ item, disabled, onClick }: PegProps) {
  const label = describe(item)

  return (
    <button
      type="button"
      className={`peg peg--${item.status.toLowerCase()}`}
      title={label}
      aria-label={label}
      disabled={disabled}
      onClick={onClick}
    >
      <span className="peg__number">{itemNumber(item.name)}</span>
      {item.status === 'Lent' && <span className="peg__who">{item.lentTo?.split(' ')[0]}</span>}
      {item.status === 'Missing' && <span className="peg__who">vermist</span>}
    </button>
  )
}

function describe(item: ItemStatusModel): string {
  switch (item.status) {
    case 'Available':
      return `${item.name} hangt aan de muur. Klik om uit te lenen.`
    case 'Lent':
      return `${item.name} is bij ${item.lentTo} sinds ${formatTime(item.lentSince!)}. Klik om terug te nemen.`
    case 'Missing':
      return `${item.name} is vermist, laatst bij ${item.lentTo}. Klik als het terug is.`
    case 'Inactive':
      return `${item.name} is buiten gebruik.`
  }
}
