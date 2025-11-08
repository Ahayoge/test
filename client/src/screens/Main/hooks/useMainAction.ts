import { useSetRecoilState } from 'recoil'
import useHttpLoader from '@screens/Subject/hooks/http/useHttpLoader.ts'
import { mainApi } from '@screens/Main/main.api.ts'
import { subjectsTableAtom } from '@screens/Main/atoms/Table.atom.ts'
import { SubjectValue } from '@screens/Main/Main.types.ts'

export const useMainAction = () => {
  const setSubjectsState = useSetRecoilState(subjectsTableAtom)
  const { loading, wait } = useHttpLoader()

  const create = (dto: SubjectValue) => {
    wait(mainApi.postSubject(dto), (data) => {
      setSubjectsState((prev) => [...prev, data])
    })
  }

  const update = (dto: SubjectValue) => {
    wait(mainApi.putSubject(dto), (data) => {
      setSubjectsState((prev) => {
        const index = prev.findIndex((item) => item.id === data.id)
        if (index === -1) return prev

        const updatedData = [...prev]
        updatedData[index] = data

        return updatedData
      })
    })
  }

  return { create, update, loading }
}
