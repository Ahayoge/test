import { createBrowserRouter } from 'react-router-dom'

import { Layout } from '@shared'

import appRoutes from './app.routes.tsx'
import ErrorBoundary from '../app/providers/ErrorBoundary/ErrorBoundary.tsx'

const appRouter = createBrowserRouter([
  {
    element: (
      <ErrorBoundary>
        <Layout />
      </ErrorBoundary>
    ),
    children: appRoutes,
  },
])
export default appRouter
