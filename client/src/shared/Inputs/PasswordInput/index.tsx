import { useState } from 'react'
import EyeIcon from '@assets/icons/eye.svg?react'
import HideEyeIcon from '@assets/icons/hide.svg?react'
import { IInputProps, TextInput } from '../TextInput'
import styles from './passwordInput.module.scss'

export const PasswordInput = (props: IInputProps) => {
  const [passwordType, setPasswordType] = useState('password')

  const togglePassword = () => {
    if (passwordType === 'password') {
      setPasswordType('text')
      return
    }
    setPasswordType('password')
  }

  return (
    <TextInput {...props} className={styles.input} type={passwordType}>
      <div className={styles.iconWrapper} onClick={togglePassword}>
        {passwordType === 'password' ? (
          <EyeIcon className={styles.icon} />
        ) : (
          <HideEyeIcon className={styles.icon} />
        )}
      </div>
    </TextInput>
  )
}
