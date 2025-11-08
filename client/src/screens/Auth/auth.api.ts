import axios from 'axios'

import { IAuthState } from '@screens/Auth/auth.atom.ts'

import config from '../../config.ts'

import { IAuthValues, IRegisterValues, IResetValues, IUser } from './auth.types.ts'

const register = async (dto: IRegisterValues) => {
  const req: Omit<IRegisterValues, 'passwordVerification'> = {
    email: dto.email,
    name: dto.name,
    password: dto.password,
  }
  await axios.post<IRegisterValues, any>(config.API_URL + '/auth/register', req, {
    withCredentials: true,
  })
}

const verifyEmail = async (email: string, token: string) => {
  const response = await axios.post<{ email: string; token: string }, any>(
    config.API_URL + `/auth/verify-email`,
    null,
    { params: { email: email, token: token } }
  )
  return response.data
}

const resendEmail = async (email: string | undefined) => {
  await axios.post(config.API_URL + '/auth/resend-email', { email })
}

const login = async (dto: IAuthValues) => {
  const response = await axios.post<IAuthValues, any>(
    config.API_URL + '/auth/login',
    dto,
    {
      withCredentials: true,
    }
  )
  return response.data
}

const logout = async () => {
  return await axios.post(config.API_URL + '/auth/logout', null, {
    withCredentials: true,
  })
}

const refresh = async (): Promise<{
  accessToken: string | null
  user: IUser
}> => {
  const resp: IAuthState = await axios
    .get(config.API_URL + '/auth/refresh', { withCredentials: true })
    .then((r) => r.data)
    .catch(() => ({
      accessToken: '',
      user: {
        id: '',
        name: '',
        surname: '',
        email: '',
      },
    }))

  return {
    accessToken: resp.accessToken,
    user: {
      id: resp.user.id,
      email: resp.user.email,
      name: resp.user.name,
      surname: resp.user.surname !== null ? resp.user.surname : '',
    },
  }
}

const forgotPassword = (email: string): Promise<void> => {
  return axios.post(config.API_URL + '/auth/password/forgot', {
    email,
  })
}

const resetPassword = (dto: IResetValues): Promise<void> => {
  return axios.post(config.API_URL + '/auth/password/reset', dto)
}

const AuthApi = {
  register,
  verifyEmail,
  resendEmail,
  refresh,
  login,
  logout,
  resetPassword,
  forgotPassword,
}

export default AuthApi
