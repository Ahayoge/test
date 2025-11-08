import http from '@services/http'
import { RequestConfig } from '@utils'

interface CalculateSubjectByIdParams {
  id: string | undefined
}

export type CalculateSubjectByIdConfig = RequestConfig<CalculateSubjectByIdParams>

export const calculateSubjectById = async ({
  params,
  config,
}: CalculateSubjectByIdConfig) =>
  await http.post(`subjects/calculate/${params.id}`, config)
