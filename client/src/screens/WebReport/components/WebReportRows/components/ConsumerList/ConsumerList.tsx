import { Column } from '@screens/Main'
import { Consumers } from '@screens/WebReport'
import { getTableCellClass } from '@screens/WebReport/utils'

import styles from '../../WebReportsRows.module.scss'

interface ConsumerProps {
  consumers: Consumers[]
  columnsWebReport: Column<Consumers>[]
}

export const ConsumerList = ({ consumers, columnsWebReport }: ConsumerProps) => (
  <>
    {consumers?.map((consumer, index) => {
      const consumerWithIndex = { ...consumer, number: index + 1 }
      return (
        <div key={index} className={styles.tableRow}>
          {columnsWebReport?.map((column) => (
            <div key={column.dataIndex} className={getTableCellClass(column.dataIndex)}>
              {consumerWithIndex[column.dataIndex]}
            </div>
          ))}
        </div>
      )
    })}
  </>
)
