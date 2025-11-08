import { Dispatch, SetStateAction, useState } from 'react'
import { LicenseRequestLicenseType } from '@generatedapi'

interface UseAdminCtrlState {
  email: string
  licenseType: LicenseRequestLicenseType | string
}

export interface UseAdminCtrlReturn {
  currentKey: string
  state: UseAdminCtrlState
  handleChange: (value: any, name: string) => void
  setState: Dispatch<SetStateAction<UseAdminCtrlState>>
}

export const useAdminCtrl = (): UseAdminCtrlReturn => {
  const [currentKey, setCurrentKey] = useState<string>('')
  const [state, setState] = useState<UseAdminCtrlState>({
    email: '',
    licenseType: '',
  })

  const handleChange = (value: any, name: string) => {
    setCurrentKey(name)
    setState((prev) => ({ ...prev, [name]: value }))
  }

  return {
    currentKey,
    state,
    handleChange,
    setState,
  }
}
