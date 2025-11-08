import {
  ChangeEvent,
  CSSProperties,
  forwardRef,
  HTMLInputTypeAttribute,
  PropsWithChildren,
  useContext,
  useEffect,
  useRef
} from 'react';

import { IMaskInput } from 'react-imask';
import { ValidationContext } from '@shared';
import { cn } from '@utils';

export interface IInputProps {
  style?: CSSProperties;
  inputStyle?: CSSProperties;
  value: any;
  name: string;
  onChange: (val: string, name: string) => void;
  disabled?: boolean;
  type?: HTMLInputTypeAttribute;
  className?: string;
  placeholder?: string;
  maxLength?: number;
  minLength?: number;
  label?: string;
  size?: 'small' | 'smallest';
  autoComplete?: 'off' | 'on';
  serverError?: string;
  autofocus?: boolean;
  onFocus?: () => void;
  onBlur?: () => void;
  error?: boolean;
  errorText?: string;
  dataTestId?: string;
  mask?: string;
}

export const TextInput = forwardRef<HTMLInputElement, PropsWithChildren<IInputProps>>(
  (props, ref) => {
    const inputRef = useRef<HTMLInputElement | null>(null);
    const context = useContext(ValidationContext);
    const error = context.errors[props.name]?.message || props.error;
    const isError = Boolean(error || props.serverError);

    const handleChange = (e: ChangeEvent<HTMLInputElement>) => {
      props.onChange(e.target.value, props.name);
    };

    useEffect(() => {
      if (props.autofocus && inputRef.current) {
        inputRef.current?.focus({ preventScroll: true });
      }
    }, []);

    if (props.mask) {
      return (
        <div className='input-wrapper' style={props.style}>
          {props.label && (
            <span style={{ display: 'flex', marginBottom: '8px' }} className='text--body'>
              {props.label}
            </span>
          )}
          <IMaskInput
            mask={props.mask}
            value={props.value}
            name={props.name}
            className={cn('text-input', props.className || '')}
            style={props.inputStyle}
            placeholder={props.placeholder}
            disabled={props.disabled}
            data-testid={props.dataTestId}
            onAccept={(val: string) => props.onChange(val, props.name)}
            inputRef={ref || inputRef}
            onBlur={props.onBlur}
            onFocus={props.onFocus}
            data-size={props.size}
            autoComplete={props.autoComplete ?? 'off'}
          />
          {isError && (
            <span
              style={{ marginTop: '5px' }}
              className={cn('text--error', 'text--body-xs', 'text-400')}
            >
              {props.errorText ?? error}
            </span>
          )}
        </div>
      );
    }

    return (
      <div className='input-wrapper' style={props.style}>
        {props.label && (
          <span
            style={{
              display: 'flex',
              marginBottom: '8px'
            }}
            className='text--body'
          >
            {props.label}
          </span>
        )}
        {props.children}
        <input
          ref={ref || inputRef}
          data-error={isError}
          type={props.type ?? 'text'}
          value={props.value}
          className={cn('text-input', props.className || '')}
          onChange={handleChange}
          data-size={props.size}
          autoComplete={props.autoComplete ?? 'off'}
          style={props.inputStyle}
          onBlur={props.onBlur}
          onFocus={props.onFocus}
          disabled={props.disabled}
          placeholder={props.placeholder}
          data-testid={props.dataTestId}
        />
        {isError && (
          <span
            style={{ marginTop: '5px' }}
            className={cn('text--error', 'text--body-xs', 'text-400')}
          >
            {props.errorText ?? error}
          </span>
        )}
      </div>
    );
  }
);
