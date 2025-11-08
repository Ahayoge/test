import { Typography } from '@shared';

import styles from '../static.module.scss';
import stylesInfo from '../../../components/info.module.scss';
import { useGetAccountQuery } from '@utils';
import { ADMIN_CONST, formatDate } from '@screens/Admin/utils';

type LicenseType = keyof typeof ADMIN_CONST.parseLicenseType;

export const StaticSubscriptionContent = () => {
  const { data } = useGetAccountQuery();
  const licenseType: string | undefined = data?.data?.licenseInfo?.licenseType;

  const validLicenseType: LicenseType | undefined =
    licenseType && licenseType in ADMIN_CONST.parseLicenseType
      ? (licenseType as LicenseType)
      : undefined;

  return (
    <div className={stylesInfo.block_info}>
      <Typography variant='title_2' tag='h2'>
        Лицензия
      </Typography>
      <div className={styles.box}>
        <div className={styles.info}>
          <Typography className={styles.key} variant='text_16_r' tag='p'>
            Тариф
          </Typography>
          <Typography variant='text_16_r' tag='p'>
            {ADMIN_CONST.parseLicenseType[validLicenseType!]}
          </Typography>
        </div>
        <div className={styles.info}>
          <Typography className={styles.key} variant='text_16_r' tag='p'>
            Срок действия
          </Typography>
          <Typography variant='text_16_r' tag='p'>
            до {formatDate(data?.data?.licenseInfo?.expiredAt!)}
          </Typography>
        </div>
      </div>
    </div>
  );
};
