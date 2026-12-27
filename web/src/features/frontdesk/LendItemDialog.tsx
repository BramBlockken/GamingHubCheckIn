import { Dialog } from '../../components/ui/Dialog'
import type { ItemStatusModel, LoanedItem } from '../../types/dashboard'
import { itemNumber, itemTypeInfo, itemTypeOrder } from '../dashboard/itemTypes'
import { useFrontDesk } from './useFrontDesk'
import './frontdesk.css'

interface LendItemDialogProps {
  sessionId: number
  studentName: string
  /** Wat de student nu al heeft (wordt live bijgewerkt na elke klik) */
  currentItems: LoanedItem[]
  items: ItemStatusModel[]
  /** Net ingecheckt: andere titel en een "Niets"-knop */
  isNewCheckIn?: boolean
  onClose: () => void
}

/**
 * Materiaal kiezen voor één student, in dezelfde vorm als de muur.
 * Het venster blijft open, zodat je meerdere items na elkaar kan aanklikken.
 */
export function LendItemDialog({ sessionId, studentName, currentItems, items, isNewCheckIn = false, onClose }: LendItemDialogProps) {
  const { lend } = useFrontDesk()
  const firstName = studentName.split(' ')[0]

  const racks = itemTypeOrder
    .map((type) => ({ type, items: items.filter((i) => i.type === type && i.status !== 'Inactive') }))
    .filter((rack) => rack.items.length > 0)

  const mine = new Set(currentItems.map((i) => i.itemId))

  return (
    <Dialog
      title={isNewCheckIn ? `Wat neemt ${firstName} mee?` : `Materiaal voor ${firstName}`}
      description="Klik op de nummers die je meegeeft. Je kan er meerdere na elkaar kiezen."
      onClose={onClose}
    >
      <div className="picker">
        {racks.map(({ type, items: rackItems }) => {
          const { label, icon: Icon } = itemTypeInfo[type]
          return (
            <div key={type} className="picker__rack">
              <span className="picker__label">
                <Icon size={16} aria-hidden />
                {label}
              </span>
              <div className="picker__pegs">
                {rackItems.map((item) => {
                  const isMine = mine.has(item.id)
                  const isFree = item.status === 'Available'
                  return (
                    <button
                      key={item.id}
                      type="button"
                      className={`pick${isMine ? ' is-mine' : ''}`}
                      disabled={!isFree || lend.isPending}
                      title={isMine ? `${item.name} heeft ${firstName} al` : isFree ? `${item.name} meegeven` : `${item.name} is uitgeleend`}
                      aria-label={isMine ? `${item.name}, al meegegeven` : `${item.name} meegeven`}
                      onClick={() => lend.mutate({ sessionId, studentName, itemId: item.id, itemName: item.name })}
                    >
                      {itemNumber(item.name)}
                    </button>
                  )
                })}
              </div>
            </div>
          )
        })}
      </div>

      <footer className="dialog__footer dialog__footer--split">
        <span className="picker__summary">
          {currentItems.length === 0
            ? 'Nog niets meegegeven'
            : `${firstName} heeft: ${currentItems.map((i) => i.name).join(', ')}`}
        </span>
        <button type="button" className="btn btn--primary btn--lg" onClick={onClose}>
          {isNewCheckIn && currentItems.length === 0 ? 'Niets nodig' : 'Klaar'}
        </button>
      </footer>
    </Dialog>
  )
}
