import queryString from 'query-string'
import { useEffect } from 'react'

import useAuthCtrl from '@screens/Auth/hooks/useAuthCtrl.ts'
import { Button, Typography } from '@shared'

import s from './checkemail.module.scss'

const VerifyEmail = () => {
  const parse = queryString.parse(location.search) as {
    Email: string
    Token: string
  }

  const authCtrl = useAuthCtrl({
    actionType: 'register',
    email: parse.Email ?? localStorage.getItem('email') ?? '',
    token: parse.Token,
  })

  useEffect(() => {
    if (parse.Email !== undefined && parse.Token !== undefined) {
      authCtrl.verifyEmail.mutate()
    }
  }, [parse.Email, parse.Token])

  return (
    <div className={s.container}>
      <div className={s.info}>
        <Typography tag="h2" variant="title_2">
          {authCtrl.verifyEmail.isError
            ? 'Время действия ссылки истекло'
            : 'Подтверждение'}
        </Typography>
        <Typography tag="p" variant="text_16_r">
          {authCtrl.verifyEmail.isError
            ? `Ссылка устарела, для завершения регистрации запросите ссылку снова на почту ${parse.Email ?? localStorage.getItem('email')}`
            : `Отправили ссылку для завершения регистрации на почту ${parse.Email ?? localStorage.getItem('email')}. Если письмо не пришло, проверьте папку спам или запросите ссылку снова`}
        </Typography>
        <Button
          loading={authCtrl.resendEmail.isPending}
          theme="primary"
          onClick={() => authCtrl.resendEmail.mutate()}
        >
          Отправить ccылку
        </Button>
        <Button theme="secondary" onClick={() => authCtrl.cancelEmail()}>
          Отмена
        </Button>
      </div>
    </div>
  )
}

export default VerifyEmail
