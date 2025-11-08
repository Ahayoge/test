import { Column } from '@screens/Main/Main.types.ts';
import { WarmSubjectModel } from '@generatedapi';

export const columns: Column<WarmSubjectModel>[] = [
  { title: 'Название объекта', dataIndex: 'name' },
  { title: 'Площадь', dataIndex: 'totalArea' },
  { title: 'Дата cоздания', dataIndex: 'createdAt' },
  { title: 'Заказчик', dataIndex: 'customer' }
];
