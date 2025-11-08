import { PropsWithChildren } from 'react'

import Add from '@assets/icons/addGray.svg?react'
import { Button } from '@shared'

interface IProps {
  onClick: () => void
}

export const AddButton = (props: PropsWithChildren<IProps>) => {
  return (
    <Button
      style={{ border: 'none', padding: '12px 24px' }}
      onClick={props.onClick}
      size="default"
      theme="secondary"
    >
      <Add />
      {props.children}
    </Button>
  )
}
