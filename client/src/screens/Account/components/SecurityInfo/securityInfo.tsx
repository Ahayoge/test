import { useAccountCtrl, useChangePassword } from '@screens/Account/hooks'
import { ChangePassword, StaticSecurityContent, Subtitle } from '@screens/Account/ui'

import styles from '../info.module.scss'
import { ViewType, withViewType } from '@screens/Account/hoc'
import { ValidationForm } from '@shared'

interface SecurityInfoProps {
  viewType: ViewType
  setViewType: (viewType: ViewType) => void
}

export const SecurityInfo = withViewType((props: SecurityInfoProps) => {
  const ctrl = useAccountCtrl()

  const { validationCtrl } = useChangePassword({ ctrl, setViewType: props.setViewType })

  return (
    <div className={styles.block_info}>
      <Subtitle
        subtitle="Безопасность"
        viewType={props.viewType}
        setViewType={props.setViewType}
      />

      {
        {
          static: <StaticSecurityContent name="Безопасность" value="••••••" />,
          edit: (
            <ValidationForm
              onSubmit={validationCtrl.handleSubmit}
              errors={validationCtrl.errors}
            >
              <ChangePassword ctrl={ctrl} setViewType={props.setViewType} />
            </ValidationForm>
          ),
        }[props.viewType]
      }
    </div>
  )
})
