import http from '@services/http';
import { RequestConfig } from '@utils';
import { RegionModelPagedList } from '@generatedapi';

export interface GetRegionsParams {
  page: number;
  pageSize: number;
  name?: string;
}

export type GetRegionParamsConfig = RequestConfig<GetRegionsParams>;

export const getRegion = async ({ params, config }: GetRegionParamsConfig) =>
  await http.get<RegionModelPagedList>(`/subjects/regions`, {
    params: { ...params },
    ...config
  });
