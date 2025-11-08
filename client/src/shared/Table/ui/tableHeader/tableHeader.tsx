import { Column } from '../../model'
import styles from './tableHeader.module.scss'

interface TableHeaderProps<T> {
  columns: Column<T>[]
}

export const TableHeader = <T,>({ columns }: TableHeaderProps<T>) => (
  <div className={styles.tableRow}>
    {columns.map((column) => (
      <div key={column.title} className={styles.title}>
        {column.title}
      </div>
    ))}
  </div>
)
