import { RequestConfig } from '@utils'
import http from '@services/http'

interface PutAccountParams {
  email: string
  name: string
  surname: string
}

export type PutAccountParamsConfig = RequestConfig<PutAccountParams>

export const putAccount = async ({ params, config }: PutAccountParamsConfig) =>
  await http.put('/account', params, config)
