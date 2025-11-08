import { CSSProperties, ReactNode } from 'react'

import { cn } from '@utils'

import styles from './Typography.module.scss'

interface Tags {
  h1: 'h1'
  h2: 'h2'
  h3: 'h3'
  h4: 'h4'
  h5: 'h5'
  h6: 'h6'
  p: 'p'
  div: 'div'
}

interface Variants {
  title_1: 'title_1'
  title_2: 'title_2'
  tittle_3: 'title_3'
  text_16_m: 'text_16_m'
  text_16_r: 'text_16_r'
  text_14_m: 'text_14_m'
  text_14_r: 'text_14_r'
  text_12_m: 'text_12_m'
  text_10_m: 'text_10_m'
}

type Tag = keyof Tags
type Variant = keyof Variants

interface TypographyProps {
  tag?: Tag
  variant?: Variant
  children: ReactNode
  style?: CSSProperties
  className?: string
  onClick?: () => void
}

export const Typography = ({
  tag = 'div',
  variant = 'title_1',
  className = '',
  children,
  onClick,
  style,
}: TypographyProps) => {
  const Component = tag

  return (
    <Component style={style} onClick={onClick} className={cn(className, styles[variant])}>
      {children}
    </Component>
  )
}
