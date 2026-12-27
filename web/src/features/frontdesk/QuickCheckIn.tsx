import { useDeferredValue, useEffect, useRef, useState, type KeyboardEvent } from 'react'
import { useQuery } from '@tanstack/react-query'
import { Search, UserPlus } from 'lucide-react'
import { apiGet } from '../../lib/api'
import { formatShortDate } from '../../lib/format'
import type { StudentSearchResult } from '../../types/student'
import { useFrontDesk } from './useFrontDesk'
import './frontdesk.css'

type Option =
  | { kind: 'existing'; student: StudentSearchResult; disabled: boolean }
  | { kind: 'new'; name: string; disabled: false }

interface QuickCheckInProps {
  /** Na het inchecken: zo kan het dashboard meteen vragen welk materiaal de student meeneemt */
  onCheckedIn: (sessionId: number, studentName: string) => void
}

/**
 * De snelste weg aan de balie: naam typen, Enter, klaar.
 * Bestaande studenten verschijnen terwijl je typt; bestaat de naam nog niet, dan wordt hij aangemaakt.
 */
export function QuickCheckIn({ onCheckedIn }: QuickCheckInProps) {
  const [term, setTerm] = useState('')
  const [isOpen, setIsOpen] = useState(false)
  const [highlighted, setHighlighted] = useState(0)
  const inputRef = useRef<HTMLInputElement>(null)
  const { checkIn } = useFrontDesk()

  const typedName = term.trim()
  const deferredTerm = useDeferredValue(typedName)

  const students = useQuery({
    queryKey: ['students', deferredTerm],
    queryFn: ({ signal }) =>
      apiGet<StudentSearchResult[]>(`/api/students?search=${encodeURIComponent(deferredTerm)}`, signal),
    enabled: isOpen,
    placeholderData: (previous) => previous,
  })

  // "/" vanuit eender waar op de pagina: meteen typen
  useEffect(() => {
    const handler = (event: globalThis.KeyboardEvent) => {
      const target = event.target as HTMLElement
      const isTyping = target.tagName === 'INPUT' || target.tagName === 'TEXTAREA'
      if (event.key === '/' && !isTyping) {
        event.preventDefault()
        inputRef.current?.focus()
      }
    }
    window.addEventListener('keydown', handler)
    return () => window.removeEventListener('keydown', handler)
  }, [])

  const results = students.data ?? []
  const exactMatch = results.some((s) => s.fullName.toLowerCase() === typedName.toLowerCase())

  const options: Option[] = [
    ...results.map((student): Option => ({ kind: 'existing', student, disabled: student.isCheckedIn })),
    ...(typedName && !exactMatch ? [{ kind: 'new', name: typedName, disabled: false } as const] : []),
  ]
  const selectable = options.filter((o) => !o.disabled)
  const activeOption = selectable[Math.min(highlighted, selectable.length - 1)]

  const select = (option: Option) => {
    if (option.disabled || checkIn.isPending) return

    const name = option.kind === 'existing' ? option.student.fullName : option.name
    const variables =
      option.kind === 'existing'
        ? { studentId: option.student.id, displayName: name }
        : { fullName: name, displayName: name }

    checkIn.mutate(variables, {
      onSuccess: ({ sessionId }) => {
        setTerm('')
        setIsOpen(false)
        inputRef.current?.blur()
        onCheckedIn(sessionId, name)
      },
    })
  }

  const handleKeyDown = (event: KeyboardEvent<HTMLInputElement>) => {
    if (event.key === 'ArrowDown') {
      event.preventDefault()
      setIsOpen(true)
      setHighlighted((i) => Math.min(i + 1, selectable.length - 1))
    } else if (event.key === 'ArrowUp') {
      event.preventDefault()
      setHighlighted((i) => Math.max(i - 1, 0))
    } else if (event.key === 'Enter' && activeOption && typedName) {
      event.preventDefault()
      select(activeOption)
    } else if (event.key === 'Escape') {
      setTerm('')
      setIsOpen(false)
    }
  }

  const showDropdown = isOpen && (options.length > 0 || students.isFetching)

  return (
    <section className="checkin" aria-label="Student inchecken">
      <div className="checkin__box">
        <div className="checkin__control">
          <Search size={22} aria-hidden />
          <label htmlFor="checkin-input" className="visually-hidden">
            Naam van de student
          </label>
          <input
            id="checkin-input"
            ref={inputRef}
            type="text"
            value={term}
            onChange={(e) => {
              setTerm(e.target.value)
              setHighlighted(0)
              setIsOpen(true)
            }}
            onFocus={() => setIsOpen(true)}
            onBlur={() => setIsOpen(false)}
            onKeyDown={handleKeyDown}
            placeholder="Inchecken: typ een naam"
            autoComplete="off"
            maxLength={100}
            role="combobox"
            aria-expanded={showDropdown}
            aria-controls="checkin-options"
            disabled={checkIn.isPending}
          />
          {!isOpen && <kbd aria-hidden>/</kbd>}
        </div>

        {showDropdown && (
          <ul id="checkin-options" className="checkin__options" role="listbox">
            {!typedName && results.length > 0 && <li className="checkin__heading">Recent langs geweest</li>}

            {options.map((option) => {
              const isActive = option === activeOption
              const key = option.kind === 'existing' ? `s-${option.student.id}` : 'new'
              return (
                <li
                  key={key}
                  role="option"
                  aria-selected={isActive}
                  aria-disabled={option.disabled}
                  className={[
                    'checkin__option',
                    isActive ? 'is-active' : '',
                    option.disabled ? 'is-disabled' : '',
                    option.kind === 'new' ? 'is-new' : '',
                  ].join(' ')}
                  // mousedown i.p.v. click: anders verliest het invoerveld eerst de focus en sluit de lijst
                  onMouseDown={(e) => {
                    e.preventDefault()
                    select(option)
                  }}
                >
                  {option.kind === 'existing' ? (
                    <>
                      <span className="checkin__name">{option.student.fullName}</span>
                      <span className="checkin__meta">
                        {option.student.isCheckedIn ? 'is al binnen' : `laatst op ${formatShortDate(option.student.lastSeenAt)}`}
                      </span>
                    </>
                  ) : (
                    <>
                      <span className="checkin__name">
                        <UserPlus size={17} aria-hidden />
                        {option.name}
                      </span>
                      <span className="checkin__meta">nieuwe student, inchecken</span>
                    </>
                  )}
                  {isActive && !option.disabled && <kbd className="checkin__enter">Enter</kbd>}
                </li>
              )
            })}
          </ul>
        )}
      </div>
    </section>
  )
}
