import { Typography } from '@shared'
import styles from '../static.module.scss'

interface StaticUserContentProps {
  surname: string
  surnameValue: string
  name: string
  nameValue: string
  email: string
  emailValue: string
}

export const StaticUserContent = (props: StaticUserContentProps) => {
  return (
    <div className={styles.box}>
      <div className={styles.info}>
        <Typography className={styles.key} variant="text_16_r" tag="p">
          {props.surname}
        </Typography>
        <Typography variant="text_16_r" tag="p">
          {props.surnameValue}
        </Typography>
      </div>
      <div className={styles.info}>
        <Typography className={styles.key} variant="text_16_r" tag="p">
          {props.name}
        </Typography>
        <Typography variant="text_16_r" tag="p">
          {props.nameValue}
        </Typography>
      </div>
      <div className={styles.info}>
        <Typography className={styles.key} variant="text_16_r" tag="p">
          {props.email}
        </Typography>
        <Typography variant="text_16_r" tag="p">
          {props.emailValue}
        </Typography>
      </div>
    </div>
  )
}
