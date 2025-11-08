import { useState } from 'react'

import { ISection } from '@screens/Subject/types/section.types.ts'

interface ISectionState {
  id: string
  name: string
  powerLimit: string
  floors: string
}

const generateEmptySection = (section?: ISection, sectionLength?: number): ISectionState => ({
  id: section?.id || '',
  name: section?.name || `Секция ${sectionLength?.toString() || '1'}`,
  powerLimit: section?.powerLimit === null ? '0' : section?.powerLimit?.toString() || '',
  floors: section?.floors?.toString() || '',
})

const useSectionCtrl = (section?: ISection, sectionLength?: number) => {
  const [sectionState, setSectionState] = useState<ISectionState>(
    generateEmptySection(section, sectionLength)
  )
  const [currentKey, setCurrentKey] = useState<string>('')

  const handleChange = (value: any, name: string) => {
    setCurrentKey(name)
    setSectionState((prev) => ({ ...prev, [name]: value }))
  }

  return { sectionState, handleChange, currentKey }
}

export default useSectionCtrl
