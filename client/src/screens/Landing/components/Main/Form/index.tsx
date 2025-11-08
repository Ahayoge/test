import styles from '../../../landing.module.scss';
import { useSendMessage } from '@screens/Landing/hooks/useSendMessage.ts';
import { useLandingCtrl } from '@screens/Landing/hooks/useLandingCtrl.ts';
import { TextInput } from '@shared';

const Form = () => {
  const ctrl = useLandingCtrl();
  const { handleSubmit, isPending } = useSendMessage(ctrl);

  return (
    <div className={styles.form} id='contacts'>
      <div className={styles.formText}>
        <span style={{ fontSize: '32px' }}>
          Оставьте заявку, и мы свяжемся с вами и расскажем о всех условиях
        </span>
        <span style={{ fontSize: '24px' }}>
          Наш сервис поможет вам учесть все потребители на объекте и получить расчётную и полную
          мощность объекта
        </span>
      </div>
      <div className={styles.formInputs}>
        <TextInput
          value={ctrl.state.fullName}
          name='fullName'
          onChange={ctrl.handleChange}
          placeholder='ФИО'
          className={styles.input}
          type='text'
        />
        <TextInput
          mask='+{7} (000) 000-00-00'
          value={ctrl.state.phoneNumber}
          name='phoneNumber'
          onChange={ctrl.handleChange}
          placeholder='+7 (___) ___-__-__'
          className={styles.input}
        />
        <TextInput
          value={ctrl.state.email}
          name='email'
          onChange={ctrl.handleChange}
          placeholder='Почта'
          className={styles.input}
          type='email'
          disabled={isPending}
        />
        <button onClick={handleSubmit} className={styles.button}>
          Оставить Заявку
        </button>
      </div>
    </div>
  );
};

export default Form;
