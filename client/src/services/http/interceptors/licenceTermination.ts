import http from '@services/http'
import { Resetter } from 'recoil'

export const licenseTermination = (resetState: Resetter) => {
  http.interceptors.response.use(
    (response) => response,
    (error) => {
      const shouldLogout = error.response && error.response.status === 403

      if (shouldLogout) {
        resetState()
        localStorage.removeItem('data')
        localStorage.removeItem('accessToken')
      }
      throw error
    }
  )
}
