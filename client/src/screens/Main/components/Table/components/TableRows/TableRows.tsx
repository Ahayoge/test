import { ReactNode, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useRecoilState } from 'recoil';
import { Column, FormSubject, Subject } from '@screens/Main';
import { ActionsMenu } from '@screens/Main/components/Table/components/ActionsMenu/ActionsMenu.tsx';
import { DeleteModal } from '@screens/Main/components/Table/components/DeleteModal/DeleteModal.tsx';
import { Modal } from '@shared';
import { useDeleteSubjectMutation, useGetSubjectByIdQuery } from '@utils';
import styles from '../../Table.module.scss';
import stylesRows from './TableRows.module.scss';
import { subjectsTableAtom } from '@screens/Main/atoms/Table.atom.ts';
import { formatDate } from '@screens/Admin/utils';

export interface DeleteModalState {
  isOpen: boolean;
  subjectId: string | null;
}

interface TableRowsProps {
  columns: Column<Subject>[];
}

export const TableRows = ({ columns }: TableRowsProps) => {
  const navigate = useNavigate();
  const [subjects, setSubjects] = useRecoilState(subjectsTableAtom);
  const energySubjects = subjects.map((item) => ({
    ...item,
    createdAt: formatDate(item.createdAt) || ''
  }));
  const [editId, setEditId] = useState('');
  const [initialData, setInitialData] = useState<Omit<Subject, 'createdAt'> | null>(null);

  const [editModalState, setEditModalState] = useState<{ isOpen: boolean; id: string }>({
    isOpen: false,
    id: ''
  });
  const [deleteModalState, setDeleteModalState] = useState<DeleteModalState>({
    isOpen: false,
    subjectId: null
  });
  const { mutateAsync } = useDeleteSubjectMutation();
  const { data, refetch } = useGetSubjectByIdQuery(editId, {
    options: { enabled: !!editId }
  });

  useEffect(() => {
    if (data) {
      setInitialData({
        id: data.data.id,
        name: data.data.name,
        customer: data.data.customer,
        description: data.data.description,
        totalArea: data.data.totalArea,
        region: data.data.region,
        correctionFactor: data.data.correctionFactor
      });
    }
  }, [data]);

  const handleDeleteClick = async (id: string) => {
    await mutateAsync({ params: { id } });
    setSubjects(subjects.filter((el) => el.id !== id));
    setDeleteModalState({ isOpen: false, subjectId: null });
  };

  const handleUpdateClick = async (id: string) => {
    setEditId(id);
    await refetch();
    setEditModalState({ isOpen: true, id });
  };

  const handleCloseModal = () => {
    setEditModalState({ isOpen: false, id: '' });
    setEditId('');
  };

  return (
    <>
      {energySubjects &&
        energySubjects?.map((subject: Subject) => (
          <div data-testid='SubjectsList' key={subject.id} className={styles.tableRow}>
            {columns.map((column, columnIndex) => (
              <div
                key={columnIndex}
                className={styles.tableCell}
                onClick={() => navigate(`/energy/subject/${subject.id}`)}
                data-testid='SubjectElement'
              >
                {subject[column.dataIndex] as ReactNode}
              </div>
            ))}
            <ActionsMenu
              onEdit={() => handleUpdateClick(subject.id)}
              onDelete={() => setDeleteModalState({ isOpen: true, subjectId: subject.id })}
            />
            <Modal
              className={stylesRows.delete_modal}
              opened={deleteModalState.isOpen && deleteModalState.subjectId === subject.id}
              onClose={() => setDeleteModalState({ ...deleteModalState, isOpen: false })}
            >
              <DeleteModal
                setOpenedDeleteModal={setDeleteModalState}
                subjectId={deleteModalState.subjectId}
                handleDeleteClick={handleDeleteClick}
              />
            </Modal>
            <Modal
              className={stylesRows.modal}
              opened={editModalState.isOpen && editModalState.id === subject.id}
              onClose={handleCloseModal}
            >
              {editModalState.isOpen && initialData ? (
                <FormSubject
                  variant='edit'
                  initialData={initialData}
                  setOpened={() => setEditModalState({ isOpen: false, id: '' })}
                />
              ) : null}
            </Modal>
          </div>
        ))}
    </>
  );
};
