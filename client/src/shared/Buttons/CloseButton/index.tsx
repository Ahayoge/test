import Close from '@assets/icons/close.svg?react'
import { Button } from '@shared'

interface IProps {
  onClick: () => void
}

export const CloseButton = (props: IProps) => {
  return (
    <Button
      onClick={props.onClick}
      style={{ border: 'none', padding: '5px', outline: 'none' }}
      size="default"
      theme="secondary"
    >
      <Close />
    </Button>
  )
}
