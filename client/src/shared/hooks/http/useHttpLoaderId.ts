import { useQuery } from '@tanstack/react-query'
import { Primitive } from '@types'

export interface EntityWithId extends Record<string, any> {
  id: Primitive
}

interface IProps<T extends EntityWithId> {
  queryKey: string
  entityId: T['id'] | undefined
  queryFn: (id: T['id']) => Promise<T>
}

export const useHttpLoaderId = <T extends EntityWithId>(props: IProps<T>) => {
  const { isSuccess, isPending, isError, data, error } = useQuery({
    queryKey: [props.queryKey, props.entityId],
    queryFn: () => props.queryFn(props.entityId),
  })

  return {
    isSuccess,
    isPending,
    isError,
    data,
    error,
  }
}
