import { PropsWithChildren } from 'react'

import { Typography } from '@shared'

import styles from './modalHeader.module.scss'

interface IProps {
  title: string
}

const ModalHeader = (props: PropsWithChildren<IProps>) => {
  return (
    <div className={styles.container}>
      <Typography tag="h2" variant="title_2">
        {props.title}
      </Typography>
      {props.children}
    </div>
  )
}

export default ModalHeader
