import { ButtonMain } from '@screens/Main'
import styles from './modalFooter.module.scss'

interface ModalFooterProps {
  textButton: string
  onClose: () => void
  stylesButton?: string
  actionFooter: () => Promise<void>
}

export const ModalFooter = (props: ModalFooterProps) => {
  const { textButton, onClose, stylesButton, actionFooter } = props

  return (
    <div className={styles.button_container}>
      <ButtonMain onClick={actionFooter} className={stylesButton} variant="primary" type="submit">
        {textButton}
      </ButtonMain>
      <ButtonMain className={styles.button_link} variant="link" onClick={onClose}>
        Отменить
      </ButtonMain>
    </div>
  )
}
