import { RequestConfig } from '@utils';
import { CreateWarmSubjectRequest, WarmSubjectModel } from '@generatedapi';
import http from '@services/http';

export type PostSendWarmSubjectParamsConfig = RequestConfig<CreateWarmSubjectRequest>;

export const postSubject = async ({ params, config }: PostSendWarmSubjectParamsConfig) =>
  await http.post<WarmSubjectModel>(`/warm-subjects`, params, config);
