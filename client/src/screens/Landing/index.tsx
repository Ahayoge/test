import styles from './landing.module.scss';
import Header from '@screens/Landing/components/Header';
import PreviewImg from '@assets/images/1443.png';
import Advantages from '@screens/Landing/components/Main/Advantages';
import Footer from '@screens/Landing/components/Footer';
import MainFeatures from '@screens/Landing/components/Main/MainFeatures';
import Form from '@screens/Landing/components/Main/Form';

const textInfoBlock =
  'Сервис для автоматического расчета электрической мощности при проектировании объектов.\n' +
  'Поможем быстро и просто посчитать потребляемую электрическую нагрузку для любого объекта';

const Landing = () => {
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
    <div className={styles.containerMain}>
      <Header />
      <div className={styles.containerPreview}>
        <div className={styles.infoBlock} id='about-us'>
          <h2>PowerBuild</h2>
          <span>{textInfoBlock}</span>
          <button onClick={() => handleScrollToSection('#contacts')}>Оставить заявку</button>
        </div>
        <img className={styles.preViewImg} src={PreviewImg} alt='preview' />
      </div>
      <Advantages />
      <MainFeatures />
      <Form />
      <Footer />
    </div>
  );
};

export default Landing;
