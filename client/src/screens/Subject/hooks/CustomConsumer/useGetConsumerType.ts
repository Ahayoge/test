import { keepPreviousData, useInfiniteQuery } from '@tanstack/react-query'
import { customConsumerApi } from '@screens/Subject/api'
import { useDebounce } from '@screens/Main'
import { useCustomConsumerCtrl } from '@screens/Subject/hooks/CustomConsumer/useCustomConsumerCtrl.ts'

export const useGetConsumerType = () => {
  const ctrl = useCustomConsumerCtrl()

  const useConsumerTypeInfinityQuery = (inputValue?: string) =>
    useInfiniteQuery({
      queryKey: ['consumerType', inputValue],
      queryFn: ({ pageParam = 0 }) =>
        customConsumerApi.getConsumersGroups(pageParam, 10, inputValue),
      initialPageParam: 1,
      getNextPageParam: (lastPage, allPages) => {
        return lastPage.data.items.length ? allPages.length + 1 : undefined
      },
      select: (result) => {
        return result.pages.flatMap((page) => page.data.items)
      },
      placeholderData: keepPreviousData,
    })

  const debounce = useDebounce(ctrl.state.consumerType, 400)

  const { data, fetchNextPage, hasNextPage, isFetching } =
    useConsumerTypeInfinityQuery(debounce)

  const consumerGroup = data?.map((item) => item.consumerGroup)

  return {
    data,
    fetchNextPage,
    hasNextPage,
    isFetching,
    consumerGroup,
  }
}
