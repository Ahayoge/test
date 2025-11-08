import { RouterProvider } from 'react-router-dom';

import { AuthProvider } from '@screens/Auth/components/AuthProvider';
import { Toaster } from 'sonner';

import '@styles/index.scss';

import appRouter from '../navigation/app.router.tsx';
import Landing from '@screens/Landing';
import ForgotPassword from '@screens/Auth/pages/ForgotPassword';
import ResetPassword from '@screens/Auth/pages/ResetPassword';
import { urls } from '../navigation/app.urls.ts';

export const App = () => {
  if (location.pathname === urls.powerbuild) {
    return (
      <>
        <Landing />
        <Toaster richColors position='top-right' style={{ marginTop: 35 }} />
      </>
    );
  }

  if (location.pathname === urls.forgotPassword) {
    return <ForgotPassword />;
  }

  if (location.pathname === urls.resetPassword) {
    return <ResetPassword />;
  }

  return (
    <AuthProvider>
      <RouterProvider router={appRouter} />
      <Toaster richColors position='top-right' style={{ marginTop: 35 }} />
    </AuthProvider>
  );
};
