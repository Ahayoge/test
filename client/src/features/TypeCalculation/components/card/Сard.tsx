import { FC, SVGProps } from 'react';
import { Link } from 'react-router-dom';
import { Typography } from '@shared';
import { classnames } from '@screens/Main';

import styles from './Card.module.scss';

interface CardProps {
  title: string;
  description: string;
  Icon: FC<SVGProps<SVGSVGElement>>;
  className?: string;
  to: string;
}

export const Card = (props: CardProps) => {
  const { title, className = '', description, Icon, to } = props;

  return (
    <Link to={to} className={styles.link}>
      <div className={classnames(className, styles.card)}>
        <Icon className={styles.icon} />
        <div className={styles.textBlock}>
          <Typography variant='title_2'>{title}</Typography>
          <Typography className={styles.description} variant='text_16_m'>
            {description}
          </Typography>
        </div>
      </div>
    </Link>
  );
};
