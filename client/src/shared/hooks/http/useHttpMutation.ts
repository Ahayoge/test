import { useMutation } from '@tanstack/react-query'

interface IProps<T> {
  mutationFn: () => Promise<T>
}

export const useHttpMutation = <T>(props: IProps<T>) => {
  const { isPending, isError, error, isSuccess, data, mutate } = useMutation({
    mutationFn: () => props.mutationFn(),
  })

  return {
    isPending,
    isSuccess,
    isError,
    error,
    data,
    mutate,
  }
}
