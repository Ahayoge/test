import { PropsWithChildren, useContext } from 'react'

import { AuthTypeEnum } from '@enums'
import authContext from '@screens/Auth/auth.context.ts'
import { PasswordInput, TextInput, Typography } from '@shared'
import { cn } from '@utils'

import styles from '../../auth.module.scss'
import { ERROR_MESSAGES } from '@screens/Auth/utils/constants/erorrMessages.ts'

interface IProps {
  serverError: string
  actionType: 'register' | 'login'
}

const CredentialsForm = (props: PropsWithChildren<IProps>) => {
  const context = useContext(authContext)

  return (
    <>
      <Typography variant="title_2">
        {props.actionType === AuthTypeEnum.register ? 'Регистрация' : 'Авторизация'}
      </Typography>
      <div className={cn('flex-form', styles.fields)}>
        {props.actionType === AuthTypeEnum.register && (
          <>
            <TextInput
              serverError={props.serverError}
              label="Имя"
              name="name"
              value={context.values.name}
              onChange={context.onChange}
              placeholder="Введите имя"
              type="text"
              autoComplete="off"
            />
          </>
        )}
        <TextInput
          serverError={props.serverError}
          label="Email"
          name="email"
          value={context.values.email}
          onChange={context.onChange}
          placeholder="Введите email"
          type="text"
          autoComplete="off"
        />
        <PasswordInput
          serverError={props.serverError}
          label="Пароль"
          name="password"
          value={context.values.password}
          onChange={context.onChange}
          placeholder="Введите пароль"
          autoComplete="off"
        />
        {props.actionType === AuthTypeEnum.register && (
          <>
            <PasswordInput
              serverError={props.serverError}
              label="Повторите пароль"
              name="passwordVerification"
              value={context.values.passwordVerification}
              onChange={context.onChange}
              placeholder="Введите пароль"
              autoComplete="off"
            />
          </>
        )}
        {props.serverError && (
          <span className={styles.errorMessage}>{ERROR_MESSAGES[props.serverError]}</span>
        )}
        {props.actionType === 'login' && (
          <span
            onClick={() => location.replace('/forgot-password')}
            className={styles.forgotButton}
          >
            Забыли пароль?
          </span>
        )}
      </div>
      {props.children}
    </>
  )
}

export default CredentialsForm
