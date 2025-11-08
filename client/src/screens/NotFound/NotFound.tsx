import { Typography } from '@shared'
import { ButtonMain } from '@screens/Main'
import styles from './NotFound.module.scss'
import { Link } from 'react-router-dom'
import { urls } from '../../navigation/app.urls.ts'

const NotFound = () => (
  <div className={styles.container}>
    <div className={styles.content}>
      <Typography className={styles.status}>404</Typography>
      <Typography variant="title_2">Страница не найдена</Typography>
    </div>
    <Link to={urls.main}>
      <ButtonMain className={styles.button}>Перейти на главную</ButtonMain>
    </Link>
  </div>
)

export default NotFound
