import { useEffect, useState } from 'react'

import { objectUtils } from '@utils'
import { IValidationFunctionResponse } from './validation.types.ts'

export const useValidationCtrl = <T extends Record<string, any>>(
  onSubmit: () => void,
  validationObject: T,
  validationFunctions?: Partial<
    Record<keyof T, (val: any) => IValidationFunctionResponse | null>
  >,
  currentKey?: string
) => {
  const [errors, setErrors] = useState<
    Partial<Record<keyof T, IValidationFunctionResponse>>
  >({})

  useEffect(() => {
    if (currentKey) {
      // Убираем ключ из ошибок, если он совпадает с currentKey
      setErrors((prevErrors) => {
        const newErrors = { ...prevErrors }
        if (currentKey in newErrors) {
          delete newErrors[currentKey]
        }
        return newErrors
      })
    }
  }, [currentKey, validationObject])

  const handleSubmit = () => {
    const validationErrors: Partial<Record<keyof T, IValidationFunctionResponse>> = {}
    for (const key in validationFunctions) {
      if (typeof validationFunctions[key] !== 'function') continue

      const validationByKeyResult = validationFunctions[key]?.(validationObject[key])

      if (validationByKeyResult) {
        validationErrors[key] = validationByKeyResult
      }
    }

    setErrors(validationErrors)

    if (objectUtils.isObjectEmpty(validationErrors)) {
      onSubmit()
    }
  }

  return {
    errors,
    handleSubmit,
  }
}
