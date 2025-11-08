import { ISubject } from '@screens/Subject/types/subject.types.ts'
import http from '@services/http'

const getSubjectById = async (id: string | undefined) => {
  const response = await http.get<ISubject>(`/subjects/${id}`)
  return response.data
}

const subjectApi = {
  getSubjectById,
}

export default subjectApi
