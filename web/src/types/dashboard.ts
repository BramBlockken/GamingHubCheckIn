export type ItemType = 'Headset' | 'Mouse' | 'Keyboard' | 'Controller' | 'Other'
export type ItemStatus = 'Available' | 'Lent' | 'Missing' | 'Inactive'
export type ActivityAction =
  | 'StudentRegistered'
  | 'CheckedIn'
  | 'CheckedOut'
  | 'ForcedCheckOut'
  | 'ItemLent'
  | 'ItemReturned'

export interface DashboardStats {
  checkedIn: number
  itemsLent: number
  itemsAvailable: number
  itemsMissing: number
}

export interface LoanedItem {
  itemId: number
  name: string
  type: ItemType
  loanedAt: string
}

export interface ActiveSession {
  sessionId: number
  studentName: string
  checkedInAt: string
  items: LoanedItem[]
}

export interface ItemStatusModel {
  id: number
  name: string
  type: ItemType
  status: ItemStatus
  lentTo: string | null
  lentSince: string | null
}

export interface Shift {
  id: number
  volunteerName: string
  startedAt: string
}

export interface ActivityEntry {
  id: number
  occurredAt: string
  action: ActivityAction
  studentName: string | null
  itemName: string | null
  volunteerName: string | null
}

export interface DashboardOverview {
  currentShift: Shift | null
  stats: DashboardStats
  activeSessions: ActiveSession[]
  items: ItemStatusModel[]
  recentActivity: ActivityEntry[]
}
