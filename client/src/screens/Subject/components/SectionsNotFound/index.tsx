import { useRecoilValue } from 'recoil'

import Add from '@assets/icons/add.svg?react'
import subjectAtom from '@screens/Subject/atoms/subject.atom.ts'
import { Button, Typography } from '@shared'

import styles from './sectionsNotFound.module.scss'

interface IProps {
  isOpen: () => void
}

const SectionsNotFound = (props: IProps) => {
  const subjectState = useRecoilValue(subjectAtom)
  return (
    <div className={styles.consumersContainer}>
      <div className={styles.missingData}>
        <Typography tag="h2" variant="title_2">
          {subjectState.name}
        </Typography>
        <Typography tag="p" variant="text_16_m">
          Создайте секцию и добавьте в него потребители, чтобы рассчитать нагрузку на сеть
        </Typography>
        <Button theme="primary" type="button" onClick={props.isOpen}>
          <Add /> Создать секцию
        </Button>
      </div>
    </div>
  )
}

export default SectionsNotFound
