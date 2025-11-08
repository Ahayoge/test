import { atom } from 'recoil'

import { IKnownConsumers } from '@screens/Subject/types/knownConsumers.types.ts'

export interface IKnownConsumersState extends IKnownConsumers {
  loaded: boolean
}

const knownConsumersAtom = atom<IKnownConsumersState>({
  key: 'knownConsumers',
  default: {
    loaded: false,
    items: [],
    page: 1,
    pageSize: 10,
  },
})

export default knownConsumersAtom
