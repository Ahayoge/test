import { Column, Subject } from '@screens/Main/Main.types.ts'

export const columns: Column<Subject>[] = [
  { title: 'Название объекта', dataIndex: 'name' },
  { title: 'Примечание', dataIndex: 'description' },
  { title: 'Дата cоздания', dataIndex: 'createdAt' },
  { title: 'Заказчик', dataIndex: 'customer' },
]
