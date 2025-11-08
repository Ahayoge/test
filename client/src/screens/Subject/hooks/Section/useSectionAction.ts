import { useRecoilState } from 'recoil'

import sectionAtom from '@screens/Subject/atoms/section.atom.ts'
import useHttpLoader from '@screens/Subject/hooks/http/useHttpLoader.ts'
import { ICreateSectionDTO, IUpdateSectionDTO } from '@screens/Subject/types/section.types.ts'
import sectionApi from '@screens/Subject/api/section.api.ts'

const useSectionAction = () => {
  const [sectionState, setSectionState] = useRecoilState(sectionAtom)
  const { loading, wait } = useHttpLoader()

  const updateSectionState = (newData: any) => {
    setSectionState((prev) => ({ ...prev, data: newData }))
  }

  // create
  const create = (dto: ICreateSectionDTO) => {
    wait(sectionApi.createSection(dto), (data) => {
      updateSectionState([
        ...sectionState.data,
        {
          id: data.id,
          subjectId: data.subjectId,
          name: data.name,
          powerLimit: data.powerLimit,
          consumers: [],
        },
      ])
    })
  }

  // update
  const update = (dto: IUpdateSectionDTO) => {
    wait(sectionApi.updateSection(dto), (data) => {
      updateSectionState(
        sectionState.data.map((item) => {
          if (item.id === data.id) {
            return {
              ...item,
              id: data.id,
              subjectId: data.subjectId,
              name: data.name,
              powerLimit: data.powerLimit,
              floors: data.floors,
            }
          }
          return item
        })
      )
    })
  }

  // remove
  const remove = (id: string) => {
    wait(sectionApi.deleteSectionById(id), () => {
      updateSectionState(sectionState.data.filter((item) => item.id !== id))
    })
  }

  return { create, update, remove, loading }
}

export default useSectionAction
