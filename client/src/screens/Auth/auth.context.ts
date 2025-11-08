import { createContext } from 'react'

import { IRegisterValues } from './auth.types.ts'

interface IAuthContext {
  values: IRegisterValues
  onChange: (value: any, name: string) => void
}

export const generateEmptyAuthState = (): IRegisterValues => ({
  email: '',
  password: '',
  name: '',
  passwordVerification: '',
})

const AuthContext = createContext<IAuthContext>({
  values: generateEmptyAuthState(),
  onChange: () => {},
})

export default AuthContext
