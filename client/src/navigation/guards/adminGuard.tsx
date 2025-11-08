import { ReactNode } from 'react'
import { useLocation, Navigate } from 'react-router-dom'
import { useRole } from '@shared'
import { urls } from '../app.urls.ts'

interface AdminGuardProps {
  children: ReactNode
}

export const AdminGuard = ({ children }: AdminGuardProps) => {
  const { decodedToken, isAdmin, isManager } = useRole()
  const location = useLocation()

  if (!decodedToken) return null

  if (location.pathname === urls.admin && !isAdmin && !isManager) {
    return <Navigate to={urls.main} replace />
  }

  return <>{children}</>
}
