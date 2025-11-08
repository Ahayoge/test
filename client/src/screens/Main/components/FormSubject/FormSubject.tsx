import CloseButton from '@assets/icons/close.svg?react';
import { ButtonMain, classnames, Subject, useDebounce } from '@screens/Main';
import {
  TextInput,
  Typography,
  useValidationCtrl,
  validation,
  ValidationForm,
  Autocomplete
} from '@shared';
import { cn, useRegionInfinityQuery } from '@utils';

import styles from './FormSubject.module.scss';
import { useMainCtrl } from '@screens/Main/hooks/useMainCtrl.ts';
import { useMainAction } from '@screens/Main/hooks/useMainAction.ts';
import { useEffect } from 'react';

interface FormObjectProps {
  variant: 'create' | 'edit';
  initialData?: Omit<Subject, 'createdAt'>;
  setOpened: (opened: boolean) => void;
}

export const FormSubject = ({ variant, setOpened, initialData }: FormObjectProps) => {
  const ctrl = useMainCtrl(initialData);
  const { create, update } = useMainAction();
  const debounce = useDebounce(ctrl.state.region, 400);

  const { data: regionsList, fetchNextPage, hasNextPage } = useRegionInfinityQuery(debounce);

  const handleSubmit = () => {
    if (variant === 'create') {
      create({
        name: ctrl.state.name,
        customer: ctrl.state.customer,
        region: ctrl.state.region,
        correctionFactor: ctrl.state.correctionFactor,
        description: ctrl.state.description,
        totalArea: String(ctrl.state.totalArea || 0)
      });
    } else {
      update({
        id: initialData?.id || ctrl.state.id,
        name: ctrl.state.name,
        customer: ctrl.state.customer,
        region: ctrl.state.region,
        correctionFactor: ctrl.state.correctionFactor,
        description: ctrl.state.description,
        totalArea: ctrl.state.totalArea || 0
      });
    }
    setOpened(false);
  };

  console.log('regionList', regionsList);

  useEffect(() => {
    if (ctrl.state.region && regionsList) {
      const selectedRegion = regionsList.find((region) => region.name === ctrl.state.region);
      if (selectedRegion) {
        ctrl.setState((prevState) => ({
          ...prevState,
          correctionFactor: selectedRegion.correctionFactor
        }));
      }
    }
  }, [ctrl.state.region, regionsList]);

  const result = regionsList?.map((region) => region.name);
  const validationCtrl = useValidationCtrl(
    handleSubmit,
    ctrl.state,
    {
      name: validation.validateName,
      region: (region) => validation.validateRegion(region, result!)
    },
    ctrl.currentKey
  );

  return (
    <ValidationForm errors={validationCtrl.errors} onSubmit={validationCtrl.handleSubmit}>
      <div className={styles.form}>
        <div className={styles.header_form}>
          <Typography tag='h2' variant='title_2'>
            {variant === 'create' ? 'Создание объекта' : 'Редактирование объекта'}
          </Typography>
          <CloseButton className={styles.close_icon} onClick={() => setOpened(false)} />
        </div>

        <div className={styles.fields_container}>
          <div>
            <Typography className={styles.typography} variant='text_16_r'>
              Общая информация
            </Typography>
            <div className={styles.container}>
              <TextInput
                name='name'
                value={ctrl.state.name}
                label='Название*'
                placeholder='Название объекта'
                onChange={ctrl.handleChange}
                dataTestId='InputSubjectName'
              />
              <TextInput
                name='customer'
                value={ctrl.state.customer}
                label='Заказчик'
                placeholder='Заказчик'
                className={styles.text_input}
                onChange={ctrl.handleChange}
                dataTestId='InputSubjectCustomer'
              />
            </div>
          </div>

          <div className={styles.location}>
            <Typography className={styles.typography} variant='text_16_r'>
              Расположение
            </Typography>

            <div className={styles.container}>
              <Autocomplete
                data={regionsList!}
                name='region'
                value={ctrl.state.region}
                onChange={ctrl.handleChange}
                fetchNextPage={fetchNextPage}
                hasNextPage={hasNextPage}
                label='Регион*'
                placeholder='Выберите регион'
                getDisplayValue={(item) => item.displayName}
                getValue={(item) => item.name}
                dataTestId='InputSubjectRegion'
              />

              <Typography
                className={classnames(styles.complete_container, {
                  [styles.hide]: !!validationCtrl.errors.region
                })}
                variant='text_12_m'
              >
                Поправочный коэффициент: {ctrl.state.correctionFactor}
              </Typography>

              <TextInput
                name='description'
                value={ctrl.state.description}
                onChange={ctrl.handleChange}
                label='Примечание'
                placeholder='Дополнительная информация об объекте'
                dataTestId='InputSubjectDescription'
              />
            </div>
          </div>

          <>
            <Typography className={styles.typography} variant='text_16_r'>
              Подробности
            </Typography>

            <div className={styles.container}>
              <TextInput
                name='totalArea'
                value={String(ctrl.state.totalArea)}
                label='Площадь'
                type='number'
                placeholder='Площадь объекта'
                onChange={ctrl.handleChange}
                style={{ width: '420px' }}
                dataTestId='InputSubjectTotalArea'
              />
            </div>
          </>
        </div>

        <div className={styles.button_container}>
          <ButtonMain
            className={cn({
              [styles.button_primary]: variant === 'create',
              [styles.button_primary_edit]: variant === 'edit'
            })}
            variant='primary'
            type='submit'
            dataTestId='ButtonMainSubjectSubmit'
          >
            {variant === 'create' ? 'Создать' : 'Сохранить'}
          </ButtonMain>
          <ButtonMain
            className={styles.button_link}
            variant='link'
            onClick={() => setOpened(false)}
            dataTestId='ButtonMainSubjectCancel'
          >
            Отменить
          </ButtonMain>
        </div>
      </div>
    </ValidationForm>
  );
};
