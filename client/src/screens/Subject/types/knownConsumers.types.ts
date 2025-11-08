export interface IKnownConsumerItem {
  id: string
  name: string
  installedCapacityPerUnit: number
  cosj: number
  powerMeasureUnit: string
  quantityMeasureUnit: string
  consumerType: string
  consumerGroup: string
}

export interface IKnownConsumers {
  items: IKnownConsumerItem[]
  page: number
  pageSize: number
}

export interface ICreateKnownConsumerDTO extends IKnownConsumers {}
