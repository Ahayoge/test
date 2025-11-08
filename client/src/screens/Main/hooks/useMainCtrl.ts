import { useState } from 'react'
import { SubjectValue } from '@screens/Main'

const generateEmptySubject = (subject: Partial<SubjectValue> = {}) => ({
  id: subject?.id || null,
  name: subject?.name || '',
  customer: subject?.customer || '',
  description: subject?.description || '',
  totalArea: subject?.totalArea || '',
  region: subject?.region || '',
  correctionFactor: subject?.correctionFactor || 0.81,
})

export const useMainCtrl = (subject?: Partial<SubjectValue>) => {
  const [state, setState] = useState<SubjectValue>(generateEmptySubject(subject))
  const [currentKey, setCurrentKey] = useState<string>('')

  const handleChange = (value: any, name: string) => {
    setCurrentKey(name)
    setState((prev) => ({ ...(prev as any), [name]: value }))
  }

  return { state, setState, handleChange, currentKey }
}
