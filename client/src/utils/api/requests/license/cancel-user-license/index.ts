import { RequestConfig } from '@utils'
import http from '@services/http'

interface DeleteUserLicensePArams {
  email: string
}

export type DeleteUserLicenseParamsConfig = RequestConfig<DeleteUserLicensePArams>

export const deleteUserLicense = async ({
  params,
  config,
}: DeleteUserLicenseParamsConfig) => {
  const { email } = params

  return await http.delete('/license/remove-user-license', {
    data: { email },
    ...config,
  })
}
