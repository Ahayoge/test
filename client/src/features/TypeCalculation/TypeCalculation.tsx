import { Typography, useRole } from '@shared';
import { Card } from './components/card/Сard.tsx';
import FlameIcon from '@assets/icons/flame.svg?react';
import EnergyIcon from '@assets/icons/energy.svg?react';

import styles from './TypeCalculation.module.scss';
import { urls } from '../../navigation/app.urls.ts';
import { classnames } from '@screens/Main';

const TypeCalculation = () => {
  const { isAdmin, isManager } = useRole();

  return (
    <div className={styles.typeCalculation}>
      <Typography>Выбор расчета</Typography>
      <Typography className={styles.description} variant='text_16_m'>
        Выберите тип расчета который вы хотите произвести для объекта.
      </Typography>
      <div className={styles.cardsBlock}>
        <Card
          to={urls.energy}
          title='Электроснабжение'
          description='Расчет мощности, токов и потребления'
          Icon={EnergyIcon}
          className={styles.cardContainer}
        />
        <Card
          to={isAdmin || isManager ? urls.warm : ''}
          title='Теплоснабжение'
          description='Расчет тепловой нагрyзки и оборудования'
          Icon={FlameIcon}
          className={classnames(styles.cardContainer, styles.cardWarm)}
        />
      </div>
    </div>
  );
};

export default TypeCalculation;
