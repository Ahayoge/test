import { RequestConfig } from '@utils';
import { LeadsRequest } from '@generatedapi';
import axios from 'axios';
import * as configuration from '../../../config.ts';

export type PostLeadsParamsConfig = RequestConfig<LeadsRequest>;

export const postLeads = async ({ params, config }: PostLeadsParamsConfig) =>
  await axios.post(configuration.default.API_URL + '/landing/leads', params, config);
