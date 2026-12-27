import { useState } from 'react'
import { RotateCcw } from 'lucide-react'
import { apiPost } from '../lib/api'
import './demo-bar.css'

/** Alleen in de openbare demo: legt uit wat je ziet en laat je opnieuw beginnen. */
export function DemoBar() {
  const [isBusy, setIsBusy] = useState(false)

  const restart = () => {
    setIsBusy(true)
    apiPost('/api/demo/reset').then(
      () => window.location.assign('/balie'),
      () => setIsBusy(false),
    )
  }

  return (
    <aside className="demo-bar" aria-label="Demo">
      <p>
        <strong>Demo</strong> met verzonnen gegevens. Alleen jij ziet wat je hier doet.
      </p>
      <div className="demo-bar__actions">
        <button type="button" onClick={restart} disabled={isBusy}>
          <RotateCcw size={14} aria-hidden />
          Opnieuw beginnen
        </button>
        <a href="https://bramblockken.com/projecten/gaminghub-checkin/">Over dit project</a>
      </div>
    </aside>
  )
}
