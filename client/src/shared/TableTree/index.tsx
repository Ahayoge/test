import { useMemo } from 'react';

import { ButtonMenu } from '@shared';
import { distributionToLeafAndGroup } from '@utils';

import styles from './tableTree.module.scss';

export interface Column<T extends Record<string, any>> {
  title: string;
  dataIndex: keyof T;
}

export interface IButtonMenu {
  label: string;
  onClick: (item: any) => void;
  buttonContent?: JSX.Element;
}

interface IProps<T extends Record<string, any>, U extends Record<string, any>> {
  headerMain: Column<any>[];
  headerLeafs: Column<T>[];
  headerGroups: Column<U>[];
  data: U[];
  parentIdKey: string;
  childrenKey: string;
  ButtonMenuGroup: IButtonMenu[];
  ButtonMenuLeaf: IButtonMenu[];
}

export const TableTree = <T extends Record<string, any>, U extends Record<string, any>>(
  props: IProps<T, U>
) => {
  const { leafs, groups } = useMemo(() => {
    return distributionToLeafAndGroup(props.data, props.parentIdKey, props.childrenKey);
  }, [props.data]);

  const renderTableHeader = () => {
    return (
      <div className={styles.tableHeader}>
        {props.headerMain.map((item, index) => (
          <div key={index} className={styles.tableCell}>
            {item.title}
          </div>
        ))}
      </div>
    );
  };

  const renderTableRow = () => {
    return (
      <>
        {groups.map((group, index) => (
          <div className={styles.tableRow} key={index}>
            {renderGroupRow(group, props.headerGroups)}
            {leafs
              .filter((leaf) => leaf.parentId === group[props.parentIdKey])
              .map((leaf) => (
                <>
                  <div className={styles.tableRowChild} key={index}>
                    {renderLeafRow(leaf, props.headerLeafs)}
                    <ButtonMenu className={styles.table} item={leaf} items={props.ButtonMenuLeaf} />
                  </div>
                </>
              ))}
          </div>
        ))}
      </>
    );
  };

  const renderGroupRow = (group: any, headers: Column<U>[]) => {
    return (
      <>
        {headers.map((header, index) => (
          <>
            <div data-testid='SectionElement' key={index} className={styles.tableCellParent}>
              {group[header.dataIndex]}
              <ButtonMenu className={styles.table} item={group} items={props.ButtonMenuGroup} />
            </div>
          </>
        ))}
      </>
    );
  };

  const renderLeafRow = (leaf: any, headers: Column<T>[]) => {
    return (
      <>
        {headers.map((header, index) => (
          <div data-testid='ConsumerElement' key={index} className={styles.tableCell}>
            {leaf[header.dataIndex]}
          </div>
        ))}
      </>
    );
  };

  return (
    <div className={styles.tableContainer}>
      {renderTableHeader()}
      <div className={styles.table}>{renderTableRow()}</div>
    </div>
  );
};
