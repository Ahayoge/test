import { useParams } from 'react-router-dom';

import FileDownloadIcon from '@assets/icons/file-download.svg?react';
import { ButtonMain } from '@screens/Main';
import SubjectInfo from '@screens/Subject/components/SubjectInfo';
import { WebReportHeader, WebReportRows } from '@screens/WebReport/components';
import { columnsWebReport } from '@screens/WebReport/utils';
import http from '@services/http';

import styles from './WebReport.module.scss';
import { urls } from '../../navigation/app.urls.ts';
import { Breadcrumbs } from '@shared';

const WebReport = () => {
  const { id } = useParams();

  const handleDownload = async () => {
    const { data } = await http.get(`subjects/report/${id}`, {
      responseType: 'blob'
    });
    const url = window.URL.createObjectURL(data);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'report';
    document.body.appendChild(a);
    a.click();
    a.remove();
    window.URL.revokeObjectURL(url);
  };

  return (
    <div className={styles.container_table}>
      <Breadcrumbs>
        <Breadcrumbs.Item sessionStorageClear to={urls.energy}>
          Объекты
        </Breadcrumbs.Item>
        <Breadcrumbs.Item to={`/energy/subject/${id}`}>Секции</Breadcrumbs.Item>
      </Breadcrumbs>
      <div className={styles.info_container}>
        <SubjectInfo />
        <div className={styles.button_container}>
          <ButtonMain className={styles.button} onClick={handleDownload}>
            <FileDownloadIcon />
            Скачать
          </ButtonMain>
        </div>
      </div>
      <div className={styles.table}>
        <WebReportHeader columnsWebReport={columnsWebReport} />
        <WebReportRows />
      </div>
    </div>
  );
};

export default WebReport;
