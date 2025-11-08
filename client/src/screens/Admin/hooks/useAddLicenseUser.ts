import { usePostUserLicenseMutation } from '@utils'
import { useQueryClient } from '@tanstack/react-query'
import { UseAdminCtrlReturn } from '@screens/Admin/hooks/useAdminCtrl.ts'
import { toast } from 'sonner'

interface UseAddLicenseUserProps {
  ctrl: UseAdminCtrlReturn
  setAddLicenseIsOpen: (addLicenseIsOpen: boolean) => void
}

export const useAddLicenseUser = ({ setAddLicenseIsOpen, ctrl }: UseAddLicenseUserProps) => {
  const queryClient = useQueryClient()
  const { mutateAsync } = usePostUserLicenseMutation()

  const handleSubmit = async () => {
    await mutateAsync({
      params: {
        email: ctrl.state.email,
        licenseType: ctrl.state.licenseType,
      },
    })
    queryClient.invalidateQueries({ queryKey: ['getLicense'] })

    ctrl.setState((prev) => ({
      ...prev,
      email: '',
      licenseType: '',
    }))

    setAddLicenseIsOpen(false)
    toast.success(`Выдана лицензия ${ctrl.state.email}`)
  }

  return {
    handleSubmit,
  }
}
