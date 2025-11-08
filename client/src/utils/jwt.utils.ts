/**
 * Интерфейс для токена
 */
export interface TokenPayload {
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
  roles: string[]
}

/**
 * Функция декодирования токена
 * @param {string | undefined} token - токен для декодирования
 * @returns {TokenPayload | null} декодированный токен или null, если токен не задан
 */
const decode = (token: string | undefined): TokenPayload | null => {
  if (!token) return null
  const tokenParts = token.split('.')
  if (tokenParts.length < 1) {
    return null
  }
  const payload = tokenParts[1]

  // Декодирование Base64-строки и преобразование в UTF-8 строку
  const decodedPayload = decodeURIComponent(
    Array.prototype.map
      .call(
        atob(payload),
        (char) => '%' + ('00' + char.charCodeAt(0).toString(16)).slice(-2)
      )
      .join('')
  )

  return JSON.parse(decodedPayload)
}

export const JwtUtils = { decode }
