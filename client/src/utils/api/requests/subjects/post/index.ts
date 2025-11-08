import { Subject, SubjectValue } from '@screens/Main/Main.types.ts'
import http from '@services/http'
import { RequestConfig } from '@utils'

export type PostSendObjectParamsConfig = RequestConfig<SubjectValue>

export const posSubject = async ({ params, config }: PostSendObjectParamsConfig) =>
  await http.post<Subject>(`/subjects`, params, config)
