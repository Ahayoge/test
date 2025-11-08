import { Subject } from '@screens/Main/Main.types.ts'
import http from '@services/http'
import { RequestConfig } from '@utils'

interface GetSubjectByIdParams {
  id: string
}

export type GetSubjectByIdParamsConfig = RequestConfig<GetSubjectByIdParams>

export const getSubjectById = async ({ params, config }: GetSubjectByIdParamsConfig) =>
  await http.get<Subject>(`/subjects/${params.id}`, config)
