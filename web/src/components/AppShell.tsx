import type { ReactNode } from 'react'
import { NavLink } from 'react-router'
import { BrandLogo } from './BrandLogo'
import { Clock } from './Clock'
import './app-shell.css'

interface AppShellProps {
  /** Rechts in de bovenbalk, bv. de vrijwilliger van dienst */
  actions?: ReactNode
  /** "fit": de pagina vult precies het scherm (balie). "scroll": gewone pagina (logboek). */
  layout?: 'fit' | 'scroll'
  children: ReactNode
}

const navClass = ({ isActive }: { isActive: boolean }) => `topbar__link${isActive ? ' is-active' : ''}`

export function AppShell({ actions, layout = 'scroll', children }: AppShellProps) {
  return (
    <div className={`shell shell--${layout}`}>
      <header className="topbar">
        <BrandLogo />

        <nav className="topbar__nav" aria-label="Hoofdmenu">
          <NavLink to="/balie" className={navClass}>
            Balie
          </NavLink>
          <NavLink to="/logboek" className={navClass}>
            Logboek
          </NavLink>
        </nav>

        <div className="topbar__end">
          <Clock />
          {actions}
        </div>
      </header>

      <main className="shell__main">{children}</main>
    </div>
  )
}
