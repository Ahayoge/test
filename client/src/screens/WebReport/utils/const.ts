import { Column } from '@screens/Main'
import { Consumers, Result } from '@screens/WebReport/WebReport.types.ts'

type TColumnsWebReport = Column<Consumers>[] | Column<Result>[]

export const columnsWebReport: TColumnsWebReport = [
  {
    title: '№',
    dataIndex: 'number',
  },
  {
    title: 'Тип потребителя',
    dataIndex: 'name',
  },
  {
    title: 'Количество, шт. кв.м, мест',
    dataIndex: 'quantity',
  },
  {
    title: 'Установленная мощность на единицу, кВТ',
    dataIndex: 'installedCapacityPerUnit',
  },
  {
    title: 'Установленная мощность, кВТ',
    dataIndex: 'installedCapacity',
  },
  {
    title: 'Поправочный коэффициент',
    dataIndex: 'correctionFactor',
  },
  {
    title: 'Коэффициент спроса',
    dataIndex: 'demandFactor',
  },
  {
    title: 'Коэффициент несовпадения максимумов ',
    dataIndex: 'maxMismatchFactor',
  },
  {
    title: 'Cosj',
    dataIndex: 'cosj',
  },
  {
    title: 'tgj',
    dataIndex: 'tgj',
  },
  {
    title: 'Расчетная мощность',
    dataIndex: 'ratedPower',
  },
  {
    title: 'Реактивная мощность',
    dataIndex: 'reactivePower',
  },
  {
    title: 'Полная расчетная мощность',
    dataIndex: 'fullPower',
  },
  {
    title: 'Максимальный расчетный ток',
    dataIndex: 'maxCurrent',
  },
]
