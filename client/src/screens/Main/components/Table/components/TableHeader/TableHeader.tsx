import { Column, Subject } from '@screens/Main/Main.types.ts'

import styles from './TableHeader.module.scss'

interface TableHeaderProps<T extends Subject> {
  columns: Column<T>[]
}

export const TableHeader = <T extends Subject>(props: TableHeaderProps<T>) => (
  <div className={styles.tableRow}>
    {props.columns.map((column) => (
      <div key={column.title} className={styles.title}>
        {column.title}
      </div>
    ))}
  </div>
)
