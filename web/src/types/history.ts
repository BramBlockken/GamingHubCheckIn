import type { ItemType } from './dashboard'

export type LoanStatus = 'Open' | 'Returned' | 'Missing'

export interface LoanHistory {
  loanId: number
  itemName: string
  itemType: ItemType
  studentName: string
  loanedAt: string
  returnedAt: string | null
  status: LoanStatus
  lentBy: string | null
  returnedTo: string | null
}

export interface ShiftSummary {
  id: number
  volunteerName: string
  startedAt: string
  endedAt: string | null
  actionCount: number
  loanCount: number
}
