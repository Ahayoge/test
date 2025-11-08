import { ReactNode } from 'react'

import { useMount } from './hooks/useMount.ts'
import { Layout, Portal } from './components'

interface ModalProps {
  opened: boolean
  onClose: () => void
  children: ReactNode
  className?: string
}

export const Modal = ({ opened, onClose, children, className }: ModalProps) => {
  const { mounted } = useMount({ opened })

  if (!mounted) {
    return null
  }

  return (
    <Portal>
      <Layout
        className={className}
        opened={opened}
        children={children}
        onClose={onClose}
      />
    </Portal>
  )
}
