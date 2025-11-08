import { atom } from 'recoil';
import { WarmSubjectModel } from '@generatedapi';

export const warmSubjectsTableAtom = atom<WarmSubjectModel[]>({
  key: 'warmTableAtom',
  default: []
});
