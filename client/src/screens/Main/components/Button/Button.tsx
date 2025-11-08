import { ComponentProps, ReactNode } from 'react';

import { cn } from '@utils';

import styles from './Button.module.scss';

type ButtonVariant = 'primary' | 'link';
interface ButtonProps extends ComponentProps<'button'> {
  variant?: ButtonVariant;
  children: ReactNode;
  dataTestId?: string;
}

export const ButtonMain = ({ variant = 'primary', children, className, ...props }: ButtonProps) => {
  const buttonStyles = cn(styles.button, styles[variant], className);

  return (
    <button data-testid={props.dataTestId} className={buttonStyles} {...props}>
      {children}
    </button>
  );
};
