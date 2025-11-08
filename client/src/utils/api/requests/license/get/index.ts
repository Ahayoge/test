import { RequestConfig } from '@utils'
import http from '@services/http'
import { UserLicenseModelPagedList } from '@generatedapi'

interface GetLicenseParams {
  email: string
  page: number
  pageSize: number
}

export type GetLicenseParamsConfig = RequestConfig<GetLicenseParams>

export const getLicense = async ({ params, config }: GetLicenseParamsConfig) =>
  await http.get<UserLicenseModelPagedList>('/license', {
    params: { ...params },
    ...config,
  })
