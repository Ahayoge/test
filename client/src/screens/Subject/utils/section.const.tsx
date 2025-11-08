import BucketIcon from '@assets/icons/bucket.svg?react'
import PenIcon from '@assets/icons/pen.svg?react'
import { IConsumer } from '@screens/Subject/types/consumer.types.ts'
import { ISection } from '@screens/Subject/types/section.types.ts'

import { Column, IButtonMenu } from '../../../shared/TableTree'

const HeaderMain = [
  { title: 'Название', dataIndex: 'name' },
  { title: 'Наименование пользователя', dataIndex: 'customName' },
  { title: 'Количество', dataIndex: 'quantity' },
  { title: 'Установленная мощность на ед.', dataIndex: 'installedCapacityPerUnit' },
]

const HeaderGroups: Column<ISection>[] = [{ title: 'Название', dataIndex: 'name' }]

const HeaderLeafs: Column<IConsumer>[] = [
  { title: 'Название', dataIndex: 'name' },
  { title: 'Наименование пользователя', dataIndex: 'customName' },
  { title: 'Количество', dataIndex: 'quantity' },
  { title: 'Установленная мощность на ед.', dataIndex: 'installedCapacityPerUnit' },
]

const ButtonMenuSection: IButtonMenu[] = [
  {
    label: 'Редактировать',
    onClick: () => {},
    buttonContent: <BucketIcon />,
  },
  {
    label: 'Удалить',
    onClick: () => {},
    buttonContent: <PenIcon />,
  },
]

const ButtonMenuConsumer: IButtonMenu[] = [
  {
    label: 'Редактировать',
    onClick: () => {},
    buttonContent: <BucketIcon />,
  },
  {
    label: 'Удалить',
    onClick: () => {},
    buttonContent: <PenIcon />,
  },
]

const sectionConst = {
  HeaderMain,
  HeaderGroups,
  HeaderLeafs,
  ButtonMenuSection,
  ButtonMenuConsumer,
}

export default sectionConst
