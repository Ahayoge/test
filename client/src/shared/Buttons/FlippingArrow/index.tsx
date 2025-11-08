import ArrowIcon from '@assets/icons/arrow-bottom.svg?react'

import styles from './flippingArrow.module.scss'

interface IProps {
  isOpen: boolean
}

export const FlippingArrow = ({ isOpen }: IProps) => {
  return (
    <ArrowIcon className={styles.flippingArrow} data-open={isOpen ? 'true' : 'false'} />
  )
}
