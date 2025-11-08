import { IUseConsumerCtrlReturn } from '@screens/Subject/hooks/Consumer/useConsumerCtrl.ts'
import { IConsumer } from '@screens/Subject/types/consumer.types.ts'
import { useValidationCtrl, validation } from '@shared'
import useConsumerAction from '@screens/Subject/hooks/Consumer/useConsumerAction.ts'

export const useConsumerMutationAction = (
  onClose: () => void,
  actionType: string,
  ctrl: IUseConsumerCtrlReturn,
  consumer?: IConsumer,
  consumersName?: string[]
) => {
  const { create, update } = useConsumerAction()

  const handleSubmit = () => {
    if (actionType === 'create') {
      create({
        sectionId: ctrl.consumerState.sectionId,
        knownConsumerId: ctrl.consumerState.knownConsumerId,
        customName: ctrl.consumerState.customName,
        quantity: Number(ctrl.consumerState.quantity),
        installedCapacityPerUnit: ctrl.consumerState.installedCapacityPerUnit,
      })
    } else {
      update({
        id: consumer?.id ?? '',
        sectionId: ctrl.consumerState.sectionId,
        knownConsumerId: ctrl.consumerState.knownConsumerId,
        customName: ctrl.consumerState.customName,
        quantity: Number(ctrl.consumerState.quantity),
        installedCapacityPerUnit: ctrl.consumerState.installedCapacityPerUnit,
        oldSectionId: ctrl.previousSectionId,
      })
    }
    onClose()
  }

  const validationCtrl = useValidationCtrl(
    handleSubmit,
    ctrl.consumerState,
    {
      customName: validation.validateCustomName,
      knownConsumerTitle: (title) => validation.validateKnownConsumerTitle(title, consumersName!),
      quantity: validation.validateQuantity,
      sectionId: validation.validateSectionId,
      installedCapacityPerUnit: validation.validateInstalledCapacityPerUnit,
    },
    ctrl.currentKey
  )

  return {
    validationCtrl,
  }
}
