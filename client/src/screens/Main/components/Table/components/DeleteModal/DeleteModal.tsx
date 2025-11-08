import CloseIcon from '@assets/icons/close.svg?react'
import { ButtonMain } from '@screens/Main'
import { DeleteModalState } from '@screens/Main/components/Table/components/TableRows/TableRows.tsx'
import { Typography } from '@shared'

import styles from './Delete.module.scss'

interface DeleteModalProps {
  setOpenedDeleteModal: (value: DeleteModalState) => void
  subjectId: string | null
  handleDeleteClick: (id: string) => void
}

export const DeleteModal = ({
  setOpenedDeleteModal,
  subjectId,
  handleDeleteClick,
}: DeleteModalProps) => (
  <>
    <div>
      <div className={styles.title_modal}>
        <Typography variant="title_2">Удаление объекта</Typography>
        <CloseIcon
          className={styles.close_icon}
          onClick={() => setOpenedDeleteModal({ isOpen: false, subjectId: null })}
        />
      </div>
      <div className={styles.content_container}>
        <Typography className={styles.content_1} variant="text_16_r">
          Вы уверены что хотите удалить объект и все данные о нем ?
        </Typography>
        <Typography className={styles.content} variant="text_16_r">
          После удаления восстановить объект будет невозможно
        </Typography>
      </div>
      <div className={styles.button_container}>
        <ButtonMain
          variant="primary"
          className={styles.button_modal_delete}
          onClick={() => handleDeleteClick(subjectId!)}
        >
          Удалить
        </ButtonMain>
        <ButtonMain
          onClick={() => setOpenedDeleteModal({ isOpen: false, subjectId: null })}
          variant="link"
          className={styles.button_modal_close}
        >
          Отменить
        </ButtonMain>
      </div>
    </div>
  </>
)
