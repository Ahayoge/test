import { atom } from 'recoil'

import { SubjectValue } from '@screens/Main/Main.types.ts'

export const initialValue: SubjectValue = {
  name: '',
  description: '',
  region: '',
  correctionFactor: 0.81,
  totalArea: 100.5,
  customer: '',
}

export const mainAtom = atom<SubjectValue>({
  key: 'formSubject',
  default: initialValue,
})
