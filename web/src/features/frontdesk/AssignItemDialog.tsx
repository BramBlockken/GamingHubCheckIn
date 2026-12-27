import { Dialog } from '../../components/ui/Dialog'
import { Avatar } from '../../components/ui/primitives'
import { formatTime } from '../../lib/format'
import type { ActiveSession, ItemStatusModel } from '../../types/dashboard'
import { useFrontDesk } from './useFrontDesk'
import './frontdesk.css'

interface AssignItemDialogProps {
  item: ItemStatusModel
  sessions: ActiveSession[]
  onClose: () => void
}

/** Vanaf de muur: aan welke student geef je dit item mee? */
export function AssignItemDialog({ item, sessions, onClose }: AssignItemDialogProps) {
  const { lend } = useFrontDesk()
  const newestFirst = [...sessions].reverse()

  return (
    <Dialog title={`${item.name} meegeven`} description="Aan wie geef je dit mee?" onClose={onClose}>
      {sessions.length === 0 ? (
        <p className="muted">Er is nog niemand ingecheckt. Check eerst de student in.</p>
      ) : (
        <ul className="pick-people" role="list">
          {newestFirst.map((session) => (
            <li key={session.sessionId}>
              <button
                type="button"
                className="pick-person"
                disabled={lend.isPending}
                onClick={() =>
                  lend.mutate(
                    { sessionId: session.sessionId, studentName: session.studentName, itemId: item.id, itemName: item.name },
                    { onSuccess: onClose },
                  )
                }
              >
                <Avatar name={session.studentName} />
                <span className="pick-person__name">{session.studentName}</span>
                <span className="pick-person__meta">
                  {session.items.length > 0 ? `heeft ${session.items.length} item${session.items.length > 1 ? 's' : ''}` : `binnen sinds ${formatTime(session.checkedInAt)}`}
                </span>
              </button>
            </li>
          ))}
        </ul>
      )}
    </Dialog>
  )
}
