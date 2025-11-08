import ReactDOM from 'react-dom/client'
import { RecoilRoot } from 'recoil'

import { QueryClient, QueryClientProvider } from '@tanstack/react-query'

import { App } from './app/App.tsx'
import '@styles/ui-kit.styles.scss'

export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 5,
      retryDelay: 1000,
      refetchOnWindowFocus: false,
    },
  },
})

ReactDOM.createRoot(document.getElementById('root')!).render(
  <RecoilRoot>
    <QueryClientProvider client={queryClient}>
      <App />
    </QueryClientProvider>
  </RecoilRoot>
)
