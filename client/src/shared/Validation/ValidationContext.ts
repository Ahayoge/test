import { createContext } from 'react'
import { IValidationFunctionResponse } from './validation.types.ts'

export const ValidationContext = createContext<{
  errors: Record<string, IValidationFunctionResponse>
}>({
  errors: {},
})
