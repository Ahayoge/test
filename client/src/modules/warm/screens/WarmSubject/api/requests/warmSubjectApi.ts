import { CreateWarmSubjectRequest } from '@generatedapi';
import http from '@services/http';
import { RequestConfig } from '@utils';

interface ResponseGetRegion {
  name: string;
  state: number;
  temperature: string;
}

export interface GetRegionsParams {
  page: number;
  pageSize: number;
  name?: string;
}

export type GetRegionParamsConfig = RequestConfig<GetRegionsParams>;

const postWarmSubject = async (dto: CreateWarmSubjectRequest) => {
  const response = await http.post('warm-subjects', dto);
  return response.data;
};

export const getWarmRegion = async ({ params, config }: GetRegionParamsConfig) =>
  await http.get<ResponseGetRegion[]>(`/subjects/regions`, {
    params: { ...params },
    ...config
  });

export const warmSubjectApi = {
  postWarmSubject,
  getWarmRegion
};
