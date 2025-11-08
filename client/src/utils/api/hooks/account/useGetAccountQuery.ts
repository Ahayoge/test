import { getAccount } from '../../requests/account/getAccount.ts'
import { useQuery } from '@tanstack/react-query'

export const useGetAccountQuery = () =>
  useQuery({
    queryKey: ['getAccount'],
    queryFn: () => getAccount(),
  })
