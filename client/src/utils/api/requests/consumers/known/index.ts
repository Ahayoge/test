import { RequestConfig } from '@utils'
import http from '@services/http'
import { KnownConsumerModelPagedList } from '@generatedapi'

interface GetKnownParams {
  subjectId: string
  name: string
  page: number
  pageSize: number
}

export type GetKnownParamsConfig = RequestConfig<GetKnownParams>

export const getKnown = async ({ params, config }: GetKnownParamsConfig) =>
  await http.get<KnownConsumerModelPagedList>('/consumers/known', {
    params: { ...params },
    ...config,
  })
