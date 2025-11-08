import { atom } from 'recoil'

import { ISection } from '@screens/Subject/types/section.types.ts'
import { IPaginatedItems } from '@types'

export interface ISectionState extends IPaginatedItems<ISection> {
  loaded: boolean
}

const sectionAtom = atom<ISectionState>({
  key: 'section',
  default: {
    loaded: false,
    data: [],
  },
})

export default sectionAtom
