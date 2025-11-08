import Loader from '../Loader'

import styles from './loadderPage.module.scss'

interface IProps {
  inscription?: string
}

export const LoaderPage = (props: IProps) => {
  return (
    <div className={styles.page}>
      <Loader />
      {props.inscription && <span style={{ fontSize: '14px' }}>{props.inscription}</span>}
    </div>
  )
}
