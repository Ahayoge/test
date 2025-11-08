import { useState, useEffect, Dispatch, SetStateAction } from 'react'
import { useParams } from 'react-router-dom'
import { CreateCustomConsumerRequestModel } from '@utils'

/**
 *  Интерфейс описывающий состояние группы, с которым работаем
 */
interface GroupState {
  /**
   * Группа потребителей
   */
  consumerGroup: string
  /**
   * Названия потребителей
   */
  name: string
  /**
   * Заголовок, который мы используем для отображения данных пользователю
   */
  title: string
  /**
   * Значение, которое мы сеттим в стейт
   */
  value: string
}

/**
 * Интерфейс, который возвращает состояние данного хука
 */

export interface CustomConsumerState extends CreateCustomConsumerRequestModel {
  groups: GroupState[]
}

interface ISection {
  id: string
  name: string
}

interface IOptionsSection {
  title: string
  value: string
}

interface ConsumerGroup {
  consumerGroup: string
  name: string
}

export interface UseCustomConsumerCtrlReturn {
  state: CustomConsumerState
  sectionOptions: IOptionsSection[]
  handleChange: (value: any, name: string) => void
  setState: Dispatch<SetStateAction<CustomConsumerState>>
  currentKey: string
}

const generateEmptyCustomConsumer = (groups: ConsumerGroup[], id: string) => ({
  subjectId: id!,
  sectionId: '',
  name: '',
  quantity: null,
  installedCapacityPerUnit: null,
  cosj: null,
  measureUnit: '',
  consumerType: '',
  consumerGroup: '',
  groups: groups?.map((group) => ({
    consumerGroup: group.consumerGroup || '',
    name: group.name,
    title: group.name,
    value: group.consumerGroup,
  })),
  consumerCategory: '',
})

export const useCustomConsumerCtrl = (
  sectionList?: ISection[],
  groups?: ConsumerGroup[]
) => {
  const { id } = useParams()

  const [state, setState] = useState<CustomConsumerState>(
    generateEmptyCustomConsumer(groups!, id!)
  )

  const [currentKey, setCurrentKey] = useState<string>('')
  const [sectionOptions, setSectionOptions] = useState<IOptionsSection[]>(
    sectionList?.map((v) => ({ title: v.name, value: v.id })) || []
  )

  useEffect(() => {
    if (groups) {
      setState((prev) => ({
        ...prev,
        groups: groups.map((group) => ({
          consumerGroup: group.consumerGroup,
          name: group.name,
          title: group.name,
          value: group.consumerGroup,
        })),
      }))
    }
  }, [groups])

  useEffect(() => {
    if (sectionList) {
      setSectionOptions(
        sectionList.map((v) => ({
          title: v.name,
          value: v.id,
        }))
      )
    }
  }, [sectionList])

  const handleChange = (value: any, name: string) => {
    setCurrentKey(name)
    setState((prev) => ({ ...prev, [name]: value }))
  }

  return {
    state,
    sectionOptions,
    handleChange,
    setState,
    currentKey,
  } as UseCustomConsumerCtrlReturn
}
