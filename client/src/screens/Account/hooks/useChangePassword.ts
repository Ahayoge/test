import { usePutAccountPasswordMutation } from '@utils'
import { toast } from 'sonner'
import { useValidationCtrl, validation } from '@shared'
import { UseAccountCtrlReturn } from '@screens/Account/hooks/useAccountCtrl.ts'
import { ViewType } from '@screens/Account/hoc'
import axios from 'axios'

interface UseChangePasswordProps {
  ctrl: UseAccountCtrlReturn
  setViewType: (viewType: ViewType) => void
}

export const useChangePassword = (props: UseChangePasswordProps) => {
  const { mutateAsync } = usePutAccountPasswordMutation()

  const handleSubmit = async () => {
    try {
      await mutateAsync({
        params: {
          email: props.ctrl.state.email,
          oldPassword: props.ctrl.state.oldPassword,
          newPassword: props.ctrl.state.newPassword,
        },
      })

      props.setViewType('static')
      toast.success('Пароль изменен', {
        position: 'bottom-right',
      })

      props.ctrl.setState((prev) => ({
        ...prev,
        oldPassword: '',
        newPassword: '',
      }))
    } catch (error) {
      if (axios.isAxiosError(error) && error.response?.status === 400) {
        toast.error('Неверный текущий пароль', {
          position: 'top-right',
        })
      }
    }
  }

  const validationCtrl = useValidationCtrl(
    handleSubmit,
    props.ctrl.state,
    {
      oldPassword: validation.passwordValidate,
      newPassword: validation.passwordValidate,
    },
    props.ctrl.currentKey
  )

  return {
    validationCtrl,
  }
}
