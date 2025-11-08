export const ADMIN_CONST = {
  licenseType: [
    {
      title: 'Триал 7 дней (ограниченный доступ)',
      value: 'Trial7'
    },
    {
      title: 'Триал 14 дней (ограниченный доступ)',
      value: 'Trial14'
    },
    {
      title: 'Полная версия 1 месяц',
      value: 'Month1'
    },
    {
      title: 'Полная версия 3 месяца',
      value: 'Month3'
    },
    {
      title: 'Полная версия 6 месяцев',
      value: 'Month6'
    },
    {
      title: 'Полная версия 12 месяцев',
      value: 'Month12'
    }
  ],

  parseLicenseType: {
    None: 'None',
    Trial7: 'Триал 7 дней (ограниченный доступ)',
    Trial14: 'Триал 14 дней (ограниченный доступ)',
    Month1: 'Полная версия 1 месяц',
    Month3: 'Полная версия 3 месяца',
    Month6: 'Полная версия 6 месяцев',
    Month12: 'Полная версия 12 месяцев'
  },

  headerTable: [
    { title: 'Почта', dataIndex: 'email' as const },
    { title: 'Тип лицензии', dataIndex: 'licenseType' as const },
    { title: 'Дата истечения', dataIndex: 'expiredAt' as const },
    { title: 'Роль', dataIndex: 'role' as const }
  ],

  roleMapping: {
    Admin: 'Администратор',
    User: 'Пользователь',
    Manager: 'Менеджер'
  }
};
