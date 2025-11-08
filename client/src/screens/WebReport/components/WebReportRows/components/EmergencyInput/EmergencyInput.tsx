import { columnsWebReport, Consumers, Inputs, Result } from '@screens/WebReport'
import { ConsumerList } from '@screens/WebReport/components/WebReportRows/components'
import { getTableCellClass } from '@screens/WebReport/utils'
import { Typography } from '@shared'

import stylesHeader from '../../../WebReportHeader/WebReportHeader.module.scss'
import styles from '../../WebReportsRows.module.scss'

interface SectionProps {
  name: Inputs['name']
  consumers: Consumers[]
  result: Result
}

export const EmergencyInput = ({ name, consumers, result }: SectionProps) => (
  <>
    <Typography variant="text_12_m" className={stylesHeader.section}>
      {name}
    </Typography>
    <ConsumerList consumers={consumers} columnsWebReport={columnsWebReport} />
    <div className={styles.tableRow}>
      {columnsWebReport.map((column) => (
        <div key={column.dataIndex} className={getTableCellClass(column.dataIndex)}>
          {result[column.dataIndex as keyof Result]}
        </div>
      ))}
    </div>
  </>
)
