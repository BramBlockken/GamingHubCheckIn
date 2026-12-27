// Onthoudt de laatste namen op dit toestel, zodat een vaste vrijwilliger met één klik kan starten.
// localStorage kan ontbreken of geblokkeerd zijn: dan werkt alles gewoon zonder deze lijst.

const STORAGE_KEY = 'gaminghub.recentVolunteers'
const MAX_NAMES = 5

export function loadRecentVolunteers(): string[] {
  try {
    const raw = window.localStorage.getItem(STORAGE_KEY)
    const parsed: unknown = raw ? JSON.parse(raw) : []
    return Array.isArray(parsed) ? parsed.filter((n): n is string => typeof n === 'string') : []
  } catch {
    return []
  }
}

export function rememberVolunteer(name: string): void {
  try {
    const names = [name, ...loadRecentVolunteers().filter((n) => n.toLowerCase() !== name.toLowerCase())]
    window.localStorage.setItem(STORAGE_KEY, JSON.stringify(names.slice(0, MAX_NAMES)))
  } catch {
    // Niet erg: dan onthouden we de naam gewoon niet
  }
}
