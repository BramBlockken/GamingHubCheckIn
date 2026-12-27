import { useState, type FormEvent } from 'react'
import { ArrowRight, UserRound } from 'lucide-react'
import { Link } from 'react-router'
import { Clock } from '../../components/Clock'
import { loadRecentVolunteers, rememberVolunteer } from './recentVolunteers'
import { useStartShift } from './useShift'
import './shift.css'

/** Eerste scherm van de dag: wie staat er achter de balie? */
export function ShiftStartScreen() {
  const [name, setName] = useState('')
  const [recent] = useState(loadRecentVolunteers)
  const startShift = useStartShift()

  const start = (volunteerName: string) => {
    const trimmed = volunteerName.trim()
    if (!trimmed) return
    startShift.mutate(trimmed, { onSuccess: () => rememberVolunteer(trimmed) })
  }

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    start(name)
  }

  return (
    <div className="start">
      <header className="start__top">
        <Clock showDate />
      </header>

      <main className="start__main">
        <p className="start__brand">
          <span className="start__brand-name">Gaming Hub</span>
          <span className="start__brand-place">PXL Hasselt</span>
        </p>

        <div className="start__content">
          <h1 className="start__title">Wie staat er achter de balie?</h1>
          <p className="start__text">
            Alles wat je vandaag uitleent en terugneemt, komt op jouw naam in het logboek.
          </p>

          <form className="start__form" onSubmit={handleSubmit}>
            <label className="visually-hidden" htmlFor="volunteer-name">
              Jouw naam
            </label>
            <div className="start__input">
              <UserRound size={22} aria-hidden />
              <input
                id="volunteer-name"
                type="text"
                value={name}
                onChange={(e) => setName(e.target.value)}
                placeholder="Jouw naam"
                autoComplete="name"
                maxLength={100}
                autoFocus
                required
              />
            </div>
            <button type="submit" className="btn btn--primary btn--lg" disabled={startShift.isPending || !name.trim()}>
              {startShift.isPending ? 'Bezig…' : 'Permanentie starten'}
            </button>
          </form>

          {startShift.isError && <p className="field__error">{startShift.error.message}</p>}

          {recent.length > 0 && (
            <div className="start__recent">
              <span className="start__recent-label">Of ga verder als</span>
              {recent.map((volunteer) => (
                <button
                  key={volunteer}
                  type="button"
                  className="start__person"
                  onClick={() => start(volunteer)}
                  disabled={startShift.isPending}
                >
                  {volunteer}
                </button>
              ))}
            </div>
          )}
        </div>
      </main>

      <footer className="start__footer">
        <Link to="/logboek" className="text-link">
          Logboek bekijken <ArrowRight size={14} aria-hidden />
        </Link>
      </footer>
    </div>
  )
}
