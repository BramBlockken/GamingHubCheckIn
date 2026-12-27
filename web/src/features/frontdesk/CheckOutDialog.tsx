import { PackageCheck, TriangleAlert } from 'lucide-react'
import { Dialog } from '../../components/ui/Dialog'
import type { ActiveSession } from '../../types/dashboard'
import { useFrontDesk } from './useFrontDesk'
import './frontdesk.css'

/** Uitchecken terwijl de student nog materiaal heeft: alles terugnemen, of uitchecken met vermist materiaal. */
export function CheckOutDialog({ session, onClose }: { session: ActiveSession; onClose: () => void }) {
  const { checkOut } = useFrontDesk()
  const firstName = session.studentName.split(' ')[0]
  const list = session.items.map((i) => i.name).join(', ')

  const run = (mode: 'returnAll' | 'force') =>
    checkOut.mutate({ sessionId: session.sessionId, studentName: session.studentName, mode }, { onSuccess: onClose })

  return (
    <Dialog
      title={`${session.studentName} uitchecken`}
      description={
        <>
          {firstName} heeft nog <strong className="text-lent">{list}</strong>. Is dat allemaal terug?
        </>
      }
      onClose={onClose}
    >
      <div className="choices">
        <button type="button" className="choice choice--ok" disabled={checkOut.isPending} onClick={() => run('returnAll')}>
          <PackageCheck size={24} aria-hidden />
          <span className="choice__text">
            <span className="choice__title">Ja, alles is terug</span>
            <span className="choice__hint">Alles wordt teruggenomen en {firstName} is uitgecheckt.</span>
          </span>
        </button>

        <button type="button" className="choice choice--missing" disabled={checkOut.isPending} onClick={() => run('force')}>
          <TriangleAlert size={24} aria-hidden />
          <span className="choice__text">
            <span className="choice__title">Nee, toch uitchecken</span>
            <span className="choice__hint">Wat niet terug is, komt als vermist op de muur.</span>
          </span>
        </button>
      </div>

      <footer className="dialog__footer">
        <button type="button" className="btn btn--quiet" onClick={onClose}>
          Annuleren
        </button>
      </footer>
    </Dialog>
  )
}
