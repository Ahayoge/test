import { useState } from 'react'

import PlusIcon from '@assets/icons/plus.svg?react'
import { ButtonMain, FormSubject } from '@screens/Main'
import { Modal, Typography } from '@shared'

import styles from './NoSubjects.module.scss'

export const NoSubjects = () => {
  const [opened, setOpened] = useState(false)

  const closeModal = () => setOpened(false)
  const openModal = () => setOpened(true)

  return (
    <div>
      <Typography className={styles.title}>Объекты</Typography>
      <div className={styles.container_content}>
        <Typography className={styles.title} variant="title_2">
          Список объектов пуст
        </Typography>
        <Typography className={styles.text} variant="text_16_r">
          Добавьте объект, чтобы рассчитать его нагрузку на сеть
        </Typography>
        <ButtonMain className={styles.button} onClick={openModal}>
          <div className={styles.plus_icon}>
            <PlusIcon />
          </div>
          Добавить объект
        </ButtonMain>
        <Modal className={styles.modal} opened={opened} onClose={closeModal}>
          <FormSubject variant="create" setOpened={setOpened} />
        </Modal>
      </div>
    </div>
  )
}
