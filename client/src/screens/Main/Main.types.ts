export interface Subject {
  id: string
  name: string
  description: string
  region: string
  correctionFactor: number
  totalArea: number
  customer: string
  createdAt: string
}

export interface SubjectValue {
  id?: string | null
  name: string
  description: string
  region: string
  correctionFactor: number | string
  totalArea: number | string
  customer: string
}

export interface Column<T> {
  title: string
  dataIndex: keyof T
}
