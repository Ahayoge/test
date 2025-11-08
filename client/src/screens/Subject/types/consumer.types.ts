export interface IConsumer {
  id: string
  sectionId: string
  customName: string
  name: string
  quantity: number
  installedCapacityPerUnit: number
  sectionModel: null
}

export interface ICreateConsumerDTO {
  sectionId: string
  knownConsumerId: string
  customName: string
  quantity: number
  installedCapacityPerUnit: number
}

export interface IUpdateConsumerDTO {
  id: string
  sectionId: string
  oldSectionId: string
  customName: string
  quantity: number
  installedCapacityPerUnit: number
  knownConsumerId: string
}
