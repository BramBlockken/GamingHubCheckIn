import { useState } from 'react'
import { LogOut } from 'lucide-react'
import { Dialog } from '../../components/ui/Dialog'
import { formatTime } from '../../lib/format'
import type { Shift } from '../../types/dashboard'
import { useEndShift } from './useShift'

/** Wie er nu permanentie heeft, rechts in de bovenbalk. */
export function VolunteerBadge({ shift }: { shift: Shift }) {
  const [isConfirming, setIsConfirming] = useState(false)
  const endShift = useEndShift()

  return (
    <>
      <div className="duty">
        <div className="duty__text">
          <span className="duty__name">{shift.volunteerName}</span>
          <span className="duty__since">permanentie sinds {formatTime(shift.startedAt)}</span>
        </div>
        <button
          type="button"
          className="btn btn--quiet btn--sm"
          onClick={() => setIsConfirming(true)}
          aria-label="Permanentie stoppen"
        >
          <LogOut size={14} aria-hidden />
          <span className="duty__stop-label">Stoppen</span>
        </button>
      </div>

      {isConfirming && (
        <Dialog
          title="Permanentie stoppen?"
          description={`${shift.volunteerName} stopt. De volgende vrijwilliger vult daarna zijn of haar naam in. Wie binnen is, blijft gewoon ingecheckt.`}
          onClose={() => setIsConfirming(false)}
        >
          <footer className="dialog__footer">
            <button type="button" className="btn btn--quiet" onClick={() => setIsConfirming(false)}>
              Annuleren
            </button>
            <button
              type="button"
              className="btn btn--primary"
              disabled={endShift.isPending}
              onClick={() => endShift.mutate(undefined, { onSuccess: () => setIsConfirming(false) })}
            >
              Permanentie stoppen
            </button>
          </footer>
        </Dialog>
      )}
    </>
  )
}
