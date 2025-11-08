import {
  Autocomplete,
  TextInput,
  Typography,
  useValidationCtrl,
  validation,
  ValidationForm
} from '@shared';
import styles from '@screens/Main/components/FormSubject/FormSubject.module.scss';
import { ButtonMain, classnames } from '@screens/Main';
import { cn } from '@utils';
import { useWarmSubjectCtrl } from '../../hooks/useWarmSubjectCtrl.ts';
import CloseButton from '@assets/icons/close.svg?react';
import { useEffect } from 'react';
import { useWarmInfinityQuery } from '../../hooks/useWarmInfinityQuery.ts';
import { useWarmSubjectAction } from '../../hooks/useWarmSubjectActions.ts';

type VariantForm = 'create' | 'edit';

interface SubjectFormProps {
  variant: VariantForm;
  setOpened: (opened: boolean) => void;
}

export const SubjectForm = ({ variant, setOpened }: SubjectFormProps) => {
  const ctrl = useWarmSubjectCtrl();
  const { create } = useWarmSubjectAction();
  const { warmSubject, fetchNextPage, hasNextPage } = useWarmInfinityQuery(ctrl);

  useEffect(() => {
    if (ctrl.state.region && warmSubject) {
      const selectedRegion = warmSubject.find((region) => region.name === ctrl.state.region);
      if (selectedRegion) {
        ctrl.setState((prevState) => ({
          ...prevState,
          temperature: selectedRegion.temperature
        }));
      }
    }
  }, [ctrl.state.region, warmSubject]);

  const handleSubmit = () => {
    if (variant === 'create') {
      create({
        name: ctrl.state.name,
        customer: ctrl.state.customer,
        region: ctrl.state.region,
        temperature: Number(ctrl.state.temperature || 0),
        totalArea: Number(ctrl.state.totalArea || 0)
      });
    }
    setOpened(false);
  };

  const result = warmSubject?.map((region) => region.name);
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
                data={warmSubject!}
                name='region'
                value={ctrl.state.region}
                onChange={ctrl.handleChange}
                fetchNextPage={fetchNextPage}
                hasNextPage={hasNextPage}
                label='Регион*'
                placeholder='Выберите регион'
                getDisplayValue={(item) => item.name}
                getValue={(item) => item.name}
                style={{ width: '420px' }}
              />

              <Typography
                className={classnames(styles.complete_container, {
                  [styles.hide]: !!validationCtrl.errors.region
                })}
                variant='text_12_m'
              >
                Температура: {ctrl.state.temperature}
              </Typography>

              <TextInput
                name='totalArea'
                value={String(ctrl.state.totalArea)}
                label='Площадь'
                type='number'
                placeholder='Площадь объекта'
                onChange={ctrl.handleChange}
                dataTestId='InputSubjectTotalArea'
              />
            </div>
          </div>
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
            dataTestId='ButtonMainSubjectCancel'
          >
            Отменить
          </ButtonMain>
        </div>
      </div>
    </ValidationForm>
  );
};
