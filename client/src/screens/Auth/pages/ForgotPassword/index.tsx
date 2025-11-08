import s from './forgotPassword.module.scss';
import { useEffect, useState } from 'react';
import { cn } from '@utils';
import { Button, TextInput, Typography } from '@shared';
import AuthApi from '@screens/Auth/auth.api.ts';
import rightPanel from '@assets/images/rightPanel.jpg';
import styles from '@screens/Auth/auth.module.scss';
import { LeftArrowIcon } from '../../../../shared/Breadcrumbs/ui/LeftArrowIcon/LeftArrow.tsx';
import { urls } from '../../../../navigation/app.urls.ts';

const ForgotPassword = () => {
  const [email, setEmail] = useState<string>('');
  const [submit, setSubmit] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [isButtonDisabled, setIsButtonDisabled] = useState<boolean>(false);
  const [timer, setTimer] = useState<number>(60);

  const changeEmailHandler = (val: string): void => {
    setEmail(val);
    setError(null);
  };

  const validateEmail = (email: string): boolean => {
    const emailRegex = /^\w+([.-]?\w+)*@\w+([.-]?\w+)*(\.\w\w+)+$/;
    if (!email) {
      setError('Введите email');
      return false;
    } else if (!emailRegex.test(email)) {
      setError('Email введен неправильно');
      return false;
    }
    return true;
  };

  const handleSubmit = () => {
    if (validateEmail(email)) {
      setSubmit(true);
      setIsButtonDisabled(true);
      setTimer(60);

      const interval = setInterval(() => {
        setTimer((prev) => {
          if (prev <= 1) {
            clearInterval(interval);
            setIsButtonDisabled(false);
            return 0;
          }
          return prev - 1;
        });
      }, 1000);
    }
  };

  useEffect(() => {
    if (submit) {
      AuthApi.forgotPassword(email)
        .then(() => {
          setSubmit(false);
        })
        .catch(() => {
          setError('Ошибка при отправке запроса');
          setIsButtonDisabled(false);
        });
    }
  }, [submit]);

  return (
    <div className={styles.loginPage}>
      <div className={s.layout}>
        <div className={cn('flex-form', s.title)}>
          <div className={s.returnMain}>
            <LeftArrowIcon className={s.icon} />
            <Typography
              className={s.label}
              onClick={() => location.replace(urls.main)}
              tag='div'
              variant='text_12_m'
            >
              На главную
            </Typography>
          </div>
          <Typography variant='title_2'>Восстановление пароля</Typography>
        </div>
        <div className={cn('flex-form', s.content)}>
          <div className={cn('flex-form', s.fields)}>
            <div className={s.container}>
              <TextInput
                label='Почта'
                name='email'
                value={email}
                onChange={changeEmailHandler}
                placeholder='Почта'
                type='text'
                autoComplete='off'
                error={!!error}
                errorText={error as string}
              />
              <Typography className={s.text} variant='text_16_m'>
                Отправим ссылку на восстановление пароля на указанную вами почту
              </Typography>
            </div>
          </div>
          <Button onClick={handleSubmit} type='button' theme='primary' disabled={isButtonDisabled}>
            {isButtonDisabled ? `Отправить ссылку (${timer}s)` : 'Отправить ссылку'}
          </Button>
        </div>
      </div>
      <img src={rightPanel} alt='Right-Panel' />
    </div>
  );
};

export default ForgotPassword;
