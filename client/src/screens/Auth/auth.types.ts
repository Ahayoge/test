/**
 * Интерфейс для значений аутентификации.
 */
export interface IAuthValues {
  /**
   * Электронная почта
   */
  email: string
  /**
   *  Пароль
   */
  password: string
}

/**
 * Интерфейс для значений регистрации.
 * @extends IAuthValues
 */
export interface IRegisterValues extends IAuthValues {
  /**
   * Имя пользователя
   */
  name: string
  /**
   *  Подтверждение пароля
   */
  passwordVerification: string
}

/**
 * Интерфейс для пользователя.
 */
export interface IUser {
  /**
   * Идентификатор пользователя
   */
  id: string | undefined
  /**
   * Электронная почта
   */
  email: string | undefined
  /**
   * Фамилия
   */
  surname: string | undefined
  /**
   * Имя
   */
  name: string | undefined
}

/**
 * Интерфейс для восстановления пароля
 */
export interface IResetValues {
  /**
   * Электронная почта из url
   */
  email: string
  /**
   * Токен из url
   */
  token: string
  /**
   *  Пароль
   */
  password: string
}
