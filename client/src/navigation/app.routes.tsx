import { lazy } from 'react';

import { urls } from './app.urls.ts';
import { IRoute } from './navigation.types.ts';
import { AdminGuard } from './guards/adminGuard.tsx';

const Main = lazy(() => import('@screens/Main/Main.tsx'));
const VerifyEmail = lazy(() => import('@screens/Auth/pages/VerifyEmail'));
const WebReport = lazy(() => import('@screens/WebReport/WebReport'));
const Subject = lazy(() => import('@screens/Subject'));
const Account = lazy(() => import('@screens/Account/account'));
const Admin = lazy(() => import('@screens/Admin/admin.tsx'));
const NotFound = lazy(() => import('@screens/NotFound/NotFound.tsx'));
const TypeCalculation = lazy(() => import('@features/TypeCalculation/TypeCalculation.tsx'));
const WarmSubject = lazy(() => import('../modules/warm/screens/WarmSubject/WarmSubject.tsx'));

const appRoutes: IRoute[] = [
  {
    path: urls.main,
    element: <TypeCalculation />
  },
  {
    path: urls.energy,
    element: <Main />
  },
  {
    path: urls.verifyEmail,
    element: <VerifyEmail />
  },
  {
    path: urls.webReport,
    element: <WebReport />
  },
  {
    path: urls.subject,
    element: <Subject />
  },
  {
    path: urls.account,
    element: <Account />
  },
  {
    path: urls.admin,
    element: (
      <AdminGuard>
        <Admin />
      </AdminGuard>
    )
  },
  {
    path: urls.notFound,
    element: <NotFound />
  },
  {
    path: urls.warm,
    element: <WarmSubject />
  }
];

export default appRoutes;
