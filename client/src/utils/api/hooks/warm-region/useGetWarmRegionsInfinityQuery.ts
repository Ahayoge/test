import { InfinityQuerySettings } from '@utils';
import { getWarmRegion } from '../../requests/warmRegion/warm-regions';
import { keepPreviousData, useInfiniteQuery } from '@tanstack/react-query';

const REQUEST_PAGE_LIMIT = 10;

export const useWarmRegionInfinityQuery = (
  inputValue?: string,
  settings?: InfinityQuerySettings<typeof getWarmRegion>
) =>
  useInfiniteQuery({
    queryKey: ['getWarmRegion', settings?.config, inputValue],
    queryFn: ({ pageParam = 0 }) =>
      getWarmRegion({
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

// import { keepPreviousData, useInfiniteQuery } from '@tanstack/react-query';
// import { InfinityQuerySettings, getKnown } from '@utils';
//
// const REQUEST_PAGE_LIMIT = 10;
//
// export const useKnownInfinityQuery = (
//   subjectId: string,
//   inputValue: string,
//   settings?: InfinityQuerySettings<typeof getKnown>
// ) =>
//   useInfiniteQuery({
//     queryKey: ['known', inputValue, subjectId],
//     queryFn: ({ pageParam = 0 }) =>
//       getKnown({
//         params: {
//           subjectId: subjectId,
//           name: inputValue,
//           page: pageParam,
//           pageSize: REQUEST_PAGE_LIMIT
//         },
//         config: settings?.config
//       }),
//     initialPageParam: 1,
//     getNextPageParam: (lastPage, allPages) => {
//       return lastPage.data.items.length ? allPages.length + 1 : undefined;
//     },
//     select: (result) => {
//       return result.pages.flatMap((page) => page.data.items);
//     },
//     placeholderData: keepPreviousData
//   });
