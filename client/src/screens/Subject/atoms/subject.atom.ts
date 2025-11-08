import { atom } from 'recoil'

import { ISubject } from '@screens/Subject/types/subject.types.ts'

export interface ISubjectState extends ISubject {
  loaded: boolean
}

const subjectAtom = atom<ISubjectState>({
  key: 'subject',
  default: {
    loaded: false,
    id: '',
    name: '',
    description: '',
    region: '',
    correctionFactor: 0,
    totalArea: 0,
    customer: '',
    createdAt: '',
  },
})

export default subjectAtom
