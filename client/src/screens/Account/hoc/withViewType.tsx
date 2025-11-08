import { ComponentType, useState } from 'react'

export type ViewType = 'static' | 'edit'

interface WithViewTypeProps {
  viewType: ViewType
  setViewType: (viewType: ViewType) => void
}

export const withViewType = <P extends object>(
  WrappedComponent: ComponentType<P & WithViewTypeProps>
) => {
  return (props: P) => {
    const [viewType, setViewType] = useState<ViewType>('static')

    return <WrappedComponent {...props} viewType={viewType} setViewType={setViewType} />
  }
}
