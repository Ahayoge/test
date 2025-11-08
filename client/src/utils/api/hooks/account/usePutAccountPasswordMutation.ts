import { MutationSettings } from '@utils'
import { putPasswordChange, PutPasswordChangeParamsConfig } from '@utils'
import { useMutation } from '@tanstack/react-query'

export const usePutAccountPasswordMutation = (
  settings?: MutationSettings<PutPasswordChangeParamsConfig, typeof putPasswordChange>
) =>
  useMutation({
    mutationKey: ['passwordChange'],
    mutationFn: ({ params, config }) =>
      putPasswordChange({ params, config: { ...settings?.config, ...config } }),
    ...settings?.options,
  })
