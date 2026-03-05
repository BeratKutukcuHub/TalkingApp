import { Suspense, lazy } from 'react';
import type { ReactNode } from 'react';
import { createBrowserRouter, Navigate } from 'react-router-dom';
import AppLoadingScreen from '../components/AppLoadingScreen';
import ProtectedRoute from '../components/ProtectedRoute';

const MainLayout = lazy(() => import('../layouts/MainLayout'));
const AuthLayout = lazy(() => import('../layouts/AuthLayout'));
const LandingPage = lazy(() => import('../pages/landing/LandingPage'));
const AuthPage = lazy(() => import('../pages/auth/AuthPage'));
const AdminDashboardPage = lazy(() => import('../pages/admin/AdminDashboardPage'));
const FeaturePage = lazy(() => import('../pages/shared/FeaturePage'));
const MessagePage = lazy(() => import('../pages/messages/MessagePage') as Promise<{ default: React.ComponentType<object> }>);
const NotFoundPage = lazy(() => import('../pages/NotFoundPage'));

const withSuspense = (node: ReactNode) => (
  <Suspense fallback={<AppLoadingScreen />}>
    {node}
  </Suspense>
);

export const router = createBrowserRouter([
  {
    path: '/',
    element: withSuspense(<LandingPage />),
  },
  {
    path: '/auth',
    element: withSuspense(<AuthLayout />),
    children: [
      {
        index: true,
        element: withSuspense(<AuthPage />),
      },
    ],
  },
  {
    path: '/app',
    element: (
      <ProtectedRoute>
        {withSuspense(<MainLayout />)}
      </ProtectedRoute>
    ),
    children: [
      {
        index: true,
        element: <Navigate to="messages" replace />,
      },
      {
        path: 'messages',
        element: withSuspense(<MessagePage />),
      },
      {
        path: 'popular-groups',
        element: withSuspense(<FeaturePage />),
      },
      {
        path: 'popular-people',
        element: withSuspense(<FeaturePage />),
      },
      {
        path: 'faq',
        element: withSuspense(<FeaturePage />),
      },
    ],
  },
  {
    path: 'admin-dashboard',
    element: (
      <ProtectedRoute>
        {withSuspense(<AdminDashboardPage />)}
      </ProtectedRoute>
    ),
  },
  {
    path: '*',
    element: withSuspense(<NotFoundPage />),
  },
]);
