import { RequestConfig } from '@utils'
import http from '@services/http'

interface PutPasswordChangeParams {
  email: string
  oldPassword: string
  newPassword: string
}

export type PutPasswordChangeParamsConfig = RequestConfig<PutPasswordChangeParams>

export const putPasswordChange = async ({
  params,
  config,
}: PutPasswordChangeParamsConfig) =>
  await http.put('/account/password/change', params, config)
