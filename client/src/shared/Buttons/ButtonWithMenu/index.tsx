import { useRef, useState } from 'react'

import Dots from '@assets/icons/dots.svg?react'
import { animated, useSpring } from '@react-spring/web'

import usePopup from '../../hooks/usePopup.ts'

import styles from './buttonWithMenu.module.scss'

interface IProps {
  item: any
  items: { label: string; onClick: (item: any) => void; buttonContent?: JSX.Element }[]
  className?: string
}

export const ButtonMenu = (props: IProps) => {
  const [isOpen, setIsOpen] = useState(false)
  const ref = useRef<HTMLDivElement>(null)
  const buttonRef = useRef<HTMLButtonElement>(null)

  usePopup(ref, setIsOpen)

  const menuAnimation = useSpring({
    opacity: isOpen ? 1 : 0,
    transform: isOpen ? 'translateY(0)' : 'translateY(-20px)',
    config: { tension: 300, friction: 20 },
  })

  return (
    <div className={styles.buttonMenu}>
      <button ref={buttonRef} onClick={() => setIsOpen(!isOpen)}>
        <Dots />
      </button>
      {isOpen && (
        <animated.div style={menuAnimation} ref={ref} className={styles.options}>
          {props.items.map((item, index) => (
            <button
              key={index}
              className={styles.buttons}
              onClick={() => {
                item.onClick(props.item)
                setIsOpen(false)
              }}
            >
              {item.buttonContent}
              {item.label}
            </button>
          ))}
        </animated.div>
      )}
    </div>
  )
}
