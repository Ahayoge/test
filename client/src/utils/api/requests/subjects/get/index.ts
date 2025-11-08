import { Subject } from '@screens/Main/Main.types.ts'
import http from '@services/http'
import { RequestConfig } from '@utils'

type GetSubjectsConfig = RequestConfig | void

export const getSubjects = async (requestConfig?: GetSubjectsConfig) =>
  await http.get<Subject[]>('/subjects', requestConfig?.config)
