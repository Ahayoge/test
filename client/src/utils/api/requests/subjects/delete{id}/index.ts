import http from '@services/http'
import { RequestConfig } from '@utils'

interface DeleteSubjectByIdParams {
  id: string
}

export type DeleteSubjectByIdParamsConfig = RequestConfig<DeleteSubjectByIdParams>

export const deleteSubjectById = async ({
  params,
  config,
}: DeleteSubjectByIdParamsConfig) => await http.delete(`/subjects/${params.id}`, config)
