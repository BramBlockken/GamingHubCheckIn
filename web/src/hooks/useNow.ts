import { useEffect, useState } from 'react'

/** Geeft de huidige tijd terug en ververst die regelmatig, zodat "1u 05m" vanzelf oploopt. */
export function useNow(intervalMs = 30_000): number {
  const [now, setNow] = useState(() => Date.now())

  useEffect(() => {
    const id = setInterval(() => setNow(Date.now()), intervalMs)
    return () => clearInterval(id)
  }, [intervalMs])

  return now
}