import { forwardRef } from 'react'

import { Subject } from '@screens/Main/Main.types.ts'
import { Typography } from '@shared'

import styles from './Region.module.scss'

interface RegionProps {
  name: string
  correctionFactor: number
  onSelectRegion: (
    name: Subject['name'],
    correctionFactor: Subject['correctionFactor']
  ) => void
}

const Region = forwardRef<HTMLDivElement, RegionProps>(
  ({ name, correctionFactor, onSelectRegion }, ref) => {
    const handleClick = () => {
      onSelectRegion(name, correctionFactor)
    }

    return (
      <div onClick={handleClick} ref={ref} className={styles.container}>
        <Typography className={styles.typography} variant="text_16_r">
          {name}
        </Typography>
        <Typography variant="text_16_r" className={styles.typography}>
          {correctionFactor}
        </Typography>
      </div>
    )
  }
)

export default Region
