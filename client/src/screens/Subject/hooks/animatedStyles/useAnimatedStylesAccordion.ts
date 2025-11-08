import { useSpring } from '@react-spring/web'
import { RefObject } from 'react'

export const useAnimatedStylesAccordion = (
  isOpen: boolean,
  contentRef: RefObject<HTMLDivElement>
) => {
  const contentStyle = useSpring({
    height: isOpen ? contentRef.current?.scrollHeight : 0,
    opacity: isOpen ? 1 : 0,
    config: { tension: 200, friction: 20 },
  })

  const arrowStyle = useSpring({
    transform: isOpen ? 'rotate(180deg)' : 'rotate(0deg)',
  })

  return { contentStyle, arrowStyle }
}
