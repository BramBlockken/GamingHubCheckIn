import { PackageOpen } from 'lucide-react'
import { EmptyState, type Tone } from '../../components/ui/primitives'
import { formatDateTime, formatSpan, formatTime } from '../../lib/format'
import type { LoanHistory, LoanStatus } from '../../types/history'
import { itemTypeInfo } from '../dashboard/itemTypes'

const status: Record<LoanStatus, { label: string; tone: Tone }> = {
  Open: { label: 'Nog weg', tone: 'lent' },
  Returned: { label: 'Terug', tone: 'ok' },
  Missing: { label: 'Vermist', tone: 'missing' },
}

export function LoansTable({ loans }: { loans: LoanHistory[] }) {
  if (loans.length === 0) {
    return (
      <EmptyState
        icon={PackageOpen}
        title="Geen uitleningen gevonden"
        description="Kies een andere periode of permanentie, of zoek op een andere naam."
      />
    )
  }

  return (
    <div className="table-wrap">
      <table className="table">
        <thead>
          <tr>
            <th scope="col">Item</th>
            <th scope="col">Student</th>
            <th scope="col">Meegegeven</th>
            <th scope="col">Teruggebracht</th>
            <th scope="col">Gaf het mee</th>
            <th scope="col">Nam het terug</th>
          </tr>
        </thead>
        <tbody>
          {loans.map((loan) => {
            const Icon = itemTypeInfo[loan.itemType].icon
            const { label, tone } = status[loan.status]
            return (
              <tr key={loan.loanId} className={`tone-${tone}`}>
                <td>
                  <span className="table__item">
                    <Icon size={16} aria-hidden />
                    {loan.itemName}
                  </span>
                </td>
                <td className="table__name">{loan.studentName}</td>
                <td className="table__num">{formatDateTime(loan.loanedAt)}</td>
                <td className="table__num">
                  {loan.returnedAt ? (
                    <>
                      {formatTime(loan.returnedAt)}
                      <span className="table__faint"> na {formatSpan(loan.loanedAt, loan.returnedAt)}</span>
                    </>
                  ) : (
                    <span className="table__status">{label}</span>
                  )}
                </td>
                <td>{loan.lentBy ?? <span className="table__faint">onbekend</span>}</td>
                <td>{loan.returnedTo ?? <span className="table__faint">nog niet</span>}</td>
              </tr>
            )
          })}
        </tbody>
      </table>
    </div>
  )
}
