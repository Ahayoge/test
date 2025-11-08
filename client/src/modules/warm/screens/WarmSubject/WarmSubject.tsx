import styles from '@screens/Main/Main.module.scss';
import { Modal, Table, Typography } from '@shared';
import PlusIcon from '@assets/icons/plus.svg?react';
import { useEffect, useState } from 'react';
import { SubjectForm } from './components/SubjectForm/SubjectForm.tsx';
import { useRecoilState } from 'recoil';
import { warmSubjectsTableAtom } from './atoms/warmSubject.ts';
import { columns } from './utils/const.ts';
import { ButtonMain } from '@screens/Main';
import Loader from '../../../../shared/Loaders/Loader';
import { useGetWarmSubjectsQuery } from '../../../../utils/api/hooks/warmSubject/useGetWarmSubjectQuery.ts';
import { NoSubjects } from '@screens/Main/components/NoSubjects/NoSubjects.tsx';
import { formatDate } from '@screens/Admin/utils';

const WarmSubject = () => {
  const [opened, setOpened] = useState(false);
  const { data, isSuccess, isPending } = useGetWarmSubjectsQuery();
  const [subjects, setSubjects] = useRecoilState(warmSubjectsTableAtom);

  const warmSubjects = subjects.map((item) => ({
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
    <div>
      <div data-testid='MainPage' className={styles.container}>
        {warmSubjects.length === 0 ? (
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
                <SubjectForm variant='create' setOpened={setOpened} />
              </Modal>
            </div>
            <Table columns={columns} data={warmSubjects!} />
          </>
        )}
      </div>
    </div>
  );
};

export default WarmSubject;
