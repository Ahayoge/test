import { useMutation } from '@tanstack/react-query'
import { MutationSettings } from '@utils'
import { changeUserRole, ChangeUserRoleConfig } from '../../requests/role/change-user-role'

export const usePutChangeRoleMutation = (
  settings?: MutationSettings<ChangeUserRoleConfig, typeof changeUserRole>
) =>
  useMutation({
    mutationKey: ['role'],
    mutationFn: ({ params, config }) =>
      changeUserRole({ params, config: { ...settings?.config, ...config } }),
    ...settings?.options,
  })
