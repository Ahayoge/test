import type { UserLicenseModel } from '@generatedapi'
import { ReactNode } from 'react'

interface Action {
  label: string
  handler: (items: UserLicenseModel) => Promise<void>
  icon: () => ReactNode
}

export const parseActions = (isAdmin: boolean, actions: Action[]) => {
  if (isAdmin) {
    return actions
  }

  return actions.filter((item) => item.label === 'Аннулировать подписку')
}
