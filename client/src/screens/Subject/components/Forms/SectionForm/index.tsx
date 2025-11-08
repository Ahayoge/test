import { useParams } from 'react-router-dom'

import useSectionAction from '@screens/Subject/hooks/Section/useSectionAction.ts'
import useSectionCtrl from '@screens/Subject/hooks/Section/useSectionCtrl.ts'
import { ISection } from '@screens/Subject/types/section.types.ts'
import { Button, TextInput, useValidationCtrl, validation, ValidationForm } from '@shared'

import s from './sectionForm.module.scss'

interface IProps {
  sectionLength?: number
  section?: ISection
  actionType: string
  onClose: () => void
}

const SectionForm = (props: IProps) => {
  const params = useParams()
  const ctrl = useSectionCtrl(props.section, props.sectionLength)
  const { create, update } = useSectionAction()

  const handleSubmit = () => {
    if (props.actionType === 'create') {
      create({
        name: ctrl.sectionState.name,
        subjectId: params.id,
        floors: Number(ctrl.sectionState.floors),
        powerLimit:
          Number(ctrl.sectionState.powerLimit) < 0 ? 0 : Number(ctrl.sectionState.powerLimit),
        consumers: [],
      })
    } else {
      update({
        id: ctrl.sectionState.id,
        name: ctrl.sectionState.name,
        floors: Number(ctrl.sectionState.floors),
        powerLimit:
          Number(ctrl.sectionState.powerLimit) < 0 ? 0 : Number(ctrl.sectionState.powerLimit),
      })
    }
    props.onClose()
  }

  const validationCtrl = useValidationCtrl(
    handleSubmit,
    ctrl.sectionState,
    {
      name: validation.validateName,
      floors: props.actionType === 'create' ? validation.validateFloors : undefined,
      powerLimit: validation.validatePowerLimit,
    },
    ctrl.currentKey
  )

  return (
    <ValidationForm
      errors={validationCtrl.errors}
      onSubmit={validationCtrl.handleSubmit}
      className={s.container}
    >
      <div className={s.row}>
        <TextInput
          value={ctrl.sectionState.name}
          name="name"
          onChange={ctrl.handleChange}
          placeholder="Название"
          label="Название"
        />
        <TextInput
          value={ctrl.sectionState.powerLimit?.toString()}
          name="powerLimit"
          onChange={ctrl.handleChange}
          placeholder="Мощность ( 0 = Без ограничений )"
          label="Мощность по сумме вводов, кВт"
        />
      </div>
      <div className={s.floors}>
        <TextInput
          value={ctrl.sectionState.floors.toString()}
          name="floors"
          onChange={ctrl.handleChange}
          label="Количество этажей"
          placeholder="Количество этажей"
          type="number"
        />
      </div>
      <div className={s.buttons}>
        <Button
          style={{ padding: '0', width: '117px', height: '48px' }}
          type="submit"
          theme="primary"
        >
          {props.actionType === 'create' ? 'Создать' : 'Сохранить'}
        </Button>
        <Button
          style={{ padding: '0', border: 'none', width: '117px', height: '48px' }}
          onClick={props.onClose}
          theme="secondary"
        >
          Отмена
        </Button>
      </div>
    </ValidationForm>
  )
}

export default SectionForm
