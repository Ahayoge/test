import { MutationSettings, putAccount, PutAccountParamsConfig } from '@utils'
import { useMutation } from '@tanstack/react-query'

export const usePutAccountMutation = (
  settings?: MutationSettings<PutAccountParamsConfig, typeof putAccount>
) =>
  useMutation({
    mutationKey: ['putAccount'],
    mutationFn: ({ params, config }) =>
      putAccount({ params, config: { ...settings?.config, ...config } }),
    ...settings?.options,
  })
