import axios from 'axios';
import { useEffect, useMemo, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { useRecoilState, useSetRecoilState } from 'recoil';
import { toast } from 'sonner';

import BucketIcon from '@assets/icons/bucket.svg?react';
import PenIcon from '@assets/icons/pen.svg?react';
import { ButtonMain } from '@screens/Main';
import subjectApi from '@screens/Subject/api/subject.api.ts';
import sectionAtom from '@screens/Subject/atoms/section.atom.ts';
import subjectAtom from '@screens/Subject/atoms/subject.atom.ts';
import ConsumerForm from '@screens/Subject/components/Forms/ConsumerForm';
import SectionForm from '@screens/Subject/components/Forms/SectionForm';
import SectionsNotFound from '@screens/Subject/components/SectionsNotFound';
import SubjectInfo from '@screens/Subject/components/SubjectInfo';
import useConsumerAction from '@screens/Subject/hooks/Consumer/useConsumerAction.ts';
import useSectionAction from '@screens/Subject/hooks/Section/useSectionAction.ts';
import sectionConst from '@screens/Subject/utils/section.const.tsx';
import { webReportAtom } from '@screens/WebReport/WebReport.atom.ts';
import { AddButton, Breadcrumbs, Button, Modal, ModalForm, Typography } from '@shared';
import { useQuery } from '@tanstack/react-query';
import { useCalculateMutation } from '@utils';
import CopyIcon from '@assets/icons/copy.svg?react';

import Loader from '../../shared/Loaders/Loader';
import { IButtonMenu, TableTree } from '../../shared/TableTree';

import styles from './subject.module.scss';
import sectionApi from '@screens/Subject/api/section.api.ts';
import { CustomConsumerForm } from '@screens/Subject/components/Forms/CustomConsumerForm/CustomConsumerForm.tsx';
import { urls } from '../../navigation/app.urls.ts';
import { ConsumerModel } from '@generatedapi';

const Subject = () => {
  const params = useParams();
  const { id } = useParams();
  const navigate = useNavigate();
  const setSubjectIdState = useSetRecoilState(subjectAtom);
  const [sectionsState, setSectionsState] = useRecoilState(sectionAtom);
  const setWebReport = useSetRecoilState(webReportAtom);

  // TODO Убрать лишнее, закинуть что то в контекст
  const [opened, setOpened] = useState(false);
  const [typeModal, setTypeModal] = useState('section');
  const [typeForm, setTypeForm] = useState('create');
  const [consumer, setConsumer] = useState<any>({});
  const [section, setSection] = useState<any>({});
  const [typeDeleteModal, setTypeDeleteModal] = useState('');
  const [openDeleteModal, setOpenDeleteModal] = useState(false);
  const [deleteConsumerId, setDeleteConsumerId] = useState('');
  const [deleteSectionId, setDeleteSectionId] = useState('');
  const [customModal, setCustomModal] = useState(false);

  const { remove: removeSection } = useSectionAction();
  const { remove: removeConsumer, copy } = useConsumerAction();

  const { mutateAsync } = useCalculateMutation();

  const sectionLength = useMemo(() => {
    return sectionsState.data.length + 1;
  }, [sectionsState.data]);

  // TODO закинуть в другой файл
  const ButtonMenuSection: IButtonMenu[] = [
    {
      label: 'Редактировать',
      onClick: (item: any) => {
        setSection(item);
        setTypeModal('section');
        setTypeForm('edit');
        setOpened(true);
      },
      buttonContent: <PenIcon />
    },
    {
      label: 'Удалить',
      onClick: (item: any) => {
        setDeleteSectionId(item.id);
        setOpenDeleteModal(true);
        setTypeDeleteModal('section');
      },
      buttonContent: <BucketIcon />
    }
  ];

  // TODO закинуть в другой файл
  const ButtonMenuConsumer: IButtonMenu[] = [
    {
      label: 'Редактировать',
      onClick: (item: any) => {
        setConsumer(item);
        setTypeModal('consumer');
        setTypeForm('edit');
        setOpened(true);
      },
      buttonContent: <PenIcon />
    },
    {
      label: 'Удалить',
      onClick: (item: any) => {
        setDeleteSectionId(item.sectionId);
        setDeleteConsumerId(item.id);
        setOpenDeleteModal(true);
        setTypeDeleteModal('consumer');
      },
      buttonContent: <BucketIcon />
    },
    {
      label: 'Копировать',
      onClick: (item: ConsumerModel) => {
        setConsumer(item);
        copy({
          consumerId: item.id,
          sectionId: item.sectionId
        });
        toast.success(`Потребитель ${item.name} скопирован`);
      },
      buttonContent: <CopyIcon />
    }
  ];

  // TODO убрать эти запросы
  const getSubjectId = useQuery({
    queryKey: ['subjectId', params.id],
    queryFn: () => subjectApi.getSubjectById(params.id)
  });

  const getSections = useQuery({
    queryKey: ['sections', params.id],
    queryFn: () => sectionApi.getSections(params.id)
  });

  // TODO закинуть в другой файл
  const handleCalculate = async () => {
    try {
      const { data, status } = await mutateAsync({
        params: {
          id
        }
      });

      if (status === 200) {
        navigate(`/energy/web-report/${getSubjectId?.data?.id}`);
        setWebReport(data);
        sessionStorage.setItem('web-report', JSON.stringify(data));
      }
    } catch (error) {
      if (axios.isAxiosError(error) && error.response?.status === 400) {
        toast.error('Ошибка вычисления, проверьте корректность потребителей');
      }
    }
  };

  // TODO убрать
  useEffect(() => {
    if (getSubjectId.isSuccess) {
      setSubjectIdState((prev) => ({
        ...prev,
        id: getSubjectId.data.id,
        name: getSubjectId.data.name,
        description: getSubjectId.data.description,
        customer: getSubjectId.data.customer,
        totalArea: getSubjectId.data.totalArea,
        region: getSubjectId.data.region,
        loaded: true,
        correctionFactor: getSubjectId.data.correctionFactor,
        createdAt: getSubjectId.data.createdAt
      }));
      sessionStorage.setItem('subject-info', JSON.stringify(getSubjectId.data));
    }
  }, [getSubjectId.isSuccess, getSubjectId.data]);

  // TODO убрать
  useEffect(() => {
    if (getSections.isSuccess) {
      setSectionsState((prev) => ({
        ...prev,
        data: [...getSections.data],
        loaded: true
      }));
    }
  }, [getSections.isSuccess, getSections.data]);

  return getSubjectId.isFetching && getSections.isFetching ? (
    <Loader style={{ height: '80vh' }} />
  ) : (
    <div data-testId='SubjectPage' className={styles.container}>
      <Breadcrumbs>
        <Breadcrumbs.Item to={urls.energy}>Объекты</Breadcrumbs.Item>
      </Breadcrumbs>
      <div className={styles.top}>
        <SubjectInfo />
        {sectionsState.data.length !== 0 && (
          <>
            <div className={styles.buttons}>
              <ButtonMain
                className={styles.button_main}
                variant='primary'
                onClick={handleCalculate}
              >
                Сформировать расчеты
              </ButtonMain>
              <div className={styles.buttons_group}>
                <AddButton
                  onClick={() => {
                    setOpened(true);
                    setTypeForm('create');
                    setTypeModal('section');
                  }}
                >
                  Добавить секцию
                </AddButton>
                <AddButton
                  onClick={() => {
                    setOpened(true);
                    setTypeForm('create');
                    setTypeModal('consumer');
                  }}
                  data-testid='AddConsumerButton'
                >
                  Добавить потребителя
                </AddButton>
              </div>
            </div>
          </>
        )}
      </div>
      {sectionsState.data?.length === 0 ? (
        <SectionsNotFound
          isOpen={() => {
            setTypeForm('create');
            setOpened(true);
          }}
        />
      ) : (
        <TableTree
          ButtonMenuGroup={ButtonMenuSection}
          ButtonMenuLeaf={ButtonMenuConsumer}
          data={sectionsState.data ?? []}
          childrenKey='consumers'
          parentIdKey='id'
          headerMain={sectionConst.HeaderMain}
          headerGroups={sectionConst.HeaderGroups}
          headerLeafs={sectionConst.HeaderLeafs}
        />
      )}
      {typeModal === 'section' ? (
        <ModalForm
          className={styles.modal}
          onClose={() => {
            setOpened(false);
            setSection({});
          }}
          title={typeForm === 'create' ? 'Создать секцию' : 'Редактировать секцию'}
          isOpened={opened}
        >
          <SectionForm
            sectionLength={sectionLength}
            section={section}
            actionType={typeForm}
            onClose={() => {
              setOpened(false);
              setSection({});
            }}
          />
        </ModalForm>
      ) : (
        <ModalForm
          className={styles.modalConsumer}
          onClose={() => {
            setOpened(false);
            setConsumer({});
          }}
          title={typeForm === 'create' ? 'Создать потребителя' : 'Редактировать потребителя'}
          isOpened={opened}
        >
          <ConsumerForm
            consumer={consumer}
            actionType={typeForm}
            onClose={() => {
              setOpened(false);
              setConsumer({});
            }}
            customModal={customModal}
            setCustomModal={setCustomModal}
            subjectId={id!}
            opened={opened}
          />
        </ModalForm>
      )}
      <Modal
        className={styles.custom_modal}
        opened={customModal}
        onClose={() => setCustomModal(false)}
      >
        <CustomConsumerForm setOpened={setCustomModal} />
      </Modal>
      {typeDeleteModal === 'section' ? (
        <ModalForm
          className={styles.deleteModal}
          onClose={() => {
            setOpenDeleteModal(false);
            setDeleteSectionId('');
          }}
          title='Удалить секцию'
          isOpened={openDeleteModal}
        >
          <div className={styles.deleteModalText}>
            <Typography tag='p' variant='text_16_r'>
              Вы уверены, что хотите удалить секцию Название секции и все данные о ней? Будут также
              удалены относящиеся к ней потребители
            </Typography>
            <Typography tag='p' variant='text_16_r'>
              После удаления восстановить секцию будет невозможно
            </Typography>
          </div>
          <div className={styles.buttonsDelete}>
            <Button
              onClick={() => {
                removeSection(deleteSectionId);
                setOpenDeleteModal(false);
                setTypeDeleteModal('');
                setDeleteSectionId('');
              }}
              style={{ padding: '0', width: '117px', height: '48px' }}
              type='button'
              theme='primary'
            >
              Удалить
            </Button>
            <Button
              style={{ padding: '0', border: 'none', width: '117px', height: '48px' }}
              onClick={() => setOpenDeleteModal(false)}
              theme='secondary'
            >
              Отмена
            </Button>
          </div>
        </ModalForm>
      ) : (
        <ModalForm
          className={styles.deleteModal}
          onClose={() => {
            setOpenDeleteModal(false);
            setDeleteConsumerId('');
            setTypeDeleteModal('');
            setDeleteSectionId('');
          }}
          title='Удалить потребителя'
          isOpened={openDeleteModal}
        >
          <div className={styles.deleteModalText}>
            <Typography tag='p' variant='text_16_r'>
              Вы уверены, что хотите удалить потребитель Тип потребителя и все данные о нем?
            </Typography>
            <Typography tag='p' variant='text_16_r'>
              После удаления восстановить потребитель будет невозможно
            </Typography>
          </div>
          <div className={styles.buttonsDelete}>
            <Button
              style={{ padding: '0', width: '117px', height: '48px' }}
              onClick={() => {
                removeConsumer(deleteSectionId, deleteConsumerId);
                setOpenDeleteModal(false);
                setTypeDeleteModal('');
                setDeleteConsumerId('');
                setDeleteSectionId('');
              }}
              type='button'
              theme='primary'
            >
              Удалить
            </Button>
            <Button
              style={{ padding: '0', border: 'none', width: '117px', height: '48px' }}
              onClick={() => setOpenDeleteModal(false)}
              theme='secondary'
            >
              Отмена
            </Button>
          </div>
        </ModalForm>
      )}
    </div>
  );
};

export default Subject;
