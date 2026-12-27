import { Navigate, Route, Routes } from 'react-router'
import { DemoBar } from './components/DemoBar'
import { DashboardPage } from './features/dashboard/DashboardPage'
import { LogbookPage } from './features/logbook/LogbookPage'

// Wordt bij het bouwen van de openbare demo aangezet (zie Dockerfile)
const isDemo = import.meta.env.VITE_DEMO === 'true'

export default function App() {
  if (!isDemo) return <Pages />

  return (
    <div className="demo-layout">
      <DemoBar />
      <div className="demo-layout__app">
        <Pages />
      </div>
    </div>
  )
}

function Pages() {
  return (
    <Routes>
      <Route path="/balie" element={<DashboardPage />} />
      <Route path="/dashboard" element={<Navigate to="/balie" replace />} />
      <Route path="/logboek" element={<LogbookPage />} />
      <Route path="*" element={<Navigate to="/balie" replace />} />
    </Routes>
  )
}
