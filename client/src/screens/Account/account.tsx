import { Typography } from '@shared';
import styles from './account.module.scss';
import { SecurityInfo } from '@screens/Account/components';
import { UserInfo } from '@screens/Account/components/UserInfo/userInfo.tsx';
import { StaticSubscriptionContent } from '@screens/Account/ui';

const Account = () => {
  return (
    <div data-testid='AccountPage' className={styles.container}>
      <Typography variant='title_1' tag='h1'>
        Личный кабинет
      </Typography>
      <div className={styles.content}>
        <UserInfo />
        <SecurityInfo />
        <StaticSubscriptionContent />
      </div>
    </div>
  );
};

export default Account;
