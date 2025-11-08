import styles from './mainFeatures.module.scss';
import PreviewImg from '@assets/images/1443 (2).png';
import { useState } from 'react';
import { cn } from '@utils';

interface ISlides {
  id: string;
  name: string;
  imgPath: string;
  description: string;
}

const slides: ISlides[] = [
  {
    id: 'PowerCalculation',
    name: 'Расчет мощности',
    imgPath: PreviewImg,
    description: 'Определение расчётной и полной мощностей на объект'
  },
  {
    id: 'VRU',
    name: 'ВРУ',
    imgPath: PreviewImg,
    description: 'Определение расчётной и полной мощностей на объект'
  },
  {
    id: 'coff',
    name: 'Коэффициенты',
    imgPath: PreviewImg,
    description: 'Определение расчётной и полной мощностей на объект'
  },
  {
    id: 'history',
    name: 'История',
    imgPath: PreviewImg,
    description: 'Определение расчётной и полной мощностей на объект'
  },
  {
    id: 'consumer',
    name: 'Свой потребитель',
    imgPath: PreviewImg,
    description: 'Определение расчётной и полной мощностей на объект'
  },
  {
    id: 'section',
    name: 'Секции',
    imgPath: PreviewImg,
    description: 'Определение расчётной и полной мощностей на объект'
  },
  {
    id: 'excel',
    name: 'Выгрузка в Excel',
    imgPath: PreviewImg,
    description: 'Определение расчётной и полной мощностей на объект'
  },
  {
    id: 'nameConsumer',
    name: 'Названия потребителей',
    imgPath: PreviewImg,
    description: 'Определение расчётной и полной мощностей на объект'
  },
  {
    id: 'changePower',
    name: 'Изменение нагрузок',
    imgPath: PreviewImg,
    description: 'Определение расчётной и полной мощностей на объект'
  }
];

const MainFeatures = () => {
  const [currentSlide, setCurrentSlide] = useState<ISlides>(slides[0]);

  return (
    <div className={styles.container} id='functionality'>
      <h2>Основные возможности</h2>
      <div className={styles.main}>
        <img style={{ width: '70%' }} src={currentSlide.imgPath} alt={currentSlide.name} />
        <div className={styles.rightSide}>
          <div className={styles.tabList}>
            {slides.map((slide) => (
              <button
                className={cn(
                  styles.button,
                  slide.id === currentSlide.id ? styles.buttonActive : ''
                )}
                onClick={() => setCurrentSlide(slide)}
              >
                {slide.name}
              </button>
            ))}
          </div>
          <span>{currentSlide.description}</span>
        </div>
      </div>
    </div>
  );
};

export default MainFeatures;
