import { PropsWithChildren } from 'react'

import { CloseButton, Modal } from '@shared'

import ModalHeader from './ModalHeader'

import styles from './modalForm.module.scss'

interface IProps {
  className?: string
  title: string
  onClose: () => void
  isOpened: boolean
  delete?: boolean
}

export const ModalForm = (props: PropsWithChildren<IProps>) => {
  return (
    <Modal className={props.className} onClose={props.onClose} opened={props.isOpened}>
      <ModalHeader title={props.title}>
        <CloseButton onClick={props.onClose} />
      </ModalHeader>
      <div className={styles.container}>{props.children}</div>
    </Modal>
  )
}
