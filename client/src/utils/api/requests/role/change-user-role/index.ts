import http from '@services/http'
import { RequestConfig } from '@utils'

interface ChangeUserRoleParams {
  email: string
  role: string
}

export type ChangeUserRoleConfig = RequestConfig<ChangeUserRoleParams>

export const changeUserRole = async ({ params, config }: ChangeUserRoleConfig) =>
  await http.put('/role/change-user-role', params, config)
