import { useRef, useState } from 'react'

import BucketIcon from '@assets/icons/bucket.svg?react'
import PenIcon from '@assets/icons/pen.svg?react'
import Points from '@assets/icons/points.svg?react'
import { useOnClickOutside } from '@screens/Main'
import { Typography } from '@shared'

import stylesRows from '@screens/Main/components/Table/components/TableRows/TableRows.module.scss'

interface MenuProps {
  onEdit: () => void
  onDelete: () => void
}

export const ActionsMenu = ({ onEdit, onDelete }: MenuProps) => {
  const [visible, setVisible] = useState(false)
  const menuRef = useRef(null)

  useOnClickOutside(menuRef, () => setVisible(false))

  return (
    <div ref={menuRef} className={stylesRows.menu}>
      <div onClick={() => setVisible(!visible)} className={stylesRows.points}>
        <Points />
      </div>
      {visible && (
        <div className={stylesRows.dropdown}>
          <div onClick={onEdit} className={stylesRows.actions_container}>
            <PenIcon />
            <Typography variant="text_14_m">Редактировать</Typography>
          </div>
          <div onClick={onDelete} className={stylesRows.actions_container}>
            <BucketIcon />
            <Typography variant="text_14_m">Удалить</Typography>
          </div>
        </div>
      )}
    </div>
  )
}
