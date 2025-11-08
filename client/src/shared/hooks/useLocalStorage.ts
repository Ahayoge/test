import { useEffect, useState } from 'react'

/**
 * Интерфейс для пропсов useLocalStorage
 * @template T
 */
interface ILocalStorageProps<T> {
  /**
   * Ключ для хранения значения в локальном хранилище.
   */
  key: string
  /**
   * Начальное значение, которое будет возвращено,
   * если значение не хранится под данным ключом.
   */
  initialValue: T
}

/**
 * Пользовательский хук для использования локального хранилища
 * @template T
 * @param {ILocalStorageProps<T>} props
 * @returns {[T, (value: T) => void]}
 */
export const useLocalStorage = <T extends any>(
  props: ILocalStorageProps<T>
): [T, (value: T) => void] => {
  // Переменная состояния для хранения значения
  const [storedValue, setStoredValue] = useState<T>(() => {
    const item = localStorage.getItem(props.key)
    return item ? (item as T) : props.initialValue
  })

  /**
   * Функция для обновления хранящегося значения
   * @param value Значение.
   */
  const setValue = (value: T): void => {
    setStoredValue(value)
    localStorage.setItem(props.key, value as any)
  }

  /**
   * Функция для обработки событий хранилища
   * @param {StorageEvent} event
   */
  const handleStorageChange = (event: StorageEvent): void => {
    if (event.key === props.key) {
      if (event.newValue != null) {
        setStoredValue(event.newValue as T)
      }
    }
  }

  /**
   * Эффект для прослушивания событий хранилища
   */
  useEffect(() => {
    window.addEventListener('storage', handleStorageChange)

    return () => {
      window.removeEventListener('storage', handleStorageChange)
    }
  }, [props.key])

  return [storedValue, setValue]
}
