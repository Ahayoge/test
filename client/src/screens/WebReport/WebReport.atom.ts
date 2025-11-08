import { atom } from 'recoil'

import { CalculationInfo } from '@generatedapi'

export const webReportAtom = atom<CalculationInfo>({
  key: 'web-report',
  default: {
    section: [
      {
        name: '',
        inputs: [
          {
            name: '',
            consumers: [
              {
                name: '',
                quantity: 0,
                installedCapacityPerUnit: 0,
                installedCapacity: 0,
                correctionFactor: 0,
                demandFactor: 0,
                maxMismatchFactor: 0,
                cosj: 0,
                tgj: 0,
                ratedPower: 0,
                reactivePower: 0,
                fullPower: 0,
                maxCurrent: 0,
                consumerType: 'Elevator',
              },
            ],
            result: {
              name: '',
              cosj: 0,
              tgj: 0,
              ratedPower: 0,
              reactivePower: 0,
              fullPower: 0,
              maxCurrent: 0,
            },
          },
        ],
        emergencyInputs: [
          {
            name: '',
            consumers: [
              {
                name: '',
                quantity: 0,
                installedCapacityPerUnit: 0,
                installedCapacity: 0,
                correctionFactor: 0,
                demandFactor: 0,
                maxMismatchFactor: 0,
                cosj: 0,
                tgj: 0,
                ratedPower: 0,
                reactivePower: 0,
                fullPower: 0,
                maxCurrent: 0,
                consumerType: 'Elevator',
              },
            ],
            result: {
              name: '',
              cosj: 0,
              tgj: 0,
              ratedPower: 0,
              reactivePower: 0,
              fullPower: 0,
              maxCurrent: 0,
            },
          },
        ],
      },
    ],
    sum: 0,
    subjectName: '',
  },
})
