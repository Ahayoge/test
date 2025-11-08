import { Action, Column } from '../../model';
import styles from './tableRows.module.scss';
import { ActionsMenu } from '../actionsMenu/actionsMenu.tsx';
import { ReactNode, useEffect, useRef } from 'react';
import { useInView } from 'react-intersection-observer';

interface TableRowsProps<T> {
  columns: Column<T>[];
  data: T[];
  actions?: Action<T>[];
  onRowClick?: (row: T) => void;
  fetchNextPage?: () => void;
  hasNextPage?: boolean;
}

export const TableRows = <T,>(props: TableRowsProps<T>) => {
  const { inView, ref } = useInView();
  const tableRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (inView && props.hasNextPage && props.fetchNextPage) {
      props.fetchNextPage();
    }
  }, [inView, props.fetchNextPage, props.hasNextPage]);

  return (
    <div ref={tableRef}>
      {props.data?.map((row, rowIndex) => (
        <div key={rowIndex} className={styles.tableRow}>
          {props.columns.map((column) => {
            return (
              <div
                ref={ref}
                onClick={() => props.onRowClick && props.onRowClick(row)}
                key={column.dataIndex as string}
                className={styles.tableCell}
              >
                {row[column.dataIndex] as ReactNode}
              </div>
            );
          })}
          {props.actions && (
            <ActionsMenu actions={props.actions?.map((action) => ({ ...action, data: row }))} />
          )}
        </div>
      ))}
    </div>
  );
};
