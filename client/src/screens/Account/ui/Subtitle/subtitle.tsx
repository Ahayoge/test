import { Typography } from '@shared'
import PenIcon from '@assets/icons/pen.svg?react'
import styles from './subtitle.module.scss'
import { ViewType } from '@screens/Account/hoc'

interface SubtitleProps {
  subtitle: string
  viewType?: ViewType
  setViewType?: (viewType: ViewType) => void
}

export const Subtitle = (props: SubtitleProps) => (
  <div className={styles.container}>
    <Typography variant="title_2" tag="h2">
      {props.subtitle}
    </Typography>
    {props.viewType === 'static' && (
      <PenIcon
        className={styles.icon}
        onClick={() => {
          props.setViewType?.('edit')
        }}
      />
    )}
  </div>
)
