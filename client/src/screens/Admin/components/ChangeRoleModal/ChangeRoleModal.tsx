import { Typography, ModalWrapper } from '@shared'
import styles from '../../admin.module.scss'

interface AnnulmentModalProps {
  isOpen: boolean
  onClose: () => void
  onConfirm: () => Promise<void>
  email: string
  role: string
}

export const ChangeRoleModal = (props: AnnulmentModalProps) => {
  const { isOpen, onClose, onConfirm, email, role } = props

  return (
    <ModalWrapper
      title="Изменить роль"
      isOpen={isOpen}
      onClose={onClose}
      textButton="Изменить"
      className={styles.modalAnnulment}
      stylesButton={styles.stylesModalAnnulment}
      actionFooter={onConfirm}
    >
      <div className={styles.annulmentContentContainer}>
        <Typography className={styles.annulmentContent} tag="p" variant="text_16_r">
          Вы уверены, что хотите сменить роль для {email} на
          {role === 'Пользователь' ? ' "Менеджера"' : ' "Пользователя"'}?
        </Typography>
      </div>
    </ModalWrapper>
  )
}
