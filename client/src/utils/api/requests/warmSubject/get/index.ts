import http from '@services/http';
import { RequestConfig } from '@utils';
import { WarmSubjectModel } from '@generatedapi';

type GetSubjectsConfig = RequestConfig | void;

export const getWarmSubjects = async (requestConfig?: GetSubjectsConfig) =>
  await http.get<WarmSubjectModel[]>('/warm-subjects', requestConfig?.config);
