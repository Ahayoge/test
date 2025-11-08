import http from '@services/http'
import { UserAccountModel } from '@generatedapi'

export const getAccount = async () => await http.get<UserAccountModel>('/account')
