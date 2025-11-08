import { useSetRecoilState } from 'recoil';
import useHttpLoader from '@screens/Subject/hooks/http/useHttpLoader.ts';
import { CreateWarmSubjectRequest } from '@generatedapi';
import { warmSubjectsTableAtom } from '../atoms/warmSubject.ts';
import { warmSubjectApi } from '../api/requests';

export const useWarmSubjectAction = () => {
  const setSubjectsState = useSetRecoilState(warmSubjectsTableAtom);
  const { loading, wait } = useHttpLoader();

  const create = (dto: CreateWarmSubjectRequest) => {
    wait(warmSubjectApi.postWarmSubject(dto), (data) => {
      setSubjectsState((prev) => [...prev, data]);
    });
  };

  return { create, loading };
};
