import { MutationSettings } from '../../api.ts'
import {
  postUserLicense,
  PostUserLicenseParamsConfig,
} from '../../requests/license/add-user-license'
import { useMutation } from '@tanstack/react-query'

export const usePostUserLicenseMutation = (
  settings?: MutationSettings<PostUserLicenseParamsConfig, typeof postUserLicense>
) =>
  useMutation({
    mutationKey: [],
    mutationFn: ({ params, config }) =>
      postUserLicense({ params, config: { ...settings?.config, ...config } }),
    ...settings?.options,
  })
