import { useRecoilValue } from 'recoil';

import knownConsumersAtom from '@screens/Subject/atoms/knownConsumers.atom.ts';
import sectionAtom from '@screens/Subject/atoms/section.atom.ts';
import { IConsumer } from '@screens/Subject/types/consumer.types.ts';
import { Autocomplete, Button, Dropdown, TextInput, ValidationForm } from '@shared';

import s from './consumerForm.module.scss';
import useConsumerCtrl from '@screens/Subject/hooks/Consumer/useConsumerCtrl.ts';
import { useInfinityQueryConsumers } from '@screens/Subject/hooks/Consumer/useInfinityQueryConsumers.ts';
import { useConsumerMutationAction } from '@screens/Subject/hooks/Consumer/useConsumerMutationAction.ts';

interface IProps {
  consumer?: IConsumer;
  actionType: string;
  onClose: () => void;
  customModal: boolean;
  setCustomModal: (value: boolean) => void;
  subjectId: string;
  opened: boolean;
}

const ConsumerForm = (props: IProps) => {
  const sectionsState = useRecoilValue(sectionAtom);
  const knownConsumersState = useRecoilValue(knownConsumersAtom);
  const ctrl = useConsumerCtrl(
    props.consumer,
    knownConsumersState.items,
    sectionsState.data,
    props.actionType
  );

  const { hasNextPage, fetchNextPage, consumersName } = useInfinityQueryConsumers(
    ctrl.consumerState.knownConsumerTitle
  );

  const { validationCtrl } = useConsumerMutationAction(
    props.onClose,
    props.actionType,
    ctrl,
    props.consumer,
    consumersName
  );

  const handleActionClick = () => {
    props.onClose();
    props.setCustomModal(true);
  };

  return (
    <ValidationForm
      errors={validationCtrl.errors}
      onSubmit={validationCtrl.handleSubmit}
      className={s.container}
    >
      <>
        <div className={s.row}>
          <div style={{ width: '424px' }}>
            <Autocomplete
              data={consumersName!}
              name='knownConsumerTitle'
              label='Тип потребителя'
              placeholder='Выберите тип'
              value={ctrl.consumerState.knownConsumerTitle}
              onChange={ctrl.handleChange}
              fetchNextPage={fetchNextPage}
              hasNextPage={hasNextPage}
              style={{ width: '424px' }}
              action='Добавить потребителя'
              handleActionClick={handleActionClick}
              dataTestId='ConsumersTypeList'
            />
          </div>
          {ctrl.consumerState.knownConsumerTitle && (
            <div style={{ width: '100%' }} className={s.row}>
              <TextInput
                value={ctrl.consumerState.installedCapacityPerUnit.toString()}
                type='number'
                name='installedCapacityPerUnit'
                onChange={ctrl.handleChange}
                label={`Мощность${ctrl.consumerState.powerMeasureUnit ? `, ${ctrl.consumerState.powerMeasureUnit} ` : ''}`}
                placeholder='Мощность'
              />
              <TextInput
                value={ctrl.consumerState.quantity}
                type='number'
                name='quantity'
                onChange={ctrl.handleChange}
                label={`Количество${ctrl.consumerState.quantityMeasureUnit ? `, ${ctrl.consumerState.quantityMeasureUnit} ` : ''}`}
                placeholder='Количество'
              />
            </div>
          )}
        </div>
        {ctrl.consumerState.knownConsumerTitle && (
          <div className={s.row}>
            <TextInput
              value={ctrl.consumerState.customName}
              name='customName'
              onChange={ctrl.handleChange}
              label='Наименование пользователя'
              placeholder='Наименование пользователя'
              style={{ width: '424px' }}
            />
            <Dropdown
              style={{ width: '590px' }}
              options={ctrl.consumerState.sectionList}
              onSelect={ctrl.handleChange}
              selectedOption={ctrl.consumerState.sectionId}
              name='sectionId'
              label='Выберите секцию'
              title='Секция'
            />
          </div>
        )}
        <div className={s.buttons}>
          <Button
            style={{ padding: '0', width: '117px', height: '48px' }}
            type='submit'
            theme='primary'
          >
            {props.actionType === 'create' ? 'Создать' : 'Сохранить'}
          </Button>
          <Button
            style={{ padding: '0', border: 'none', width: '117px', height: '48px' }}
            onClick={props.onClose}
            theme='secondary'
          >
            Отмена
          </Button>
        </div>
      </>
    </ValidationForm>
  );
};

export default ConsumerForm;
