import { MutationSettings } from '@utils'
import {
  deleteUserLicense,
  DeleteUserLicenseParamsConfig,
} from '../../requests/license/cancel-user-license'
import { useMutation } from '@tanstack/react-query'

export const useDeleteLicenceUserMutation = (
  settings?: MutationSettings<DeleteUserLicenseParamsConfig, typeof deleteUserLicense>
) => {
  return useMutation({
    mutationKey: ['deleteUserLicense'],
    mutationFn: ({ params, config }) =>
      deleteUserLicense({ params, config: { ...settings?.config, ...config } }),
    ...settings?.options,
  })
}
