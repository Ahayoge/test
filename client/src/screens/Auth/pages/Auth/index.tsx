import { useState } from 'react';

import { AuthTypeEnum } from '@enums';
import CredentialsForm from '@screens/Auth/components/CredentialsForm';
import useAuthCtrl from '@screens/Auth/hooks/useAuthCtrl.ts';
import { Button, LoaderPage, Typography, ValidationForm } from '@shared';
import { cn } from '@utils';
import rightPanel from '@assets/images/rightPanel.jpg';

import AuthContext from '../../auth.context.ts';

import styles from '../../auth.module.scss';

const Auth = () => {
  const [authType, setAuthType] = useState(AuthTypeEnum.login);
  const authCtrl = useAuthCtrl({ actionType: authType });

  const actionName = authType === AuthTypeEnum.register ? authCtrl.register : authCtrl.login;

  if (actionName.isPending) {
    return <LoaderPage inscription={`Кажется, вы тут уже были...\nПытаемся авторизоваться...`} />;
  }

  const changeType = () => {
    authType === AuthTypeEnum.register
      ? setAuthType(AuthTypeEnum.login)
      : setAuthType(AuthTypeEnum.register);
  };

  const renderContent = () => {
    return (
      <CredentialsForm actionType={authType} serverError={actionName.error?.message ?? ''}>
        <Button loading={actionName.isPending} type='submit' theme='primary'>
          {authType === AuthTypeEnum.register ? 'Регистрация' : 'Войти'}
        </Button>
        <div className={styles.linkBox}>
          <Typography variant='text_14_m' className={styles.questions}>
            {authType === AuthTypeEnum.register ? 'Уже есть аккаунт?' : 'У вас еще нет аккаунта?'}
          </Typography>
          <Typography className={styles.link} variant='text_14_m' onClick={changeType}>
            {authType === AuthTypeEnum.register ? 'Войти' : 'Зарегистрироваться'}
          </Typography>
        </div>
      </CredentialsForm>
    );
  };

  return (
    <AuthContext.Provider
      value={{
        values: authCtrl.authValues,
        onChange: authCtrl.handleChange
      }}
    >
      <div data-testid='AuthPage' className={styles.loginPage}>
        <div className={styles.wrapper}>
          <ValidationForm
            errors={authCtrl.validationCtrl.errors}
            onSubmit={authCtrl.validationCtrl.handleSubmit}
          >
            <div className={cn('flex-form', styles.content)}>{renderContent()}</div>
          </ValidationForm>
        </div>
        <img src={rightPanel} className={styles.rightPanel} alt='Right-Panel' />
      </div>
    </AuthContext.Provider>
  );
};

export default Auth;
