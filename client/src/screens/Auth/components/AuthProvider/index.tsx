import { PropsWithChildren, useEffect, useRef, useState } from 'react'
import { useRecoilState, useResetRecoilState } from 'recoil'

import authApi from '@screens/Auth/auth.api.ts'
import AuthAtom, { IAuthState } from '@screens/Auth/auth.atom.ts'
import Auth from '@screens/Auth/pages/Auth'
import VerifyEmail from '@screens/Auth/pages/VerifyEmail'
import { applyInterceptors } from '@services/http'
import { LoaderPage, useLocalStorage, useSession } from '@shared'
import { licenseTermination } from '@services/http/interceptors/licenceTermination.ts'

/**
 * Провайдер аутентификации.
 * @param {PropsWithChildren} props - Свойства компонента.
 * @returns {JSX.Element} Компонент.
 */
export const AuthProvider = (props: PropsWithChildren): JSX.Element => {
  /**
   * Токен доступа в LS.
   */
  const { saveJWT, session } = useSession('data')
  const [, setAccessToken] = useLocalStorage<string>({
    key: 'accessToken',
    initialValue: '',
  })
  /**
   * Состояние аутентификации.
   */
  const [authState, setAuthState] = useRecoilState<IAuthState>(AuthAtom)

  /**
   * Состояние загрузки.
   */
  const [isLoading, setIsLoading] = useState<boolean>(false)

  /**
   * Ссылка на состояние аутентификации.
   */
  const refState = useRef<IAuthState>({ ...authState })

  /**
   * Функция для сброса состояния аутентификации.
   */
  const resetAuthState = useResetRecoilState(AuthAtom)

  /**
   * Значение для проверки в LS.
   */
  const [checkValue, _] = useLocalStorage<boolean>({
    key: 'check',
    initialValue: false,
  })

  /**
   * Время истечения токена.
   */
  let expirationTime: Date

  /**
   * Эффект для проверки токена.
   */
  useEffect(() => {
    const isMyTokenExpired = session?.exp
    if (isMyTokenExpired) {
      expirationTime = new Date(isMyTokenExpired * 1000)
    }
    if (expirationTime < new Date()) {
      setIsLoading(true)
      authApi
        .refresh()
        .then((res) => {
          if (res.accessToken) {
            saveJWT(res.accessToken)
            setAccessToken(res.accessToken)
            setAuthState((prev) => ({
              ...prev,
              accessToken: res.accessToken,
              user: res.user,
            }))
          }
        })
        .catch(() => {
          resetAuthState()
        })
        .finally(() => setIsLoading(false))
    }
  }, [])

  /**
   * Эффект для обновления ссылки на состояние аутентификации.
   */
  useEffect(() => {
    refState.current = { ...authState }
  }, [authState])

  /**
   * Эффект для применения интерцепторов.
   */
  useEffect(() => {
    applyInterceptors(refState, setAuthState, setIsLoading, resetAuthState)
  }, [])

  useEffect(() => {
    licenseTermination(resetAuthState)
  }, [])

  /**
   * Если загрузка, отображаем страницу загрузки.
   */
  if (isLoading) {
    return <LoaderPage inscription={`Кажется, вы тут уже были...\nПытаемся авторизоваться...`} />
  }

  /**
   * Если токен доступа пустой и значение для проверки true, отображаем страницу аутентификации.
   */
  if (authState.accessToken === '' && !checkValue) {
    return <Auth />
  }

  /**
   * Если токен доступа пустой и значение для проверки false, отображаем страницу подтверждения электронной почты.
   */
  if (authState.accessToken === '' && checkValue) {
    return <VerifyEmail />
  }

  /**
   * Если токен доступа не пустой, отображаем детей.
   */
  return <>{props.children}</>
}
