import { useSetRecoilState } from 'recoil'

import consumerApi from '@screens/Subject/api/consumer.api.ts'
import sectionAtom from '@screens/Subject/atoms/section.atom.ts'
import useHttpLoader from '@screens/Subject/hooks/http/useHttpLoader.ts'
import { ICreateConsumerDTO, IUpdateConsumerDTO } from '@screens/Subject/types/consumer.types.ts'
import { ISection } from '@screens/Subject/types/section.types.ts'
import { CopyConsumerRequest } from '@generatedapi'

const useConsumerAction = () => {
  const setSectionState = useSetRecoilState(sectionAtom)
  const { loading, wait } = useHttpLoader()

  // create
  const create = (dto: ICreateConsumerDTO) => {
    wait(consumerApi.consumer.createConsumer(dto), (data) => {
      setSectionState((prev: any) => {
        const index = prev.data.findIndex((item: any) => item.id === dto.sectionId)
        if (index === -1) return prev

        const newData = [...prev.data]
        newData[index] = {
          ...prev.data[index],
          consumers: [
            ...prev.data[index].consumers,
            {
              id: data?.id,
              sectionId: data?.sectionId,
              installedCapacityPerUnit: data?.installedCapacityPerUnit,
              name: data?.name,
              customName: data?.customName,
              quantity: data?.quantity,
              sectionModel: null,
            },
          ],
        }

        return {
          ...prev,
          data: newData,
        }
      })
    })
  }

  // copy
  const copy = (dto: CopyConsumerRequest) => {
    wait(consumerApi.consumer.copyConsumer(dto), (data) => {
      setSectionState((prev: any) => {
        const index = prev.data.findIndex((item: any) => item.id === dto.sectionId)
        if (index === -1) return prev

        const newData = [...prev.data]
        newData[index] = {
          ...prev.data[index],
          consumers: [
            ...prev.data[index].consumers,
            {
              id: data?.id,
              sectionId: data?.sectionId,
              installedCapacityPerUnit: data?.installedCapacityPerUnit,
              name: data?.name,
              customName: data?.customName,
              quantity: data?.quantity,
              sectionModel: null,
            },
          ],
        }

        return {
          ...prev,
          data: newData,
        }
      })
    })
  }

  // update
  const update = (dto: IUpdateConsumerDTO) => {
    wait(consumerApi.consumer.updateConsumer(dto), (data) => {
      if (data.sectionId !== dto.oldSectionId) {
        setSectionState((prev) => {
          // Удаление потребителя из старого раздела
          const oldIndex = prev.data.findIndex((item) => item.id === dto.oldSectionId)
          const newData = [...prev.data]
          if (oldIndex !== -1) {
            const oldConsumers = newData[oldIndex].consumers.filter(
              (consumer) => consumer.id !== dto.id
            )
            newData[oldIndex] = {
              ...newData[oldIndex],
              consumers: oldConsumers,
            }
          }

          // Добавление потребителя в новый раздел
          const newIndex = newData.findIndex((item) => item.id === data.sectionId)
          if (newIndex !== -1) {
            const newConsumers = [
              ...newData[newIndex].consumers,
              {
                id: data.id,
                sectionId: data.sectionId,
                installedCapacityPerUnit: data.installedCapacityPerUnit,
                name: data.name,
                customName: data.customName,
                quantity: data.quantity,
                sectionModel: null,
              },
            ]
            newData[newIndex] = {
              ...newData[newIndex],
              consumers: newConsumers,
            }
          }

          return { ...prev, data: newData }
        })
      } else {
        setSectionState((prev) => {
          const index = prev.data.findIndex((item) => item.id === data.sectionId)
          const indexConsumer = prev.data[index].consumers.findIndex((item) => item.id === data.id)
          if (index === -1 && indexConsumer === -1) return prev

          const updatedSection: ISection = {
            ...prev.data[index],
            consumers: [
              ...prev.data[index].consumers.slice(0, indexConsumer),
              {
                ...prev.data[index].consumers[indexConsumer],
                id: data.id,
                name: data.name,
                customName: data.customName,
                installedCapacityPerUnit: data.installedCapacityPerUnit,
                quantity: data.quantity,
                sectionModel: null,
              },
              ...prev.data[index].consumers.slice(indexConsumer + 1),
            ],
          }

          return {
            ...prev,
            data: [...prev.data.slice(0, index), updatedSection, ...prev.data.slice(index + 1)],
          }
        })
      }
    })
  }

  // remove
  const remove = (sectionId: string, id: string) => {
    wait(consumerApi.consumer.deleteConsumerById(id), () => {
      setSectionState((prev) => {
        const index = prev.data.findIndex((item) => item.id === sectionId)
        const indexConsumer = prev.data[index].consumers.findIndex((item) => item.id === id)
        if (index === -1 && indexConsumer === -1) return prev

        const deleteSection: ISection = {
          ...prev.data[index],
          consumers: [
            ...prev.data[index].consumers.slice(0, indexConsumer),
            ...prev.data[index].consumers.slice(indexConsumer + 1),
          ],
        }

        return {
          ...prev,
          data: [...prev.data.slice(0, index), deleteSection, ...prev.data.slice(index + 1)],
        }
      })
    })
  }

  return { create, update, remove, copy, loading }
}

export default useConsumerAction
