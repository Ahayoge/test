import { PasswordInput } from '@shared'
import { ButtonMain } from '@screens/Main'
import { UseAccountCtrlReturn } from '@screens/Account/hooks'
import styles from '../change.module.scss'
import { ViewType } from '@screens/Account/hoc'

interface CtrlState extends UseAccountCtrlReturn {}

interface ChangePasswordProps {
  ctrl: CtrlState
  setViewType: (viewType: ViewType) => void
}

export const ChangePassword = (props: ChangePasswordProps) => (
  <>
    <div className={styles.field_container}>
      <PasswordInput
        name="oldPassword"
        value={props.ctrl.state.oldPassword}
        onChange={props.ctrl.handleChange}
        label="Текущий пароль"
        placeholder="Текущий пароль"
      />
      <PasswordInput
        name="newPassword"
        value={props.ctrl.state.newPassword}
        onChange={props.ctrl.handleChange}
        label="Новый пароль"
        placeholder="Новый пароль"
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
