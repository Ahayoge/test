import { QuerySettings } from '../../api';
import { useQuery } from '@tanstack/react-query';
import { getWarmSubjects } from '../../requests/warmSubject/get';

export const useGetWarmSubjectsQuery = (settings?: QuerySettings<typeof getWarmSubjects>) =>
  useQuery({
    queryKey: ['getSubjects', settings?.config],
    queryFn: () => getWarmSubjects({ config: settings?.config }),
    ...settings?.options
  });
