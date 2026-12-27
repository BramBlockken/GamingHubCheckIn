import { Gamepad2, Headphones, Keyboard, Mouse, Package, type LucideIcon } from 'lucide-react'
import type { ItemType } from '../../types/dashboard'

export const itemTypeInfo: Record<ItemType, { label: string; icon: LucideIcon }> = {
  Headset: { label: 'Headsets', icon: Headphones },
  Mouse: { label: 'Muizen', icon: Mouse },
  Keyboard: { label: 'Keyboards', icon: Keyboard },
  Controller: { label: 'Controllers', icon: Gamepad2 },
  Other: { label: 'Overig', icon: Package },
}

export const itemTypeOrder: ItemType[] = ['Headset', 'Mouse', 'Keyboard', 'Controller', 'Other']

/** "Headset 03" → "03" */
export function itemNumber(name: string): string {
  return name.split(' ').at(-1) ?? name
}
