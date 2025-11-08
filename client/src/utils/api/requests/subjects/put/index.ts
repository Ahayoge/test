import { Subject, SubjectValue } from '@screens/Main'
import http from '@services/http'
import { RequestConfig } from '@utils'

export type PutSubjectConfig = RequestConfig<SubjectValue>

export const putSubject = async ({ params, config }: PutSubjectConfig) =>
  await http.put<Subject>('/subjects', params, config)
