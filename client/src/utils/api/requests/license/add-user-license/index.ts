import { LicenseRequestModel, RequestConfig } from '@utils'
import http from '@services/http'

interface PostUserLicenseParams extends LicenseRequestModel {}

export type PostUserLicenseParamsConfig = RequestConfig<PostUserLicenseParams>

export const postUserLicense = async ({ params, config }: PostUserLicenseParamsConfig) =>
  await http.post('/license/add-user-license', params, config)
