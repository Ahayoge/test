import http from '@services/http'
import { IKnownConsumers } from '@screens/Subject/types/knownConsumers.types.ts'

export const customConsumerApi = {
  getConsumersGroups: async (page: number, pageSize: number, name?: string) => {
    return await http.get<IKnownConsumers>(
      `/consumers/groups?name=${name}&page=${page}&pageSize=${pageSize}`
    )
  },
}
