import styles from '../../landing.module.scss';
import Inpad from '@assets/icons/inpad-store.svg?react';
import LogoIcon from '@assets/icons/logo.svg?react';
import { urls } from '../../../../navigation/app.urls.ts';

interface ITabList {
  name: string;
  id: string;
}

const tabList: ITabList[] = [
  {
    name: 'О нас',
    id: '#about-us'
  },
  {
    name: 'Преимущества',
    id: '#advantages'
  },
  {
    name: 'Функциональные возможности',
    id: '#functionality'
  },
  {
    name: 'Контакты',
    id: '#contacts'
  }
];

const Header = () => {
  const handleScrollToSection = (id: string) => {
    const section = document.querySelector(id);
    if (section) {
      const sectionPosition = section.getBoundingClientRect().top + window.scrollY;
      window.scrollTo({
        top: sectionPosition - 100,
        behavior: 'smooth'
      });
    }
  };

  return (
    <div className={styles.containerHeader}>
      <div
        style={{
          cursor: 'pointer'
        }}
        onClick={() => location.assign(urls.main)}
      >
        <LogoIcon />
      </div>
      <div className={styles.headerMenuTab}>
        {tabList.map((tab) => (
          <button
            key={tab.id} // добавьте уникальный ключ для каждой кнопки
            onClick={() => handleScrollToSection(tab.id)}
            className={styles.buttonLink}
          >
            {tab.name}
          </button>
        ))}
      </div>
      <a href='https://inpad.store/' className={styles.headerLogoRight}>
        <Inpad />
      </a>
    </div>
  );
};

export default Header;
