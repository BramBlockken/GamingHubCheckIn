import { useState } from 'react'
import { RefreshCw, TriangleAlert } from 'lucide-react'
import { AppShell } from '../../components/AppShell'
import { Alert, Skeleton } from '../../components/ui/primitives'
import { useNow } from '../../hooks/useNow'
import type { ItemStatusModel } from '../../types/dashboard'
import { LendItemDialog } from '../frontdesk/LendItemDialog'
import { QuickCheckIn } from '../frontdesk/QuickCheckIn'
import { ShiftStartScreen } from '../shift/ShiftStartScreen'
import { VolunteerBadge } from '../shift/VolunteerBadge'
import { GearWall } from './GearWall'
import { PeopleInside } from './PeopleInside'
import { RecentActivity } from './RecentActivity'
import { useDashboard } from './useDashboard'
import './dashboard.css'

export function DashboardPage() {
  const query = useDashboard()
  const now = useNow()
  // Net ingecheckt: meteen vragen welk materiaal de student meeneemt
  const [justCheckedIn, setJustCheckedIn] = useState<{ sessionId: number; studentName: string } | null>(null)
  const data = query.data

  // Geen vrijwilliger aangemeld: eerst een permanentie starten
  if (data && !data.currentShift) {
    return <ShiftStartScreen />
  }

  return (
    <AppShell layout="fit" actions={data?.currentShift && <VolunteerBadge shift={data.currentShift} />}>
      {query.isError && (
        <div className="desk__notice">
          <Alert
            tone="missing"
            icon={TriangleAlert}
            title="De balie kan de gegevens niet ophalen"
            action={
              <button type="button" className="btn btn--sm" onClick={() => void query.refetch()}>
                <RefreshCw size={14} aria-hidden />
                Opnieuw proberen
              </button>
            }
          >
            Controleer of de server draait. {query.error.message}
          </Alert>
        </div>
      )}

      {query.isPending && <DeskSkeleton />}

      {data && (
        <div className="desk">
          <div className="desk__col desk__people">
            <QuickCheckIn onCheckedIn={(sessionId, studentName) => setJustCheckedIn({ sessionId, studentName })} />
            <PeopleInside sessions={data.activeSessions} items={data.items} now={now} />
          </div>

          <div className="desk__col desk__wall">
            {data.stats.itemsMissing > 0 && <MissingAlert items={data.items.filter((i) => i.status === 'Missing')} />}
            <GearWall items={data.items} sessions={data.activeSessions} />
          </div>

          <div className="desk__col desk__feed">
            <RecentActivity entries={data.recentActivity} />
          </div>
        </div>
      )}

      {data && justCheckedIn && (
        <LendItemDialog
          sessionId={justCheckedIn.sessionId}
          studentName={justCheckedIn.studentName}
          currentItems={data.activeSessions.find((s) => s.sessionId === justCheckedIn.sessionId)?.items ?? []}
          items={data.items}
          isNewCheckIn
          onClose={() => setJustCheckedIn(null)}
        />
      )}
    </AppShell>
  )
}

function MissingAlert({ items }: { items: ItemStatusModel[] }) {
  const title =
    items.length === 1
      ? `${items[0].name} is vermist`
      : `${items.length} items zijn vermist`

  const details = items
    .map((item) => (item.lentTo ? `${item.name}: laatst bij ${item.lentTo}` : item.name))
    .join('. ')

  return (
    <Alert tone="missing" icon={TriangleAlert} title={title}>
      {items.length === 1 && items[0].lentTo ? `Laatst bij ${items[0].lentTo}.` : `${details}.`} Komt het terug? Klik op het rode
      vakje op de muur.
    </Alert>
  )
}

function DeskSkeleton() {
  return (
    <div className="desk">
      <div className="desk__col desk__people">
        <Skeleton height={64} />
        <Skeleton height="100%" />
      </div>
      <div className="desk__col desk__wall">
        <Skeleton height={460} />
      </div>
      <div className="desk__col desk__feed">
        <Skeleton height="100%" />
      </div>
    </div>
  )
}
