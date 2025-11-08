import { InfinityQuerySettings } from '@utils'
import { getLicense, GetLicenseParamsConfig } from '../../requests/license/get'
import { keepPreviousData, useInfiniteQuery } from '@tanstack/react-query'

export const useGetLicenseQuery = (
  email: string,
  settings?: InfinityQuerySettings<GetLicenseParamsConfig>
) =>
  useInfiniteQuery({
    queryKey: ['getLicense', email],
    queryFn: ({ pageParam = 0 }) =>
      getLicense({
        params: {
          email: email,
          page: pageParam,
          pageSize: 10,
        },
        config: settings?.config,
      }),
    initialPageParam: 1,
    getNextPageParam: (lastPage, allPages) =>
      lastPage.data.items.length ? allPages.length + 1 : undefined,
    placeholderData: keepPreviousData,
    select: (result) => result.pages.flatMap((page) => page.data.items),
  })
