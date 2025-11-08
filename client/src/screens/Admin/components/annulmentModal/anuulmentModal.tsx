import { Typography, ModalWrapper } from '@shared'
import styles from '../../admin.module.scss'

interface AnnulmentModalProps {
  isOpen: boolean
  onClose: () => void
  onConfirm: () => Promise<void>
  email: string
}

export const AnnulmentModal = (props: AnnulmentModalProps) => {
  const { isOpen, onClose, onConfirm, email } = props

  return (
    <ModalWrapper
      title="Аннулирование подписки"
      isOpen={isOpen}
      onClose={onClose}
      textButton="Аннулировать"
      className={styles.modalAnnulment}
      stylesButton={styles.stylesModalAnnulment}
      actionFooter={onConfirm}
    >
      <div className={styles.annulmentContentContainer}>
        <Typography className={styles.annulmentContent} tag="p" variant="text_16_r">
          Вы уверены, что хотите аннулировать подписку для пользователя
          <Typography className={styles.annulmentContent} tag="p" variant="text_16_r">
            {email}?
          </Typography>
        </Typography>
        <Typography className={styles.annulmentContent} tag="p" variant="text_16_r">
          После аннулирования восстановить доступ будет невозможно.
        </Typography>
      </div>
    </ModalWrapper>
  )
}
