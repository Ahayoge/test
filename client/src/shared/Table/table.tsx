import styles from './table.module.scss';
import { Action, Column } from './model';
import { TableHeader } from './ui/tableHeader/tableHeader.tsx';
import { TableRows } from './ui/tableRows/tableRows.tsx';

interface TableProps<T> {
  columns: Column<T>[];
  data: T[];
  actions?: Action<T>[];
  onRowClick?: (row: T) => void;
  fetchNextPage?: () => void;
  hasNextPage?: boolean;
}

export const Table = <T,>(props: TableProps<T>) => (
  <div className={styles.container}>
    <div className={styles.table}>
      <TableHeader columns={props.columns} />
      <TableRows
        onRowClick={props.onRowClick}
        columns={props.columns}
        data={props.data}
        actions={props.actions}
        fetchNextPage={props.fetchNextPage}
        hasNextPage={props.hasNextPage}
      />
    </div>
  </div>
);
