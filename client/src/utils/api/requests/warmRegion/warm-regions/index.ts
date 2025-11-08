import { RequestConfig } from '@utils';
import { WarmRegionModelPagedList } from '@generatedapi';
import http from '@services/http';

export interface GetRegionsParams {
  page: number;
  pageSize: number;
  name?: string;
}

export type GetRegionParamsConfig = RequestConfig<GetRegionsParams>;

export const getWarmRegion = async ({ params, config }: GetRegionParamsConfig) =>
  await http.get<WarmRegionModelPagedList>(`/warm-regions`, {
    params: { ...params },
    ...config
  });
