import { Column } from '@screens/Main'
import { getColumnClass } from '@screens/WebReport/utils/helpers/getColumnClass.ts'
import { Typography } from '@shared'

import styles from '../WebReportRows/WebReportsRows.module.scss'

interface WebReportHeaderProps<T> {
  columnsWebReport: Column<T>[]
}

export const WebReportHeader = <T,>({ columnsWebReport }: WebReportHeaderProps<T>) => {
  return (
    <div className={styles.tableRow}>
      {columnsWebReport.map((column) => (
        <Typography
          variant="text_10_m"
          className={getColumnClass(column.dataIndex)}
          key={column.title}
        >
          {column.title}
        </Typography>
      ))}
    </div>
  )
}
