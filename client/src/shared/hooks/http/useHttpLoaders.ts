import { useQuery } from '@tanstack/react-query'

interface IProps<T> {
  queryKey: string
  queryFn: () => Promise<T[]>
}

export const useHttpLoaders = <T>(props: IProps<T>) => {
  const { isSuccess, isPending, isError, data, error } = useQuery({
    queryKey: [props.queryKey],
    queryFn: props.queryFn,
  })

  return {
    isSuccess,
    isPending,
    isError,
    data,
    error,
  }
}
