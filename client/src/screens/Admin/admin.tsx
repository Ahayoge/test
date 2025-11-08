import { useState } from 'react';
import { Dropdown, TextInput, Typography, Table, useRole } from '@shared';
import { ButtonMain } from '@screens/Main';
import { AnnulmentModal, ChangeRoleModal, ConfirmationModal } from '@screens/Admin/components';
import {
  useAddLicenseUser,
  useAdminActions,
  useAdminCtrl,
  useParseDataTable
} from '@screens/Admin/hooks';
import { ADMIN_CONST, parseActions } from '@screens/Admin/utils';

import styles from './admin.module.scss';

interface Row {
  email: string;
}

const Admin = () => {
  const [addLicenseIsOpen, setAddLicenseIsOpen] = useState(false);
  const ctrl = useAdminCtrl();
  const { state, setState, actions, handlers } = useAdminActions({ ctrl });
  const { isAdmin } = useRole();

  const { handleSubmit } = useAddLicenseUser({
    ctrl: ctrl,
    setAddLicenseIsOpen: setAddLicenseIsOpen
  });
  const { parsedData, isFormValid, paginate } = useParseDataTable({ ctrl });

  const handleRowClick = (row: Row) => {
    ctrl.setState((prev) => ({
      ...prev,
      email: row.email
    }));
  };

  return (
    <div className={styles.container}>
      <Typography tag='h1' variant='title_1'>
        Предоставление доступа
      </Typography>
      <div className={styles.options}>
        <div className={styles.inputs}>
          <TextInput
            value={ctrl.state.email}
            name='email'
            onChange={ctrl.handleChange}
            placeholder='Введите почту пользователя'
            label='Почта'
            style={{ width: '464px' }}
          />
          <Dropdown
            options={ADMIN_CONST.licenseType}
            selectedOption={ctrl.state.licenseType}
            name='licenseType'
            onSelect={ctrl.handleChange}
            label='Тип лицензии'
            title='Выберите лицензию'
            style={{ width: '464px', height: '48px' }}
          />
        </div>
        <div style={{ width: '233px', height: '48px', display: 'flex', alignItems: 'end' }}>
          <ButtonMain
            disabled={!isFormValid()}
            onClick={() => setAddLicenseIsOpen(true)}
            variant='primary'
          >
            Предоставить доступ
          </ButtonMain>
        </div>
      </div>
      <div style={{ marginBottom: 40 }}>
        <Table
          columns={ADMIN_CONST.headerTable as any}
          data={parsedData as any}
          actions={parseActions(isAdmin, actions)}
          onRowClick={handleRowClick}
          fetchNextPage={paginate.fetchNextPage}
          hasNextPage={paginate.hasNextPage}
        />
      </div>
      <ConfirmationModal
        isOpen={addLicenseIsOpen}
        onClose={() => setAddLicenseIsOpen(false)}
        onConfirm={handleSubmit}
        email={ctrl.state.email}
      />
      <AnnulmentModal
        isOpen={state.annulmentIsOpen}
        onClose={() => setState.setAnnulmentIsOpen(false)}
        onConfirm={handlers.deleteHandler}
        email={state.email}
      />
      <ChangeRoleModal
        isOpen={state.roleIsOpen}
        onClose={() => setState.setRoleIsOpen(false)}
        onConfirm={handlers.changeRoleHandler}
        email={state.email}
        role={state.role}
      />
    </div>
  );
};

export default Admin;
