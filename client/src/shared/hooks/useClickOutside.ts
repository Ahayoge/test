import { Dispatch, MutableRefObject, SetStateAction, useEffect } from 'react'

export const useClickOutside = (
  ref: MutableRefObject<HTMLElement | null>,
  clickOutside: Dispatch<SetStateAction<boolean>>
) => {
  useEffect(() => {
    const listener = (event: any) => {
      if (ref.current && !ref.current.contains(event.target)) {
        clickOutside(false)
      }
    }

    document.addEventListener('mousedown', listener)
    document.addEventListener('touchstart', listener)

    return () => {
      document.removeEventListener('mousedown', listener)
      document.removeEventListener('touchstart', listener)
    }
  }, [clickOutside])
}
