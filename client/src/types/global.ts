export type Primitive = string | number | boolean | null | undefined
export type AnyObject = Record<string, any>

export interface IPaginatedItems<T extends any> {
  data: T[]
}

export interface IOption<T extends string | number> {
  title: string | JSX.Element
  value: T
}
