import {
  IConsumer,
  ICreateConsumerDTO,
  IUpdateConsumerDTO,
} from '@screens/Subject/types/consumer.types.ts'
import http from '@services/http'
import { CopyConsumerRequest, KnownConsumerModelPagedList } from '@generatedapi'

const getKnownConsumers = async (
  name?: string,
  page?: number,
  pageSize?: number,
  subjectId?: string
) => {
  const response = await http.get<KnownConsumerModelPagedList>(
    `/consumers/known?name=${name}&page=${page}&pageSize=${pageSize}&subjectId=${subjectId}`
  )
  return response.data
}

const getConsumerById = async (consumerId: string) => {
  const response = await http.get<IConsumer>(`/consumers/${consumerId}`)
  return response.data
}

const deleteConsumerById = async (consumerId: string) => {
  const response = await http.delete<string>(`/consumers/${consumerId}`)
  return response.data
}

const createConsumer = async (dto: ICreateConsumerDTO) => {
  const response = await http.post<IConsumer>('/consumers', dto)
  return response.data
}

const updateConsumer = async (dto: IUpdateConsumerDTO) => {
  const response = await http.put<IConsumer>('/consumers', dto)
  return response.data
}

const copyConsumer = async (dto: CopyConsumerRequest) => {
  const response = await http.post('/consumers/copy', dto)
  return response.data
}

const consumerApi = {
  knownConsumers: {
    getKnownConsumers,
  },
  consumer: {
    getConsumerById,
    deleteConsumerById,
    createConsumer,
    updateConsumer,
    copyConsumer,
  },
}

export default consumerApi
