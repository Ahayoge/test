import { useEffect, useState } from 'react'
import { useSetRecoilState } from 'recoil'

import { AuthTypeEnum } from '@enums'
import AuthApi from '@screens/Auth/auth.api.ts'
import AuthAtom, { IAuthState } from '@screens/Auth/auth.atom.ts'
import { generateEmptyAuthState } from '@screens/Auth/auth.context.ts'
import {
  IValidationFunctionResponse,
  useHttpMutation,
  useLocalStorage,
  useSession,
  useValidationCtrl,
  validation,
} from '@shared'

import { urls } from '../../../navigation/app.urls.ts'

interface IProps {
  actionType: 'register' | 'login'
  email?: string
  token?: string
}

const useAuthCtrl = (props: IProps) => {
  const [authValues, setAuthValues] = useState(generateEmptyAuthState())
  const { saveJWT, clear } = useSession('data')
  const [, setAccessToken] = useLocalStorage<string>({
    key: 'accessToken',
    initialValue: '',
  })
  const setAuthState = useSetRecoilState(AuthAtom)

  const handleChange = (value: any, name: string) => {
    setAuthValues((prev) => ({ ...prev, [name]: value }))
  }

  const loginMutation = useHttpMutation<IAuthState>({
    mutationFn: () => AuthApi.login(authValues),
  })

  const registerMutation = useHttpMutation<void>({
    mutationFn: () => AuthApi.register(authValues),
  })

  const logoutMutation = useHttpMutation({
    mutationFn: () => AuthApi.logout(),
  })

  const verifyEmailMutation = useHttpMutation<IAuthState>({
    mutationFn: () => AuthApi.verifyEmail(props.email ?? '', props.token ?? ''),
  })

  const resendEmailMutation = useHttpMutation<void>({
    mutationFn: () => AuthApi.resendEmail(props.email),
  })

  const SubmitCredentials = () => {
    props.actionType === AuthTypeEnum.register ? registerMutation.mutate() : loginMutation.mutate()
  }

  const cancelCheckEmail = () => {
    localStorage.removeItem('email')
    localStorage.removeItem('check')
    location.reload()
  }

  useEffect(() => {
    if (props.actionType === AuthTypeEnum.register && registerMutation.isSuccess) {
      localStorage.setItem('email', authValues.email)
      localStorage.setItem('check', JSON.stringify(false))
      location.replace(urls.verifyEmail)
    }
  }, [registerMutation.isSuccess, props.actionType])

  useEffect(() => {
    if (logoutMutation.isSuccess) {
      clear()
      localStorage.removeItem('accessToken')
      sessionStorage.removeItem('subject-info')
      sessionStorage.removeItem('web-report')
      location.reload()
    }
  }, [logoutMutation.isSuccess])

  useEffect(() => {
    if (verifyEmailMutation.isSuccess) {
      localStorage.removeItem('email')
      localStorage.removeItem('check')
      location.replace(urls.main)
    }
  }, [verifyEmailMutation.isSuccess])

  useEffect(() => {
    if (loginMutation.isSuccess) {
      saveJWT(loginMutation.data?.accessToken as string)
      setAccessToken(loginMutation.data?.accessToken as string)
      setAuthState((prev) => ({
        ...prev,
        accessToken: localStorage.getItem('accessToken'),
        user: localStorage.getItem('data')
          ? JSON.parse(localStorage.getItem('data') as string)
          : prev.user,
      }))
      window.location.replace(urls.main)
    }
  }, [loginMutation.isSuccess])

  const passwordVerification = (
    passwordVerification: string
  ): IValidationFunctionResponse | null => {
    if (!passwordVerification) {
      return { key: 'passwordVerification', message: 'Введите подтверждение пароля' }
    } else if (passwordVerification !== authValues.password) {
      return { key: 'passwordVerification', message: 'Пароли не совпадают' }
    }
    return null
  }

  const validateAuthType =
    props.actionType === AuthTypeEnum.register
      ? {
          email: validation.emailValidate,
          password: validation.passwordValidate,
          name: validation.firstNameValidate,
          passwordVerification,
        }
      : {
          email: validation.emailValidate,
          password: validation.passwordValidate,
        }

  const validationCtrl = useValidationCtrl(SubmitCredentials, authValues, validateAuthType)

  return {
    validationCtrl,
    SubmitCredentials,
    handleChange,
    authValues,
    logout: logoutMutation,
    verifyEmail: verifyEmailMutation,
    resendEmail: resendEmailMutation,
    cancelEmail: cancelCheckEmail,
    login: loginMutation,
    register: registerMutation,
  }
}

export default useAuthCtrl
