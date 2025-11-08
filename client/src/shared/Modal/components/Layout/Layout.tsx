import { ReactNode, useEffect, useState } from 'react'

import { animated, useSpring, useTransition } from '@react-spring/web'

import styles from './styles.module.scss'

const ANIMATION_TIME = 300

interface LayoutProps {
  opened: boolean
  onClose?: () => void
  children: ReactNode
  className?: string
  container?: string
}

export const Layout = ({ onClose, children, opened, className }: LayoutProps) => {
  const [isVisible, setIsVisible] = useState(opened)

  useEffect(() => {
    setIsVisible(opened)
  }, [opened])

  const overlayTransition = useTransition(isVisible, {
    from: { opacity: 0 },
    enter: { opacity: 1 },
    leave: { opacity: 0 },
    config: { duration: ANIMATION_TIME },
  })

  const contentSpring = useSpring({
    opacity: isVisible ? 1 : 0,
    transform: isVisible ? 'scale(1)' : 'scale(0.9)',
    config: { duration: ANIMATION_TIME },
  })

  return (
    <div className={styles.container}>
      {overlayTransition(
        (style, item) =>
          item && (
            <animated.div style={style} className={styles.overlay} onClick={onClose} />
          )
      )}

      <animated.div style={contentSpring} className={`${styles.content} ${className}`}>
        {children}
      </animated.div>
    </div>
  )
}
