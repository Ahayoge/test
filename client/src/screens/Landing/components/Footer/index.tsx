import styles from '../../landing.module.scss';
import LocationIcon from '@assets/icons/location.svg?react';
import PhoneIcon from '@assets/icons/phone.svg?react';
import EmailIcon from '@assets/icons/email.svg?react';

const Footer = () => {
  return (
    <div className={styles.containerFooter}>
      <div className={styles.containerFooterTop}>
        <div className={styles.boxInfo}>
          <LocationIcon className={styles.icon} width='50px' height='50px' />
          <a
            href='https://yandex.com/maps/?ll=60.610425,56.843659&mode=search&text=Шейнкмана%209,%20Екатеринбург'
            target='_blank'
            rel='noopener noreferrer'
            className={styles.footerLink}
          >
            <span>Шейнкмана 9, Екатеринбург</span>
          </a>
        </div>
        <div className={styles.boxInfo}>
          <PhoneIcon className={styles.icon} />
          <a href='tel:+73432875694' className={styles.footerLink}>
            <span>+7 (343) 287 56 94</span>
          </a>
        </div>
        <div className={styles.boxInfo}>
          <EmailIcon className={styles.icon} />
          <a href='mailto:info@inpad.store' className={styles.footerLink}>
            <span>info@inpad.store</span>
          </a>
        </div>
      </div>
      <div className={styles.containerFooterBottom}>
        <span>ООО НПК "Микроструктура"</span>
        <span>ИНН 6658373605</span>
      </div>
    </div>
  );
};

export default Footer;
