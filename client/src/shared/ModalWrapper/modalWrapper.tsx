import { ReactNode } from 'react'
import { CloseButton, Modal } from '@shared'
import { ModalFooter, ModalHeader } from './ui'

import styles from './modalWrapper.module.scss'

interface ModalWrapperProps {
  /**
   * Опциональный класс CSS, который может быть применён к корневому элементу модального окна.
   */
  className?: string

  /**
   * Заголовок модального окна, который отображается в верхней части.
   */
  title: string

  /**
   * Указывает, открыто ли модальное окно.
   */
  isOpen: boolean

  /**
   * Функция обратного вызова, которая вызывается при закрытии модального окна.
   */
  onClose: () => void

  /**
   * Дочерние элементы, которые будут отображены внутри модального окна.
   */
  children: ReactNode

  /**
   * Текст, который будет отображён на кнопке в нижней части модального окна.
   */
  textButton: string

  /**
   * Класс CSS для стилизации кнопки внизу модального окна.
   */
  stylesButton?: string
  actionFooter: () => Promise<void>
}

export const ModalWrapper = (props: ModalWrapperProps) => (
  <Modal className={props.className} opened={props.isOpen} onClose={props.onClose}>
    <ModalHeader title={props.title}>
      <CloseButton onClick={props.onClose} />
    </ModalHeader>
    <div className={styles.form}>{props.children}</div>
    <ModalFooter
      actionFooter={props.actionFooter}
      stylesButton={props.stylesButton}
      textButton={props.textButton}
      onClose={props.onClose}
    />
  </Modal>
)
