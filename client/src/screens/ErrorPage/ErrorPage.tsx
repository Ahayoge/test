import { ButtonMain } from '@screens/Main'
import WatchIcon from '@assets/icons/watch.svg?react'
import styles from './ErrorPage.module.scss'
import { Typography } from '@shared'

export const ErrorPage = () => {
  const reloadPage = () => {
    location.reload()
  }

  return (
    <div className={styles.container}>
      <div className={styles.content}>
        <WatchIcon className={styles.icon} />
        <Typography className={styles.text} variant="title_2">
          Что-то пошло не так, попробуйте перезагрузить страницу
        </Typography>
      </div>
      <ButtonMain className={styles.button} onClick={reloadPage}>
        Перезагрузить страницу
      </ButtonMain>
    </div>
  )
}
