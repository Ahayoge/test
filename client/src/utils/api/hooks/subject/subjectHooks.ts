import { keepPreviousData, useMutation } from '@tanstack/react-query';
import { useQuery } from '@tanstack/react-query';
import { useInfiniteQuery } from '@tanstack/react-query';
import {
  calculateSubjectById,
  CalculateSubjectByIdConfig,
  putSubject,
  PutSubjectConfig
} from '@utils';
import { getSubjectById, QuerySettings } from '@utils';
import { getSubjects } from '@utils';
import { getRegion, InfinityQuerySettings } from '@utils';
import { deleteSubjectById, DeleteSubjectByIdParamsConfig } from '@utils';
import { posSubject, PostSendObjectParamsConfig } from '@utils';

import { MutationSettings } from '../../api.ts';

const REQUEST_PAGE_LIMIT = 10;

export const useDeleteSubjectMutation = (
  settings?: MutationSettings<DeleteSubjectByIdParamsConfig, typeof deleteSubjectById>
) =>
  useMutation({
    mutationKey: ['deleteSubject'],
    mutationFn: ({ params, config }) =>
      deleteSubjectById({ params, config: { ...settings?.config, ...config } }),
    ...settings?.options
  });

export const useGetSubjectByIdQuery = (
  id: string,
  settings?: QuerySettings<typeof getSubjectById>
) =>
  useQuery({
    queryKey: ['getSubjectById', id, settings?.config],
    queryFn: () => getSubjectById({ params: { id }, config: settings?.config }),
    ...settings?.options
  });

export const useGetSubjectsQuery = (settings?: QuerySettings<typeof getSubjects>) =>
  useQuery({
    queryKey: ['getSubjects', settings?.config],
    queryFn: () => getSubjects({ config: settings?.config }),
    ...settings?.options
  });

export const usePostSubjectMutation = (
  settings?: MutationSettings<PostSendObjectParamsConfig, typeof posSubject>
) =>
  useMutation({
    mutationKey: ['sendSubject'],
    mutationFn: ({ params, config }) =>
      posSubject({ params, config: { ...settings?.config, ...config } }),
    ...settings?.options
  });

export const usePutSubjectMutation = (
  settings?: MutationSettings<PutSubjectConfig, typeof putSubject>
) =>
  useMutation({
    mutationKey: ['putSubject'],
    mutationFn: ({ params, config }) => putSubject({ params, config: settings?.config, ...config }),
    ...settings?.options
  });

export const useRegionInfinityQuery = (
  inputValue?: string,
  settings?: InfinityQuerySettings<typeof getRegion>
) =>
  useInfiniteQuery({
    queryKey: ['getRegion', settings?.config, inputValue],
    queryFn: ({ pageParam = 0 }) =>
      getRegion({
        params: {
          page: pageParam,
          pageSize: REQUEST_PAGE_LIMIT,
          name: inputValue
        },
        config: settings?.config
      }),
    initialPageParam: 1,
    getNextPageParam: (lastPage, allPages) => {
      return lastPage.data.items.length ? allPages.length + 1 : undefined;
    },
    select: (result) => {
      return result.pages.flatMap((page) => page.data.items);
    },
    placeholderData: keepPreviousData
  });

export const useCalculateMutation = (
  settings?: MutationSettings<CalculateSubjectByIdConfig, typeof calculateSubjectById>
) =>
  useMutation({
    mutationKey: ['calculateSubject'],
    mutationFn: ({ params, config }) =>
      calculateSubjectById({ params, config: settings?.config, ...config }),
    ...settings?.options
  });
