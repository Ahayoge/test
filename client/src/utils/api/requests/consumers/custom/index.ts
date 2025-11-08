import { CreateCustomConsumerRequestModel, RequestConfig } from '@utils'
import http from '@services/http'

export type PostCustomParamsConfig = RequestConfig<CreateCustomConsumerRequestModel>

export const postCustom = async ({ params, config }: PostCustomParamsConfig) =>
  await http.post('/consumers/custom', params, config)
