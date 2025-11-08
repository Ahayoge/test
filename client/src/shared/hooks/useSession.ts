import { useEffect, useState } from 'react'

/**
 * Интерфейс для возвращаемого значения хука useSession.
 */
interface UseSessionReturn {
  /**
   * Текущая сессия
   */
  session: any
  /**
   * Функция для сохранения сессии
   * @param sessionValue
   */
  save: (sessionValue: any) => void
  /**
   * Функция для сохранения JWT
   * @param jwt
   */
  saveJWT: (jwt: string) => void
  /**
   * Функция для очистки сессии
   */
  clear: () => void
}

/**
 * Хук для работы с сессиями в localStorage или sessionStorage.
 *
 * @param sessionKey - Ключ для хранения сессии.
 * @param keepOnWindowClosed - Флаг, указывающий, нужно ли использовать localStorage (по умолчанию true).
 * @returns Объект с текущей сессией, функциями для сохранения и очистки.
 *
 * @example
 * const { session, save, clear } = useSession('my-session');
 *
 * // Сохранение сессии
 * save({ userId: 1, name: 'John Doe' });
 *
 * // Очистка сессии
 * clear();
 */
export const useSession = (
  sessionKey: string,
  keepOnWindowClosed: boolean = true
): UseSessionReturn => {
  if (!sessionKey) {
    throw new Error(
      "sessionKey не был предоставлен в хук useSession. Пример: useSession('facebook-session')"
    )
  }

  const getStorage = () => {
    return keepOnWindowClosed ? localStorage : sessionStorage
  }

  const getStorageValue = (): any | null => {
    try {
      const storageValue = getStorage().getItem(sessionKey)
      if (storageValue != null) {
        try {
          return JSON.parse(storageValue)
        } catch (_a) {
          // If JSON parsing fails, return the raw string
          return storageValue
        }
      }
    } catch (_b) {
      console.warn(
        'useSession не смог получить доступ к хранилищу браузера. Сессия будет потеряна при закрытии окна браузера'
      )
    }
    return null
  }

  const [state, setState] = useState<any | null>(getStorageValue)

  const save = (sessionValue: any) => {
    if (typeof sessionValue === 'object' || typeof sessionValue === 'string') {
      getStorage().setItem(sessionKey, JSON.stringify(sessionValue))
      setState(sessionValue)
    } else {
      throw new Error(
        'Хук useSession принимает только объекты или строки в качестве значений сессии'
      )
    }
  }

  const saveJWT = (jwt: string) => {
    try {
      const base64Url = jwt.split('.')[1]
      const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/')
      const jsonString = window.atob(base64)
      const decoder = new TextDecoder('utf-8')
      const jsonBytes = new Uint8Array([...jsonString].map((char) => char.charCodeAt(0)))
      const json = JSON.parse(decoder.decode(jsonBytes))
      save(json)
    } catch (ex) {
      throw new Error('Не удалось разобрать предоставленный Json Web Token: ' + ex)
    }
  }

  const clear = () => {
    getStorage().removeItem(sessionKey)
    setState(null)
  }

  const syncState = (event: StorageEvent) => {
    if (event.key === sessionKey) {
      setState(getStorageValue())
    }
  }

  useEffect(() => {
    window.addEventListener('storage', syncState)
    return () => {
      window.removeEventListener('storage', syncState)
    }
  }, [sessionKey])

  return { session: state, save, saveJWT, clear }
}
