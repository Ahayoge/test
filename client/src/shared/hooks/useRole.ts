import { useJwt } from 'react-jwt'
import { LicenseInfoModelLicenseType } from '@generatedapi'

interface TokenPayload {
  /**
   * Ссылка на что то
   */
  aud: string
  /**
   * Ссылка на что то
   */
  iss: string
  /**
   * ID пользователя
   */
  sub: string
  /**
   * Время жизни токена
   */
  exp: number
  /**
   * Почта
   */
  email: string
  /**
   * Имя пользователя
   */
  name: string
  /**
   * Фамилия пользователя
   */
  surname: string
  /**
   *  Роль пользователей
   */
  role: string
  /**
   * Тип лицензии пользователя
   */
  licenseType: LicenseInfoModelLicenseType
}

export const useRole = () => {
  const storageToken = localStorage.getItem('accessToken')

  const { decodedToken } = useJwt<TokenPayload>(storageToken!)
  const role = decodedToken?.role

  const isAdmin = role === 'Admin'
  const isManager = role === 'Manager'

  return {
    role,
    isAdmin,
    isManager,
    decodedToken,
  }
}
