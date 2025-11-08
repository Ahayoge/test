import axios from 'axios'
import { Dispatch, MutableRefObject, SetStateAction } from 'react'
import { Resetter } from 'recoil'

import authApi from '@screens/Auth/auth.api.ts'
import { IAuthState } from '@screens/Auth/auth.atom.ts'

import config from '../../config.ts'

/**
 * Создает экземпляр axios с базовым URL и включенным параметром withCredentials.
 */
const http = axios.create({
  baseURL: config.API_URL,
  withCredentials: true,
})

let interceptorsApplied = false
/**
 * Применяет интерцепторы к экземпляру axios.
 * @param {MutableRefObject<IAuthState>} authState - Состояние аутентификации.
 * @param {Dispatch<SetStateAction<IAuthState>>} setAuthState - Функция для обновления состояния аутентификации.
 * @param {Dispatch<SetStateAction<boolean>>} setIsLoading - Функция для обновления состояния загрузки.
 * @param {Resetter} resetState - Функция для сброса состояния.
 */
export const applyInterceptors = (
  authState: MutableRefObject<IAuthState>,
  setAuthState: Dispatch<SetStateAction<IAuthState>>,
  setIsLoading: Dispatch<SetStateAction<boolean>>,
  resetState: Resetter
) => {
  if (interceptorsApplied) return
  interceptorsApplied = true
  let isRefreshing = false

  let refreshRequest = Promise.resolve({
    accessToken: localStorage.getItem('accessToken'),
    user: {
      id: authState.current.user.id,
      email: authState.current.user.email,
      name: authState.current.user.name,
      surname: authState.current.user.surname,
    },
  })

  const data: any = JSON.parse(localStorage.getItem('data') as any)
  const isMyTokenExpired = data?.exp
  let expirationTime: Date

  /**
   * Обеспечивает авторизацию.
   * @returns {Promise<IAuthState>} Состояние аутентификации.
   */
  const ensureAuthorization = (): Promise<IAuthState> => {
    if (isMyTokenExpired) {
      expirationTime = new Date(isMyTokenExpired * 1000)
    }
    const shouldRefresh =
      authState.current.accessToken === '' || expirationTime < new Date()

    return shouldRefresh ? refreshToken() : Promise.resolve(authState.current)
  }

  /**
   * Обновляет токен.
   * @returns {Promise<IAuthState>} Состояние аутентификации.
   */
  const refreshToken = async (): Promise<IAuthState> => {
    if (isRefreshing) return refreshRequest
    isRefreshing = true
    setIsLoading(true)

    refreshRequest = authApi.refresh().finally(() => (isRefreshing = false))
    return refreshRequest
  }

  http.interceptors.request.use((config) => {
    return ensureAuthorization().then(({ accessToken, user }) => {
      localStorage.setItem('accessToken', accessToken as string)
      setAuthState((prevAuthState) => ({
        ...prevAuthState,
        user: {
          id: user.id,
          email: user.email,
          name: user.name,
          surname: user.surname,
        },
      }))
      if (!isRefreshing) setIsLoading(false)
      config.headers.Authorization = `Bearer ${localStorage.getItem('accessToken')}`
      return config
    })
  })

  http.interceptors.response.use(
    (response) => response,
    (err) => {
      const shouldLogout = err.response && err.response.status === 401

      if (shouldLogout) {
        resetState()
        localStorage.removeItem('data')
        localStorage.removeItem('accessToken')
        window.location.reload()
      }

      throw err
    }
  )
}

export default http
