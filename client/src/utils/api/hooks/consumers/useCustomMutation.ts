import { MutationSettings, postCustom, PostCustomParamsConfig } from '@utils'
import { useMutation } from '@tanstack/react-query'

export const usePostCustomMutation = (
  settings?: MutationSettings<PostCustomParamsConfig, typeof postCustom>
) =>
  useMutation({
    mutationKey: ['sendCustom'],
    mutationFn: ({ params, config }) =>
      postCustom({ params, config: { ...settings?.config, ...config } }),
    ...settings?.options,
  })
