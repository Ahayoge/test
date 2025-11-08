import { useCustomConsumerCtrl } from '@screens/Subject/hooks/CustomConsumer/useCustomConsumerCtrl.ts'
import { Dropdown, TextInput, Typography, ValidationForm } from '@shared'
import { useGetConsumerType } from '../../../hooks/CustomConsumer/useGetConsumerType'
import { ButtonMain } from '@screens/Main'
import CloseButton from '@assets/icons/close.svg?react'
import styles from './CustomConsumerForm.module.scss'
import { useRecoilValue } from 'recoil'
import sectionAtom from '@screens/Subject/atoms/section.atom.ts'
import { consumerCategory, consumerType } from '@screens/Subject/utils/custom.const.ts'
import { useCreateCustomConsumer } from '@screens/Subject/hooks/CustomConsumer/useCreateCustomConsumer.ts'

interface CustomConsumerForm {
  setOpened: (opened: boolean) => void
}

export const CustomConsumerForm = (props: CustomConsumerForm) => {
  const sectionsState = useRecoilValue(sectionAtom)

  const { fetchNextPage, data } = useGetConsumerType()
  const ctrl = useCustomConsumerCtrl(sectionsState.data, data)

  const { validationCtrl } = useCreateCustomConsumer(ctrl, props.setOpened)

  return (
    <ValidationForm errors={validationCtrl.errors} onSubmit={validationCtrl.handleSubmit}>
      <div className={styles.form}>
        <div className={styles.header_form}>
          <Typography tag="h2" variant="title_2">
            Создать потребителя
          </Typography>
          <CloseButton
            className={styles.close_icon}
            onClick={() => props.setOpened(false)}
          />
        </div>
        <div className={styles.box_form}>
          <div className={styles.fields_container}>
            <Typography variant="tittle_3" tag="p">
              Создание нового типа потребителя
            </Typography>
            <div className={styles.container}>
              <TextInput
                label="Название типа*"
                placeholder="Название типа потребителя"
                value={ctrl.state.name}
                name="name"
                onChange={ctrl.handleChange}
                style={{ width: '424px' }}
              />
              <Dropdown
                options={consumerType}
                onSelect={ctrl.handleChange}
                name="consumerType"
                selectedOption={ctrl.state.consumerType}
                label="Подтип потребителя"
                title="Выберите подтип"
                style={{ width: '424px' }}
              />
            </div>
            <div className={styles.container}>
              <Dropdown
                options={ctrl.state.groups!}
                selectedOption={ctrl.state.consumerGroup}
                onSelect={ctrl.handleChange}
                name="consumerGroup"
                label="Группа потребителя"
                title="Выберите группу"
                fetchNextPage={fetchNextPage}
                style={{ width: '424px' }}
              />
              <TextInput
                value={ctrl.state.installedCapacityPerUnit}
                name="installedCapacityPerUnit"
                onChange={ctrl.handleChange}
                label="Мощность, кВт*"
                placeholder="Мощность"
                style={{ width: '200px' }}
              />
              <TextInput
                value={ctrl.state.cosj}
                name="cosj"
                onChange={ctrl.handleChange}
                label="Cosj*"
                placeholder="Число от 0 до 1"
                type="number"
                style={{ width: '200px' }}
              />
            </div>
            <div className={styles.container}>
              <TextInput
                value={ctrl.state.measureUnit}
                name="measureUnit"
                onChange={ctrl.handleChange}
                label="Единица измерения*"
                placeholder="Штуки"
                style={{ width: '424px' }}
              />
              <Dropdown
                options={consumerCategory}
                selectedOption={ctrl.state.consumerCategory}
                onSelect={ctrl.handleChange}
                name="consumerCategory"
                label="Категория потребителя"
                title="Выберите категорию"
                fetchNextPage={fetchNextPage}
                style={{ width: '424px' }}
              />
            </div>
          </div>
          <div style={{ marginTop: '40px' }} className={styles.fields_container}>
            <Typography tag="p" variant="tittle_3">
              Добавление потребителя в секцию
            </Typography>
            <div className={styles.container}>
              <Dropdown
                options={ctrl.sectionOptions}
                onSelect={ctrl.handleChange}
                selectedOption={ctrl.state.sectionId}
                name="sectionId"
                label="Выберите секцию"
                title="Секция"
                style={{ width: '424px' }}
              />

              <TextInput
                value={ctrl.state.quantity}
                name="quantity"
                onChange={ctrl.handleChange}
                label="Количество*"
                placeholder="Количество"
                type="number"
                style={{ width: '200px' }}
              />
            </div>
          </div>
        </div>

        <div className={styles.button_container}>
          <ButtonMain className={styles.button_primary} variant="primary" type="submit">
            Создать
          </ButtonMain>
          <ButtonMain
            className={styles.button_link}
            variant="link"
            onClick={() => props.setOpened(false)}
          >
            Отменить
          </ButtonMain>
        </div>
      </div>
    </ValidationForm>
  )
}
