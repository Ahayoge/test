import { useEffect, useState } from 'react';
import { useRecoilState } from 'recoil';

import PlusIcon from '@assets/icons/plus.svg?react';
import { ButtonMain, FormSubject } from '@screens/Main/components';
import { NoSubjects } from '@screens/Main/components/NoSubjects/NoSubjects.tsx';
import { Modal, Typography } from '@shared';
import { useGetSubjectsQuery } from '@utils';

import Loader from '../../shared/Loaders/Loader';

import styles from './Main.module.scss';
import { subjectsTableAtom } from '@screens/Main/atoms/Table.atom.ts';
import { Table } from '@screens/Main/components/Table/Table.tsx';
import { formatDate } from '@screens/Admin/utils';

const Main = () => {
  const { data, isSuccess, isPending } = useGetSubjectsQuery();
  const [opened, setOpened] = useState(false);

  const [subjects, setSubjects] = useRecoilState(subjectsTableAtom);
  const enrgySubjects = subjects.map((item) => ({
    ...item,
    createdAt: formatDate(item.createdAt)
  }));

  useEffect(() => {
    if (isSuccess) {
      setSubjects(data?.data);
    }
  }, [isSuccess, data?.data]);

  if (isPending) {
    return <Loader style={{ height: '80vh' }} />;
  }

  return (
    <div data-testid='MainPage' className={styles.container}>
      {enrgySubjects.length === 0 ? (
        <NoSubjects />
      ) : (
        <>
          <div className={styles.search_container}>
            <Typography tag='h1' variant='title_1' className={styles.typography}>
              Объекты
            </Typography>
            <ButtonMain
              className={styles.button}
              onClick={() => setOpened(true)}
              dataTestId='ButtonMainSubjectCreate'
            >
              <div className={styles.plus_icon}>
                <PlusIcon />
              </div>
              Добавить объект
            </ButtonMain>
            <Modal className={styles.modal} opened={opened} onClose={() => setOpened(false)}>
              <FormSubject variant='create' setOpened={setOpened} />
            </Modal>
          </div>
          <Table />
        </>
      )}
    </div>
  );
};

export default Main;
