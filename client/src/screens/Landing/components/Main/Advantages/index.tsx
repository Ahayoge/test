import styles from '../../../landing.module.scss';

const Advantages = () => {
  return (
    <div className={styles.containerAdvantages} id='advantages'>
      <h3>Наши преимущества</h3>
      <div className={styles.containerAdvantagesRow}>
        <div className={styles.containerAdvantagesInfoBlock}>
          <span>Сокращение времени выполнения рассчетов</span>
          <span style={{ marginTop: '40px' }}>
            на <span style={{ fontSize: '96px' }}>80%</span>
          </span>
        </div>
        <div className={styles.containerAdvantagesInfoBlock}>
          <span>Простая схема работы</span>
          <span style={{ fontSize: '20px', marginTop: '20px' }}>
            Расчет может быть выполнен сотрудниками не имеющими специального образования. Интуитивно
            понятный интерфейс
          </span>
        </div>
        <div className={styles.containerAdvantagesInfoBlock}>
          <span>Соответствие нормам</span>
          <span style={{ fontSize: '20px', marginTop: '20px' }}>
            Расчет выполненный нашей программой, руководствуется требованиями нормативной
            документации и автоматически их отслеживает
          </span>
        </div>
      </div>
    </div>
  );
};

export default Advantages;
