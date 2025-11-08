import { PropsWithChildren, useEffect, useRef } from 'react'

import { animated, easings, useTransition } from '@react-spring/web'
import { cn } from '@utils'

import css from './smoothDropdown.module.scss'

interface IProps {
  open: boolean
  className?: string
  overflow?: string
  maxHeight?: number
}

export const SmoothDropdown = (props: PropsWithChildren<IProps>) => {
  const contentRef = useRef<HTMLDivElement>(null)

  // Динамическое обновление высоты выпадающего списка
  useEffect(() => {
    if (props.open && contentRef.current) {
      let ht = contentRef.current.scrollHeight
      if (props.maxHeight) {
        ht = Math.min(props.maxHeight + 4, ht + 4)
      }
      contentRef.current.style.maxHeight = `${ht}px`
    }
  }, [props.open, props.children, props.maxHeight])

  const transition = useTransition(props.open, {
    initial: {
      opacity: props.open ? 1 : 0.5,
    },
    from: { opacity: 0.5 },
    enter: () => async (next) => {
      await new Promise((res) => setTimeout(() => res(true), 50))

      await next({ opacity: 1 })

      if (contentRef.current?.classList) {
        contentRef.current.classList.remove(css.hidden)
        if (props.overflow) contentRef.current.classList.add(css[props.overflow])
      }
    },
    leave: () => async (next) => {
      // eslint-disable-next-line @typescript-eslint/ban-ts-comment
      // @ts-expect-error
      contentRef.current.classList.remove(css.resolved)

      if (props.overflow) {
        // eslint-disable-next-line @typescript-eslint/ban-ts-comment
        // @ts-expect-error
        contentRef.current.classList.remove(css[props.overflow])
      }
      // eslint-disable-next-line @typescript-eslint/ban-ts-comment
      // @ts-expect-error
      contentRef.current.classList.add(css.hidden)

      // wait for some magic to make a browser recognize that the styles has changed
      await new Promise((res) => setTimeout(() => res(true), 50))

      await next({ opacity: 0.5, maxHeight: 0 })
    },
    onRest: (ev: any) => {
      if (!contentRef.current) return

      if (props.open && ev.finished && !props.maxHeight) {
        contentRef.current.classList.add(css.resolved)
      }
    },
    // If set to 300, real animation duration appears to be 350-380ms
    config: { duration: 250, easing: easings.easeInOutQuad },
    expires: true,
  })

  return transition((style, item) => {
    if (!item) return null
    // eslint-disable-next-line @typescript-eslint/ban-ts-comment
    // @ts-expect-error
    if (!props.open) style.overflow = 'hidden'

    return (
      <animated.div
        className={cn(css.content, props.className)}
        style={style}
        ref={contentRef}
      >
        <div>{props.children}</div>
      </animated.div>
    )
  })
}
