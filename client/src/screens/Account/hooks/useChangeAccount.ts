import { usePutAccountMutation } from '@utils'
import { toast } from 'sonner'
import { useValidationCtrl, validation } from '@shared'
import { UseAccountCtrlReturn } from '@screens/Account/hooks/useAccountCtrl.ts'
import { ViewType } from '@screens/Account/hoc'
import { useQueryClient } from '@tanstack/react-query'
import axios from 'axios'

interface UseChangeAccountProps {
  ctrl: UseAccountCtrlReturn
  setViewType: (viewType: ViewType) => void
}

export const useChangeAccount = (props: UseChangeAccountProps) => {
  const { mutateAsync } = usePutAccountMutation()
  const queryClient = useQueryClient()

  const handleSubmit = async () => {
    try {
      await mutateAsync({
        params: {
          email: props.ctrl.state.email,
          name: props.ctrl.state.name,
          surname: props.ctrl.state.surname,
        },
      })

      const storedData = localStorage.getItem('data')
      const parsedData = storedData ? JSON.parse(storedData) : {}

      const updatedData = {
        ...parsedData,
        email: props.ctrl.state.email,
        name: props.ctrl.state.name,
        surname: props.ctrl.state.surname,
      }

      localStorage.setItem('data', JSON.stringify(updatedData))
      window.dispatchEvent(new Event('storage'))

      props.setViewType('static')
      toast.success('Личные данные изменены', {
        position: 'top-right',
      })

      queryClient.invalidateQueries({ queryKey: ['getAccount'] })
    } catch (error) {
      if (axios.isAxiosError(error) && error.response?.status === 400) {
        toast.error('Поля имя и email обязательны', {
          position: 'top-right',
        })
      }
    }
  }

  const validationCtrl = useValidationCtrl(
    handleSubmit,
    props.ctrl.state,
    {
      email: validation.emailValidate,
      name: validation.validateNameUser,
    },
    props.ctrl.currentKey
  )

  return {
    validationCtrl,
  }
}
