import { useEffect, useState } from 'react'

export const useCustomLocalStorage = <T extends object>(key: string) => {
  const [storage, setStorageState] = useState<T>(() => {
    const storedValue = localStorage.getItem(key)
    return storedValue ? JSON.parse(storedValue) : ({} as T)
  })

  useEffect(() => {
    const handleStorage = () => {
      const updatedValue = localStorage.getItem(key)
      setStorageState(updatedValue ? JSON.parse(updatedValue) : ({} as T))
    }

    window.addEventListener('storage', handleStorage)
    return () => window.removeEventListener('storage', handleStorage)
  }, [key])

  const setStorage = (data: T) => {
    localStorage.setItem(key, JSON.stringify(data))
    setStorageState(data)
    window.dispatchEvent(new Event('storage'))
  }

  return [storage, setStorage] as const
}
