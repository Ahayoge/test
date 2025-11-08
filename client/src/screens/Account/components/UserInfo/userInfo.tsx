import { StaticUserContent, Subtitle } from '@screens/Account/ui'

import styles from '../info.module.scss'
import { ChangeUser } from '@screens/Account/ui/change'
import { useAccountCtrl } from '@screens/Account/hooks'
import { ViewType, withViewType } from '@screens/Account/hoc'
import { useChangeAccount } from '@screens/Account/hooks/useChangeAccount.ts'
import { ValidationForm } from '@shared'

interface UserInfoProps {
  viewType: ViewType
  setViewType: (viewType: ViewType) => void
}

export const UserInfo = withViewType((props: UserInfoProps) => {
  const ctrl = useAccountCtrl()

  const { validationCtrl } = useChangeAccount({ ctrl, setViewType: props.setViewType })
  const dataStorage = JSON.parse(localStorage.getItem('data') as string)

  return (
    <div className={styles.block_info}>
      <Subtitle
        subtitle="Личная информация"
        viewType={props.viewType}
        setViewType={props.setViewType}
      />

      {
        {
          static: (
            <StaticUserContent
              surname="Фамилия"
              surnameValue={dataStorage.surname}
              name="Имя"
              nameValue={dataStorage.name}
              email="Почта"
              emailValue={dataStorage.email}
            />
          ),
          edit: (
            <ValidationForm
              onSubmit={validationCtrl.handleSubmit}
              errors={validationCtrl.errors}
            >
              <ChangeUser ctrl={ctrl} setViewType={props.setViewType} />
            </ValidationForm>
          ),
        }[props.viewType]
      }
    </div>
  )
})
