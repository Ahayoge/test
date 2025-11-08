import { ReactNode } from 'react'
import { Link } from 'react-router-dom'
import styles from '../../Breadcrumbs.module.scss'
import { Typography } from '@shared'
import { LeftArrowIcon } from '../LeftArrowIcon/LeftArrow.tsx'

interface ItemProps {
  children: ReactNode
  to: string
  sessionStorageClear?: boolean
}

export const Item = ({ children, to, sessionStorageClear }: ItemProps) => {
  const clear = () => {
    if (sessionStorageClear) {
      sessionStorage.clear()
    }
  }

  return (
    <Link to={to} className={styles.box} onClick={clear}>
      <LeftArrowIcon className={styles.icon} />
      <Typography className={styles.label} tag="div" variant="text_12_m">
        {children}
      </Typography>
    </Link>
  )
}
