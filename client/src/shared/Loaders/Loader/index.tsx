import { CSSProperties } from 'react'

import styles from './loader.module.scss'

interface IProps {
  style?: CSSProperties
}

const Loader = (props: IProps) => {
  return (
    <div style={props.style} className={styles.container}>
      <div className={styles.spinner}></div>
    </div>
  )
}

export default Loader
