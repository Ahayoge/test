import { useSetRecoilState } from 'recoil'
import knownConsumersAtom from '@screens/Subject/atoms/knownConsumers.atom.ts'
import { useEffect } from 'react'
import { useDebounce } from '@screens/Main'
import { useParams } from 'react-router-dom'
import { useKnownInfinityQuery } from '@utils'

export const useInfinityQueryConsumers = (knownConsumerTitle: string) => {
  const { id } = useParams()
  const setKnownConsumers = useSetRecoilState(knownConsumersAtom)

  const debounce = useDebounce(knownConsumerTitle, 400)
  const { data, fetchNextPage, hasNextPage, isFetching } = useKnownInfinityQuery(
    id!,
    debounce
  )

  useEffect(() => {
    if (data) {
      setKnownConsumers((prev) => ({
        ...prev,
        items: data,
        loaded: true,
      }))
    }
  }, [data])

  const consumersName = data?.flatMap((item) => item.name)

  return {
    consumersName,
    fetchNextPage,
    hasNextPage,
    isFetching,
  }
}
