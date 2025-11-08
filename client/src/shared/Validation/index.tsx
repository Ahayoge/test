import { CSSProperties, PropsWithChildren } from 'react'

import { IValidationFunctionResponse, ValidationContext } from '@shared'

interface IProps {
  errors: Record<string, IValidationFunctionResponse>
  onSubmit: (event: any) => void
  className?: string
  styles?: CSSProperties
}

export const ValidationForm = (props: PropsWithChildren<IProps>) => {
  const handleSubmit = (e: any) => {
    e.preventDefault()

    props.onSubmit(e)
  }

  return (
    <ValidationContext.Provider
      value={{
        errors: props.errors,
      }}
    >
      <form onSubmit={handleSubmit} style={props.styles} className={props.className}>
        {props.children}
      </form>
    </ValidationContext.Provider>
  )
}
