import BucketIcon from '@assets/icons/bucket.svg?react'
import UserIcon from '@assets/icons/user.svg?react'
import { useState } from 'react'
import { useQueryClient } from '@tanstack/react-query'
import { useDeleteLicenceUserMutation, usePutChangeRoleMutation } from '@utils'
import { toast } from 'sonner'
import { UseAdminCtrlReturn } from '@screens/Admin/hooks/useAdminCtrl.ts'
import { changeRoleUser } from '@screens/Admin/utils'
import type { UserLicenseModel } from '@generatedapi'

interface UseAdminActionsProps {
  ctrl: UseAdminCtrlReturn
}

export const useAdminActions = ({ ctrl }: UseAdminActionsProps) => {
  const [annulmentIsOpen, setAnnulmentIsOpen] = useState(false)
  const [roleIsOpen, setRoleIsOpen] = useState(false)
  const [email, setEmail] = useState('')
  const [role, setRole] = useState('')

  const queryClinet = useQueryClient()
  const deleteLicence = useDeleteLicenceUserMutation()
  const changeRole = usePutChangeRoleMutation()

  const deleteHandler = async () => {
    await deleteLicence.mutateAsync({
      params: {
        email: email,
      },
    })

    queryClinet.invalidateQueries({ queryKey: ['getLicense'] })
    ctrl.setState((prev) => ({
      ...prev,
      email: '',
      licenseType: '',
    }))
    setAnnulmentIsOpen(false)

    toast.success(`Аннулирована лицензия для ${email}`)
  }

  const changeRoleHandler = async () => {
    await changeRole.mutateAsync({
      params: {
        email: email,
        role: changeRoleUser(role!),
      },
    })
    setRoleIsOpen(false)

    queryClinet.invalidateQueries({ queryKey: ['getLicense'] })
    toast.success(`Роль успешно изменена для ${email}`)
  }

  const actions = [
    {
      label: 'Аннулировать подписку',
      handler: async (items: UserLicenseModel) => {
        setAnnulmentIsOpen(true)
        setEmail(items.email)
      },
      icon: () => <BucketIcon />,
    },

    {
      label: 'Изменить роль',
      handler: async (items: UserLicenseModel) => {
        setRoleIsOpen(true)
        setEmail(items.email)
        setRole(items.role)
      },
      icon: () => <UserIcon />,
    },
  ]

  return {
    actions,
    handlers: { deleteHandler, changeRoleHandler },
    state: { annulmentIsOpen, roleIsOpen, email, role },
    setState: { setRoleIsOpen, setAnnulmentIsOpen, setEmail },
  }
}
