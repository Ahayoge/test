import { useMutation } from '@tanstack/react-query';
import { MutationSettings } from '@utils';
import { postLeads, PostLeadsParamsConfig } from '@screens/Landing/api/landing.api.ts';

export const usePostLeadsMutation = (
  settings?: MutationSettings<PostLeadsParamsConfig, typeof postLeads>
) =>
  useMutation({
    mutationKey: [],
    mutationFn: ({ params, config }) =>
      postLeads({ params, config: { ...settings?.config, ...config } }),
    ...settings?.options
  });
