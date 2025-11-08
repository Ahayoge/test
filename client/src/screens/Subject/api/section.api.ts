import http from '@services/http'
import {
  ICreateSectionDTO,
  ICreateSectionResponse,
  ISection,
  IUpdateSectionDTO,
  IUpdateSectionResponse,
} from '@screens/Subject/types/section.types.ts'

const getSections = async (subjectId: string | undefined) => {
  const response = await http.get<ISection[]>(`/sections/${subjectId}`)
  return response.data
}

const createSection = async (dto: ICreateSectionDTO) => {
  const response = await http.post<ICreateSectionResponse>('/sections', dto)
  return response.data
}

const updateSection = async (dto: IUpdateSectionDTO) => {
  const response = await http.put<IUpdateSectionResponse>('/sections/section', dto)
  return response.data
}

const deleteSectionById = async (sectionId: string) => {
  const response = await http.delete<string>(`/sections/${sectionId}`)
  return response.data
}

const sectionApi = { getSections, createSection, updateSection, deleteSectionById }

export default sectionApi
