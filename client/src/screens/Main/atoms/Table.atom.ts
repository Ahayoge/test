import { atom } from 'recoil'

import { Subject } from '@screens/Main/Main.types.ts'

export const subjectsTableAtom = atom<Subject[]>({
  key: 'tableAtom',
  default: [],
})
