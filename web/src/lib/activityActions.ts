import { LogIn, LogOut, PackageCheck, TriangleAlert, Undo2, UserPlus, type LucideIcon } from 'lucide-react'
import type { Tone } from '../components/ui/primitives'
import type { ActivityAction } from '../types/dashboard'

export const actionStyle: Record<ActivityAction, { tone: Tone; icon: LucideIcon }> = {
  StudentRegistered: { tone: 'info',    icon: UserPlus },
  CheckedIn:         { tone: 'neutral', icon: LogIn },
  CheckedOut:        { tone: 'neutral', icon: LogOut },
  ForcedCheckOut:    { tone: 'missing', icon: TriangleAlert },
  ItemLent:          { tone: 'lent',    icon: PackageCheck },
  ItemReturned:      { tone: 'ok',      icon: Undo2 },
}

/** "Headset 03 uitgeleend aan Jan Peeters" */
export function describeAction(action: ActivityAction, studentName: string | null, itemName: string | null): string {
  const student = studentName ?? 'Onbekende student'
  const item = itemName ?? 'Item'

  switch (action) {
    case 'StudentRegistered':
      return `${student} is nieuw`
    case 'CheckedIn':
      return `${student} ingecheckt`
    case 'CheckedOut':
      return `${student} uitgecheckt`
    case 'ForcedCheckOut':
      return `${student} vertrok met materiaal`
    case 'ItemLent':
      return `${item} naar ${student}`
    case 'ItemReturned':
      return `${item} terug van ${student}`
  }
}
