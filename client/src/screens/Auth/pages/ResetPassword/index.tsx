import s from './resetPassword.module.scss';
import { useEffect, useState } from 'react';
import queryString from 'query-string';
import AuthApi from '@screens/Auth/auth.api.ts';
import { cn } from '@utils';
import { Button, PasswordInput, Typography } from '@shared';
import styles from '../../auth.module.scss';
import rightPanel from '@assets/images/rightPanel.jpg';
import { LeftArrowIcon } from '../../../../shared/Breadcrumbs/ui/LeftArrowIcon/LeftArrow.tsx';
import { urls } from '../../../../navigation/app.urls.ts';

interface IData {
  email: string;
  token: string;
  password: string;
  password_confirmation: string;
}

const ResetPassword = () => {
  const [submit, setSubmit] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const parse = queryString.parse(location.search) as {
    Email: string;
    Token: string;
  };

  const [data, setData] = useState<IData>({
    email: parse.Email ?? '',
    token: parse.Token ?? '',
    password: '',
    password_confirmation: ''
  });

  const handleChange = (val: string, name: string): void => {
    setData((prevState) => ({ ...prevState, [name]: val }));
    setError(null);
  };

  const validatePasswords = (): boolean => {
    if (data.password !== data.password_confirmation) {
      setError('Пароли не совпадают');
      return false;
    }
    return true;
  };

  const handleSubmit = () => {
    if (validatePasswords()) {
      setSubmit(true);
    }
  };

  useEffect(() => {
    if (submit) {
      AuthApi.resetPassword(data)
        .then(() => {
          setSubmit(false);
          location.replace(urls.main);
        })
        .catch(() => {
          setError('Ошибка при сбросе пароля');
          setSubmit(false);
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
          <Typography variant='title_2'>Придумайте новый пароль</Typography>
        </div>
        <div className={cn('flex-form', s.content)}>
          <div className={cn('flex-form', s.fields)}>
            <PasswordInput
              label='Пароль'
              name='password'
              value={data.password}
              onChange={handleChange}
              placeholder='Пароль'
              autoComplete='off'
              error={!!error}
              errorText={error as string}
            />
            <PasswordInput
              label='Повторите пароль'
              name='password_confirmation'
              value={data.password_confirmation}
              onChange={handleChange}
              placeholder='Пароль'
              autoComplete='off'
              error={!!error}
              errorText={error as string}
            />
          </div>
          <Button onClick={handleSubmit} type='button' theme='primary'>
            Сохраните
          </Button>
        </div>
      </div>
      <img src={rightPanel} alt='Right-Panel' />
    </div>
  );
};

export default ResetPassword;
