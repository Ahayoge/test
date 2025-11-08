import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import Logo from '@assets/icons/logo.svg?react';
import useAuthCtrl from '@screens/Auth/hooks/useAuthCtrl.ts';
import { urls } from '../../navigation/app.urls.ts';
import { Typography } from '../Typography/Typography.tsx';
import styles from './Layout.module.scss';
import { Suspense } from 'react';
import Loader from '../Loaders/Loader';
import { useCustomLocalStorage } from '@screens/Account/hooks/useCustomLocalStorage.ts';
import { useRole } from '../hooks';
import { classnames } from '@screens/Main';

export const Layout = () => {
  const { logout } = useAuthCtrl({ actionType: 'register' });
  const navigate = useNavigate();
  const [dataUser] = useCustomLocalStorage<{ name: string; surname: string }>('data');

  const { isAdmin, isManager } = useRole();

  const adminLink = isAdmin || isManager;

  return (
    <div className={styles.containerMain}>
      <header className={styles.header}>
        <Logo onClick={() => navigate(urls.main)} className={styles.logo} />

        <div className={styles.container}>
          {adminLink && (
            <NavLink
              to={urls.admin}
              className={({ isActive }) =>
                classnames(styles.typography, { [styles.active]: isActive })
              }
            >
              <Typography variant='text_16_m'>Админ панель</Typography>
            </NavLink>
          )}
          <NavLink
            to={urls.account}
            className={({ isActive }) =>
              classnames(styles.typography, { [styles.active]: isActive })
            }
          >
            <Typography variant='text_16_m'>
              {dataUser?.surname} {dataUser?.name}
            </Typography>
          </NavLink>
          <div className={styles.typography} onClick={() => logout.mutate()}>
            <Typography variant='text_16_m'>Выйти</Typography>
          </div>
        </div>
      </header>

      <div className={styles.pageContent}>
        <Suspense fallback={<Loader style={{ height: '80vh' }} />}>
          <Outlet />
        </Suspense>
      </div>
    </div>
  );
};
