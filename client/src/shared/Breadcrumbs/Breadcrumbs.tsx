import styles from '@screens/WebReport/WebReport.module.scss'
import { ReactNode } from 'react'
import { Item } from './ui'

interface BreadcrumbsProps {
  children?: ReactNode
}

export const Breadcrumbs = ({ children }: BreadcrumbsProps) => {
  return <div className={styles.bread_crumbs}>{children}</div>
}

Breadcrumbs.Item = Item
