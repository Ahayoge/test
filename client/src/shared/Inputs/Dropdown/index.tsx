import { CSSProperties, useContext, useEffect, useMemo, useRef, useState } from 'react'
import { useInView } from 'react-intersection-observer'
import { FlippingArrow, SmoothDropdown, ValidationContext } from '@shared'
import { IOption } from '@types'
import { cn } from '@utils'

import usePopup from '../../hooks/usePopup.ts'

import styles from './dropdown.module.scss'
import { classnames } from '@screens/Main'

export interface IDropdownProps<T extends string | number> {
  options: IOption<T>[]
  selectedOption?: IOption<T>['value']
  hideOptionId?: IOption<T>['value']
  onSelect: (option: T, name: string) => void
  name: string
  loading?: boolean
  label?: string
  title?: string
  serverError?: string
  disabled?: boolean
  style?: CSSProperties
  inputStyle?: CSSProperties
  className?: string
  paginate?: boolean
  fetchNextPage?: () => void
}

export const Dropdown = <T extends string | number>(props: IDropdownProps<T>) => {
  const { ref: refPaginate, inView } = useInView({
    threshold: 1.0,
  })

  const context = useContext(ValidationContext)
  const error = context.errors[props.name]?.message
  const isError = Boolean(error || props.serverError)

  const ref = useRef(null)
  const [isOpen, setIsOpen] = useState(false)
  usePopup(ref, setIsOpen)

  useEffect(() => {
    if (inView && props.fetchNextPage) {
      props.fetchNextPage()
    }
  }, [inView, props.fetchNextPage])

  const selectedOption = useMemo(() => {
    return props.options?.find((o) => o?.value === props?.selectedOption)
  }, [props.selectedOption, props.options])

  const handleChange = (optionValue: T) => () => {
    props.onSelect(optionValue, props.name)
    setIsOpen(false)
  }

  return (
    <div style={props.style}>
      {props.label && (
        <span className={cn('text--body', styles.label)}>{props.label}</span>
      )}
      <div className={styles.wrapper} ref={ref}>
        <div
          data-error={isError}
          data-disabled={props.disabled}
          data-open={isOpen}
          className={cn(styles.input, props.className)}
          style={props.inputStyle}
          onClick={!props.disabled ? () => setIsOpen(!isOpen) : undefined}
        >
          {props.selectedOption ? (
            <span className={styles.select}> {selectedOption?.title}</span>
          ) : (
            <span
              className={classnames(styles.select_placeholder, {
                [styles.select_error]: isError,
              })}
            >
              {props.title}
            </span>
          )}
          <div className={styles.arrow}>
            <FlippingArrow isOpen={isOpen} />
          </div>
        </div>

        <div style={{ marginTop: '5px' }}>
          {isError && <span className={styles.select_error_helper}>{error}</span>}
        </div>

        <SmoothDropdown
          open={isOpen}
          className={styles.list}
          maxHeight={250}
          overflow="auto"
        >
          {props.options
            ?.filter((option) => option.value !== props.hideOptionId)
            ?.map((option, index) => (
              <div
                ref={refPaginate}
                key={index}
                className={cn(
                  styles.menuOption,
                  props.selectedOption === option.value ? 'selected-option' : ''
                )}
                onClick={handleChange(option.value)}
              >
                <span className={styles.select_item}>{option.title}</span>
              </div>
            ))}
        </SmoothDropdown>
      </div>
    </div>
  )
}
