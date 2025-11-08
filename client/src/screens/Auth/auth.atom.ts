import { atom } from 'recoil'

import { IUser } from './auth.types.ts'

/**
 * Интерфейс состояния аутентификации.
 */
export interface IAuthState {
  /**
   * Токен доступа
   */
  accessToken: string | null
  /**
   * Информация о пользователе
   */
  user: IUser
}

/**
 * Начальное состояние аутентификации.
 */
export const initialAuthState: IAuthState = {
  accessToken: localStorage.getItem('accessToken') || '',
  user: {
    id: '',
    email: '',
    name: '',
    surname: '',
  },
}

/**
 * Атом состояния аутентификации.
 */
const AuthAtom = atom<IAuthState>({
  key: 'auth',
  default: initialAuthState,
})

export default AuthAtom
