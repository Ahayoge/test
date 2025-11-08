import { IConsumer } from '@screens/Subject/types/consumer.types.ts'

export interface ISection {
  id: string
  subjectId: string
  name: string
  powerLimit: number | null
  consumers: IConsumer[]
  floors: number
}

export interface ICreateSectionConsumersDTO {
  name: string
  quantity: number
  installedCapacityPerUnit: number
  cosj: number
  measureUnit: string
}

export interface ICreateSectionDTO {
  subjectId: string | undefined
  name: string
  powerLimit: number | null
  floors: number
  consumers: ICreateSectionConsumersDTO[]
}

export interface ICreateSectionResponse {
  id: string
  subjectId: string
  name: string
  powerLimit: number | null
  floors: number
}

export interface IUpdateSectionDTO {
  id: string
  name: string
  powerLimit: number | null
  floors: number
}

export interface IUpdateSectionResponse {
  id: string
  subjectId: string
  name: string
  powerLimit: number | null
  floors: number
}
