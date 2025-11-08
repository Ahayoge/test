import styles from './actionsMenu.module.scss'
import { Action } from '../../model'
import { useRef, useState } from 'react'
import { useOnClickOutside } from '@screens/Main'
import DotsIcon from '@assets/icons/dots.svg?react'
import { Typography } from '@shared'

interface ActionMenuProps<T> {
  actions: Action<T>[]
}

export const ActionsMenu = <T,>({ actions }: ActionMenuProps<T>) => {
  const [visible, setVisible] = useState(false)
  const menuRef = useRef(null)

  useOnClickOutside(menuRef, () => setVisible(false))

  return (
    <div ref={menuRef} className={styles.menu}>
      <span className={styles.pointsContainer}>
        <div onClick={() => setVisible(!visible)} className={styles.points}>
          <DotsIcon />
        </div>
      </span>
      {visible && (
        <div className={styles.dropdown}>
          {actions.map((action, index) => (
            <div
              key={index}
              className={styles.actionItem}
              onClick={() => {
                action.handler(action.data!)
                setVisible(false)
              }}
            >
              <div className={styles.svg}>{action.icon && <action.icon />}</div>
              <Typography variant="text_14_r" tag="p">
                {action.label}
              </Typography>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}
