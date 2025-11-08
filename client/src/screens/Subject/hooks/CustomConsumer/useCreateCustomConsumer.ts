import { useQueryClient } from '@tanstack/react-query'
import { UseCustomConsumerCtrlReturn } from '@screens/Subject/hooks/CustomConsumer/useCustomConsumerCtrl.ts'
import { useValidationCtrl, validation } from '@shared'
import { useParams } from 'react-router-dom'
import { usePostCustomMutation } from '@utils'

interface Data extends UseCustomConsumerCtrlReturn {}

export const useCreateCustomConsumer = (
  ctrl: Data,
  setOpened: (opened: boolean) => void
) => {
  const { id } = useParams()
  const queryClient = useQueryClient()

  const { mutateAsync } = usePostCustomMutation()

  const handleSubmit = async () => {
    await mutateAsync({
      params: {
        subjectId: ctrl.state.subjectId,
        sectionId: ctrl.state.sectionId,
        name: ctrl.state.name,
        quantity: ctrl.state.quantity,
        installedCapacityPerUnit: ctrl.state.installedCapacityPerUnit,
        cosj: ctrl.state.cosj,
        measureUnit: ctrl.state.measureUnit,
        consumerType: ctrl.state.consumerType,
        consumerGroup: ctrl.state.consumerGroup,
        consumerCategory: ctrl.state.consumerCategory,
      },
    })

    queryClient.invalidateQueries({ queryKey: ['sections', id] })
    setOpened(false)
  }

  const validationCtrl = useValidationCtrl(
    handleSubmit,
    ctrl.state,
    {
      name: validation.validateName,
      cosj: validation.validateCosj,
      installedCapacityPerUnit: validation.validateInstalledCapacityPerUnit,
      quantity: validation.validateQuantity,
      measureUnit: validation.validateMeasureUnit,
      sectionId: validation.validateSectionId,
      consumerType: validation.validateConsumerType,
      consumerGroup: validation.validateConsumerGroup,
      consumerCategory: validation.validateConsumerCategory,
    },
    ctrl.currentKey
  )

  return {
    validationCtrl,
  }
}
