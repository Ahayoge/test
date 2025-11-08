import { useEffect, useState } from 'react'

import { IConsumer } from '@screens/Subject/types/consumer.types.ts'
import { IKnownConsumerItem } from '@screens/Subject/types/knownConsumers.types.ts'
import { ISection } from '@screens/Subject/types/section.types.ts'

export interface IUseConsumerCtrlReturn {
  consumerState: IConsumerState
  handleChange: (value: any, name: string) => void
  previousSectionId: string
  currentKey: string
}

interface IOptionsConsumer<T extends IKnownConsumerItem> {
  title: T['name']
  value: T['name']
  installedCapacityPerUnit: T['installedCapacityPerUnit']
  name: T['name']
  cosj: T['cosj']
  powerMeasureUnit: T['powerMeasureUnit']
  quantityMeasureUnit: T['quantityMeasureUnit']
  consumerType: T['consumerType']
  consumerGroup: T['consumerGroup']
  knownConsumerId: T['id']
}

interface IOptionsSection<T extends ISection> {
  title: T['name']
  value: T['id']
}

export interface IConsumerState {
  sectionId: string
  sectionList: IOptionsSection<ISection>[]
  name: string
  customName: string
  quantity: number | string
  installedCapacityPerUnit: number
  cosj: number
  powerMeasureUnit: string
  quantityMeasureUnit: string
  demandFactor: number
  knownConsumerTitle: string
  knownConsumerList: IOptionsConsumer<IKnownConsumerItem>[]
  consumerType: string
  consumerGroup: string
  knownConsumerId: string
}

const generateEmptyConsumer = (
  consumer?: IConsumer,
  knownConsumersList?: IKnownConsumerItem[],
  sectionList?: ISection[]
): IConsumerState => ({
  sectionId: consumer?.sectionId || '',
  sectionList: sectionList?.map((v) => ({ title: v.name, value: v.id })) || [],
  name: consumer?.name || '',
  customName: consumer?.customName || '',
  quantity: consumer?.quantity || '',
  installedCapacityPerUnit: consumer?.installedCapacityPerUnit || 0,
  cosj: 0,
  powerMeasureUnit: '',
  quantityMeasureUnit: '',
  demandFactor: 0,
  consumerType: '',
  consumerGroup: '',
  knownConsumerId: '',
  knownConsumerTitle: consumer?.name || '',
  knownConsumerList:
    knownConsumersList?.map((v) => ({
      title: v.name,
      value: v.name,
      installedCapacityPerUnit: v.installedCapacityPerUnit,
      name: v.name,
      cosj: v.cosj,
      powerMeasureUnit: v.powerMeasureUnit,
      quantityMeasureUnit: v.quantityMeasureUnit,
      consumerType: v.consumerType,
      consumerGroup: v.consumerGroup,
      knownConsumerId: v.id,
    })) || [],
})

const useConsumerCtrl = (
  consumer?: IConsumer,
  knownConsumersList?: IKnownConsumerItem[],
  sectionList?: ISection[],
  actionType?: string
) => {
  const [consumerState, setConsumerState] = useState<IConsumerState>(
    generateEmptyConsumer(consumer, knownConsumersList, sectionList)
  )

  const [previousSectionId, _] = useState<string>(consumer?.sectionId ?? '')
  const [currentKey, setCurrentKey] = useState<string>('')

  const handleChange = (value: any, name: string) => {
    setCurrentKey(name)
    setConsumerState((prev) => ({ ...prev, [name]: value }))
  }

  useEffect(() => {
    if (knownConsumersList) {
      setConsumerState((prev) => ({
        ...prev,
        knownConsumerList:
          knownConsumersList?.map((v) => ({
            title: v.name,
            value: v.name,
            installedCapacityPerUnit: v.installedCapacityPerUnit,
            name: v.name,
            cosj: v.cosj,
            powerMeasureUnit: v.powerMeasureUnit,
            quantityMeasureUnit: v.quantityMeasureUnit,
            consumerType: v.consumerType,
            consumerGroup: v.consumerGroup,
            knownConsumerId: v.id,
          })) || [],
      }))
    }
  }, [knownConsumersList])

  useEffect(() => {
    if (consumerState.knownConsumerTitle && actionType === 'create') {
      setConsumerState((prev) => ({
        ...prev,
        installedCapacityPerUnit:
          consumerState.knownConsumerList?.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.installedCapacityPerUnit || 0,
        knownConsumerId:
          consumerState.knownConsumerList.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.knownConsumerId || '',
        name:
          consumerState.knownConsumerList?.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.name || '',
        cosj:
          consumerState.knownConsumerList?.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.cosj || 0,
        powerMeasureUnit:
          consumerState.knownConsumerList?.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.powerMeasureUnit || '',
        quantityMeasureUnit:
          consumerState.knownConsumerList?.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.quantityMeasureUnit || '',
        consumerType:
          consumerState.knownConsumerList?.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.consumerType || '',
        consumerGroup:
          consumerState.knownConsumerList.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.consumerGroup || '',
      }))
    }
  }, [consumerState.knownConsumerTitle, actionType])

  useEffect(() => {
    if (consumerState.knownConsumerTitle && actionType === 'edit') {
      setConsumerState((prev) => ({
        ...prev,
        powerMeasureUnit:
          consumerState.knownConsumerList?.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.powerMeasureUnit || '',
        knownConsumerId:
          consumerState.knownConsumerList.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.knownConsumerId || '',
        quantityMeasureUnit:
          consumerState.knownConsumerList?.find((v) => v.title === consumerState.knownConsumerTitle)
            ?.quantityMeasureUnit || '',
      }))
    }
  }, [consumerState.knownConsumerTitle, actionType])

  return {
    consumerState,
    handleChange,
    previousSectionId,
    currentKey,
  } as IUseConsumerCtrlReturn
}

export default useConsumerCtrl
