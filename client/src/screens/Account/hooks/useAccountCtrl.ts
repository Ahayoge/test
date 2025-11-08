import { Dispatch, SetStateAction, useState } from 'react'

interface AccountCtrlState {
  name: string
  surname: string
  email: string
  oldPassword: string
  newPassword: string
}

export interface UseAccountCtrlReturn {
  state: AccountCtrlState
  setState: Dispatch<SetStateAction<AccountCtrlState>>
  currentKey: string
  handleChange: (value: any, name: string) => void
}

export const useAccountCtrl = () => {
  const [currentKey, setCurrentKey] = useState<string>('')
  const dataStorage = JSON.parse(localStorage.getItem('data') as string)

  const [state, setState] = useState<AccountCtrlState>({
    name: dataStorage.name || '',
    surname: dataStorage.surname || '',
    email: dataStorage.email || '',
    oldPassword: '',
    newPassword: '',
  })

  const handleChange = (value: any, name: string) => {
    setCurrentKey(name)
    setState((prev) => ({ ...prev, [name]: value }))
  }

  return {
    state,
    setState,
    currentKey,
    handleChange,
  } as UseAccountCtrlReturn
}
