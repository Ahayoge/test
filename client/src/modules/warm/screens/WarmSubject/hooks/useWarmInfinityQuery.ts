import { useWarmRegionInfinityQuery } from '@utils';
import { useDebounce } from '@screens/Main';
import { UseWarmSubjectCtrlReturn } from './useWarmSubjectCtrl.ts';

export const useWarmInfinityQuery = (ctrl: UseWarmSubjectCtrlReturn) => {
  const debounceName = useDebounce(ctrl.state.region, 400);
  const { data, fetchNextPage, hasNextPage, isFetching } = useWarmRegionInfinityQuery(debounceName);
  const warmSubject = data;

  return {
    warmSubject,
    fetchNextPage,
    hasNextPage,
    isFetching
  };
};
