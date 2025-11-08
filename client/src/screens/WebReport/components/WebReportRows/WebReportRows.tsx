import { useEffect } from 'react'
import { useRecoilState, useSetRecoilState } from 'recoil'

import subjectAtom from '@screens/Subject/atoms/subject.atom.ts'
import { InputWebReport } from '@screens/WebReport/components/WebReportRows/components'
import { rounded } from '@screens/WebReport/utils'
import { webReportAtom } from '@screens/WebReport/WebReport.atom.ts'
import { Typography } from '@shared'

import stylesHeader from '../WebReportHeader/WebReportHeader.module.scss'
import { EmergencyInput } from '@screens/WebReport/components/WebReportRows/components/EmergencyInput/EmergencyInput.tsx'

export const WebReportRows = () => {
  const [webReport, setWebReport] = useRecoilState(webReportAtom)
  const setSubjectInfo = useSetRecoilState(subjectAtom)

  useEffect(() => {
    const storedDataSubjectInfo = sessionStorage.getItem('subject-info')
    setSubjectInfo(JSON.parse(storedDataSubjectInfo!))

    const storedDataWebReport = sessionStorage.getItem('web-report')
    setWebReport(JSON.parse(storedDataWebReport!))
  }, [])

  return (
    <>
      {webReport.section.map((el, index) => (
        <div key={index}>
          <Typography variant="text_12_m" className={stylesHeader.section}>
            {el.name}
          </Typography>
          <div key={index}>
            {el.inputs.map((input, index) => (
              <InputWebReport
                key={index}
                name={input.name}
                consumers={input.consumers}
                result={input.result}
              />
            ))}
          </div>
          <div key={index}>
            {el.emergencyInputs.map((input, index) => (
              <EmergencyInput
                key={index}
                name={input.name}
                consumers={input.consumers}
                result={input.result}
              />
            ))}
          </div>
        </div>
      ))}
      <div className={stylesHeader.section}>
        Расчетная мощность по вводам - {rounded(webReport.sum)} кВт
      </div>
    </>
  )
}
