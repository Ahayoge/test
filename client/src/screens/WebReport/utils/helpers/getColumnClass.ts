import { Column } from '@screens/Main'
import { cn } from '@utils'

import styles from '../../components/WebReportHeader/WebReportHeader.module.scss'
import stylesTableCell from '../../components/WebReportRows/WebReportsRows.module.scss'

export const getColumnClass = <T>(dataIndex: Column<T>['dataIndex']) => {
  switch (dataIndex) {
    case 'number':
      return cn(styles.title, styles.title_number)
    case 'name':
      return cn(styles.title, styles.title_name)
    default:
      return cn(styles.title, styles.rest)
  }
}

export const getTableCellClass = <T>(dataIndex: Column<T>['dataIndex']) => {
  switch (dataIndex) {
    case 'number':
      return cn(stylesTableCell.tableCell, stylesTableCell.tableCell_number)
    case 'name':
      return cn(stylesTableCell.tableCell, stylesTableCell.tableCell_name)
    default:
      return cn(stylesTableCell.tableCell, stylesTableCell.rest)
  }
}

export const getTableCellResultClass = <T>(dataIndex: Column<T>['dataIndex']) => {
  switch (dataIndex) {
    case 'number':
      return cn(stylesTableCell.tableCell, stylesTableCell.tableCell_number)
    case 'name':
      return cn(stylesTableCell.tableCell, stylesTableCell.tableCell_name_result)
    case 'quantity':
      return cn(stylesTableCell.tableCell, stylesTableCell.rest_result)
    case 'installedCapacityPerUnit':
      return cn(stylesTableCell.tableCell, stylesTableCell.rest_result)
    case 'installedCapacity':
      return cn(stylesTableCell.tableCell, stylesTableCell.rest_result)
    case 'correctionFactor':
      return cn(stylesTableCell.tableCell, stylesTableCell.rest_result)
    case 'demandFactor':
      return cn(stylesTableCell.tableCell, stylesTableCell.rest_result)
    default:
      return cn(stylesTableCell.tableCell, stylesTableCell.rest)
  }
}
