import { formatDateTime } from '../../lib/format'
import type { LoanHistory } from '../../types/history'

const statusLabels = { Open: 'Nog uitgeleend', Returned: 'Teruggebracht', Missing: 'Vermist' } as const

/** Downloadt de uitleningen als CSV (met ; als scheidingsteken, zodat Excel in België het meteen goed opent). */
export function downloadLoansCsv(loans: LoanHistory[], fileName: string): void {
  const header = ['Item', 'Student', 'Uitgeleend', 'Teruggebracht', 'Status', 'Uitgeleend door', 'Teruggenomen door']

  const rows = loans.map((loan) => [
    loan.itemName,
    loan.studentName,
    formatDateTime(loan.loanedAt),
    loan.returnedAt ? formatDateTime(loan.returnedAt) : '',
    statusLabels[loan.status],
    loan.lentBy ?? '',
    loan.returnedTo ?? '',
  ])

  const escape = (value: string) => (/[;"\n]/.test(value) ? `"${value.replace(/"/g, '""')}"` : value)
  const csv = [header, ...rows].map((row) => row.map(escape).join(';')).join('\r\n')

  // BOM vooraan, zodat Excel de accenten (é, ë...) correct toont
  const blob = new Blob(['﻿' + csv], { type: 'text/csv;charset=utf-8' })
  const url = URL.createObjectURL(blob)

  const link = document.createElement('a')
  link.href = url
  link.download = fileName
  link.click()

  URL.revokeObjectURL(url)
}
