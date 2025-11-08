import { CSSProperties, ReactNode, useEffect, useRef, useState } from 'react';

import { classnames, useOnClickOutside } from '@screens/Main';
import { FlippingArrow, SmoothDropdown, TextInput, Typography, useRole } from '@shared';

import styles from './Autocompleate.module.scss';
import { useInView } from 'react-intersection-observer';

/**
 * Интерфейс для пропсов компонента Autocomplete.
 *
 * @template Data Тип элемента данных, которые будут отображаться в выпадающем списке.
 */
interface AutocompleteProps<Data> {
  /**
   * Массив данных для Autocomplete.
   */
  data: Data[];

  /**
   * Имя поля, используемое для управления состоянием.
   */
  name: string;

  /**
   * Текущее значение поля ввода.
   */
  value: string;

  /**
   * Label для поля ввода.
   * @optional
   */
  label?: string;

  /**
   * Placeholder для поля ввода.
   * @optional
   */
  placeholder?: string;

  /**
   * Функция обратного вызова для изменения значения.
   *
   * @param value Новое значение.
   * @param name Имя поля.
   */
  onChange: (value: any, name: string) => void;

  /**
   * Функция для загрузки следующей страницы данных, если это необходимо.
   */
  fetchNextPage: () => void;

  /**
   * Флаг, который проверяется, есть ли следующая страница.
   * @optional
   */
  hasNextPage?: boolean;

  /**
   * Inline-стили для компонента.
   * @optional
   */
  style?: CSSProperties;

  /**
   * Функция для получения отображаемого значения элемента.
   * @optional
   */
  getDisplayValue?: (item: Data) => string;

  /**
   * Функция для получения значения элемента.
   * @optional
   */
  getValue?: (item: Data) => string;
  action?: string;
  handleActionClick?: () => void;
  menuHeight?: string;
  dataTestId?: string;
}

export const Autocomplete = <Data, _>(props: AutocompleteProps<Data>) => {
  const autocompleteRef = useRef<HTMLDivElement>(null);
  const [isOpen, setIsOpen] = useState(false);
  const { inView, ref } = useInView();
  const { decodedToken } = useRole();

  useOnClickOutside(autocompleteRef, () => setIsOpen(false));

  const handleSelect = (item: Data) => {
    const value = props.getValue ? props.getValue(item) : item;
    props.onChange(value, props.name);
    setIsOpen(false);
  };

  useEffect(() => {
    if (inView && props.hasNextPage) {
      props.fetchNextPage();
    }
  }, [inView, props.fetchNextPage, props.hasNextPage]);

  return (
    <div data-testid={props.dataTestId} className={styles.autocomplete} ref={autocompleteRef}>
      <TextInput
        name={props.name}
        value={props.value}
        onChange={props.onChange}
        label={props.label}
        placeholder={props.placeholder}
        autoComplete='off'
        onFocus={() => setIsOpen(true)}
        style={props.style}
      />
      <div className={styles.arrow}>
        <FlippingArrow isOpen={isOpen} />
      </div>
      <SmoothDropdown
        open={isOpen}
        maxHeight={180}
        className={classnames(
          styles.menu,
          {
            [styles.hide_menu]: !props.data || props.data.length === 0
          },
          props.menuHeight
        )}
      >
        {decodedToken?.licenseType !== 'Trial7' && props.action && (
          <div className={styles.action} onClick={props.handleActionClick}>
            <Typography className={styles.action_text} tag='p' variant='text_14_r'>
              {props.action}
            </Typography>
          </div>
        )}
        <div className={styles.menu_item_container}>
          {props.data &&
            props.data?.map((el, index) => (
              <div
                key={index}
                className={styles.menu_item}
                ref={ref}
                onClick={() => handleSelect(el)}
              >
                {props.getDisplayValue ? props.getDisplayValue(el) : (el as unknown as ReactNode)}
              </div>
            ))}
        </div>
      </SmoothDropdown>
    </div>
  );
};
