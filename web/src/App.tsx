import { Navigate, Route, Routes } from 'react-router'
import { DashboardPage } from './features/dashboard/DashboardPage'
import { LogbookPage } from './features/logbook/LogbookPage'

export default function App() {
  return (
    <Routes>
      <Route path="/balie" element={<DashboardPage />} />
      <Route path="/dashboard" element={<Navigate to="/balie" replace />} />
      <Route path="/logboek" element={<LogbookPage />} />
      <Route path="*" element={<Navigate to="/balie" replace />} />
    </Routes>
  )
}
