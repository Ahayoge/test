import { ComponentType } from 'react'

export interface Column<T> {
  title: string
  dataIndex: keyof T
}

export interface Action<T> {
  label: string
  handler: (data: T) => void
  icon?: ComponentType
  data?: T
}
