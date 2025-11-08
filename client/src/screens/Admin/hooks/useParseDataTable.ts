import { useGetLicenseQuery } from '@utils'
import { ADMIN_CONST, formatDate } from '@screens/Admin/utils'
import { UseAdminCtrlReturn } from '@screens/Admin/hooks/useAdminCtrl.ts'
import { useDebounce } from '@screens/Main'

type Role = 'Admin' | 'User' | 'Manager'

interface UseParseDataTableProps {
  ctrl: UseAdminCtrlReturn
}

export const useParseDataTable = ({ ctrl }: UseParseDataTableProps) => {
  const debounce = useDebounce(ctrl.state.email, 400)
  const { data, fetchNextPage, hasNextPage } = useGetLicenseQuery(debounce)

  const parsedData = data?.map((item) => ({
    email: item.email,
    licenseType: ADMIN_CONST.parseLicenseType[item?.licenseInfo?.licenseType],
    expiredAt: formatDate(item?.licenseInfo?.expiredAt ?? ''),
    role: ADMIN_CONST.roleMapping[item.role as Role],
  }))

  const isFormValid = () => {
    return ctrl.state.email && ctrl.state.licenseType && ctrl.state.email
  }

  return {
    parsedData,
    isFormValid,
    paginate: { hasNextPage, fetchNextPage },
  }
}
