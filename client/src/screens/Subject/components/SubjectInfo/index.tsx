import { useRecoilValue } from 'recoil'
import { useRef, useState } from 'react'
import { animated } from '@react-spring/web'
import Arrow from '@assets/icons/info_subject_arrow.svg?react'

import subjectAtom from '@screens/Subject/atoms/subject.atom.ts'
import { Typography } from '@shared'

import styles from './subjectInfo.module.scss'
import { useAnimatedStylesAccordion } from '@screens/Subject/hooks/animatedStyles/useAnimatedStylesAccordion.ts'

const SubjectInfo = () => {
  const [isOpen, setIsOpen] = useState(false)
  const subjectState = useRecoilValue(subjectAtom)
  const contentRef = useRef<HTMLDivElement>(null)

  const { contentStyle, arrowStyle } = useAnimatedStylesAccordion(isOpen, contentRef)

  const toggleAccordion = () => setIsOpen(!isOpen)

  return (
    <div style={{ display: 'flex', flexDirection: 'column' }}>
      <div className={styles.infoMainBlock}>
        <Typography tag="h1" variant="title_1">
          {subjectState.name}
        </Typography>
        <div className={styles.title_container} onClick={toggleAccordion}>
          <Typography className={styles.typography} variant="text_16_m">
            Информация об объекте
          </Typography>
          <animated.div className={styles.arrow_icon_box} style={arrowStyle}>
            <Arrow />
          </animated.div>
        </div>
        <animated.div
          style={{
            ...contentStyle,
            overflow: 'hidden',
          }}
        >
          <div ref={contentRef} className={styles.infoBlock}>
            <div className={styles.block}>
              <div>
                <p>Регион:</p>
                <span>{subjectState.region}</span>
              </div>
              <div>
                <p>Заказчик:</p>
                <span>{subjectState.customer}</span>
              </div>
            </div>
            <div className={styles.block}>
              <div>
                <p>Площадь:</p>
                <span>{subjectState.totalArea}</span>
              </div>
              {subjectState.description && (
                <div>
                  <p>Примечание:</p>
                  <span>{subjectState.description}</span>
                </div>
              )}
            </div>
          </div>
        </animated.div>
      </div>
    </div>
  )
}

export default SubjectInfo
