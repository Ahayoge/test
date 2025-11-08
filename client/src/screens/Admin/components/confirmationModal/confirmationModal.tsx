import { ModalWrapper, Typography } from '@shared'
import styles from '../../admin.module.scss'

interface ConfirmationModalProps {
  isOpen: boolean
  onClose: () => void
  onConfirm: () => Promise<void>
  email: string
}

export const ConfirmationModal = (props: ConfirmationModalProps) => {
  const { isOpen, onClose, onConfirm, email } = props

  return (
    <ModalWrapper
      actionFooter={onConfirm}
      className={styles.modalAnnulment}
      title="Предоставление доступа"
      isOpen={isOpen}
      onClose={onClose}
      textButton="Предоставить доступ"
      stylesButton={styles.stylesConfirmationModal}
    >
      <div className={styles.annulmentContentContainer}>
        <Typography variant="text_16_r">
          Вы уверены, что хотите предоставить доступ пользователю {email}?
        </Typography>
        <Typography variant="text_16_r">
          После предоставления доступа пользователь получит на почту инструкцию по регистрации в
          сервисе.
        </Typography>
      </div>
    </ModalWrapper>
  )
}
