import { TextInput } from '@shared'
import { UseAccountCtrlReturn } from '@screens/Account/hooks'
import { ButtonMain } from '@screens/Main'

import styles from '../change.module.scss'
import { ViewType } from '@screens/Account/hoc'

interface CtrlState extends UseAccountCtrlReturn {}

interface ChangeUserProps {
  ctrl: CtrlState
  setViewType: (viewType: ViewType) => void
}

export const ChangeUser = (props: ChangeUserProps) => {
  return (
    <>
      <div className={styles.field_container}>
        <TextInput
          value={props.ctrl.state.surname}
          name="surname"
          onChange={props.ctrl.handleChange}
          label="Фамилия"
          placeholder="Фамилия"
        />
        <TextInput
          value={props.ctrl.state.name}
          name="name"
          onChange={props.ctrl.handleChange}
          label="Имя"
          placeholder="Имя"
        />
        <TextInput
          value={props.ctrl.state.email}
          name="email"
          onChange={props.ctrl.handleChange}
          label="Почта"
          placeholder="Email"
        />
      </div>
      <div className={styles.buttons_container}>
        <ButtonMain type="submit" className={styles.button} variant="primary">
          Сохранить
        </ButtonMain>
        <ButtonMain
          className={styles.button}
          variant="link"
          onClick={() => props.setViewType('static')}
        >
          Отменить
        </ButtonMain>
      </div>
    </>
  )
}
