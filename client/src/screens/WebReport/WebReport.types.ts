export interface WebReportAtomResponse {
  section: Section[]
  sum: number
  subjectName: string
}

export interface Section {
  name: string
  inputs: Inputs[]
}

export interface Inputs {
  name: string
  consumers: Consumers[]
  result: Result
}

export interface Consumers {
  number?: number
  name: string
  quantity?: number
  installedCapacityPerUnit?: number
  installedCapacity?: number
  correctionFactor?: number
  demandFactor?: number
  maxMismatchFactor?: number
  cosj: number
  tgj: number
  ratedPower: number
  reactivePower: number
  fullPower: number
  maxCurrent: number
}

export interface Result {
  name: string
  cosj: number
  tgj: number
  ratedPower: number
  reactivePower: number
  fullPower: number
  maxCurrent: number
}
