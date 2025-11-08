import type { UserLicenseModel } from '@generatedapi'

export const changeRoleUser = (role: UserLicenseModel['role']) => {
  let newRole = 'User'

  if (role === 'Пользователь') {
    newRole = 'Manager'
  } else if (role === 'Менеджер') {
    newRole = 'User'
  }

  return newRole
}
