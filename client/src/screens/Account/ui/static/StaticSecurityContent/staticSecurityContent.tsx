import { Typography } from '@shared'
import styles from '../static.module.scss'

interface StaticContentProps {
  name: string
  value: string
}

export const StaticSecurityContent = (props: StaticContentProps) => (
  <div className={styles.box}>
    <div className={styles.info}>
      <Typography className={styles.key} variant="text_16_r" tag="p">
        {props.name}
      </Typography>
      <Typography variant="text_16_r" tag="p">
        {props.value}
      </Typography>
    </div>
  </div>
)
