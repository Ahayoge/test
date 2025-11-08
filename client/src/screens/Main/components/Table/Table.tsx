import { columns } from '@screens/Main/utils/const.ts'

import { TableHeader, TableRows } from './components'

import styles from '@screens/Main/components/Table/Table.module.scss'

export const Table = () => {
  return (
    <div className={styles.container}>
      <div className={styles.table}>
        <TableHeader columns={columns} />
        <TableRows columns={columns} />
      </div>
    </div>
  )
}
