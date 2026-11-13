import { createBrowserRouter } from 'react-router'
import { RequireAuth } from './auth/RequireAuth'
import { Layout } from './components/layout/Layout'
import { AccountLayout } from './pages/account/AccountLayout'
import { AdminCategoriesPage } from './pages/admin/AdminCategoriesPage'
import { AdminCustomersPage } from './pages/admin/AdminCustomersPage'
import { AdminDashboardPage } from './pages/admin/AdminDashboardPage'
import { AdminLayout } from './pages/admin/AdminLayout'
import { AdminManufacturersPage } from './pages/admin/AdminManufacturersPage'
import { AdminPharmaciesPage } from './pages/admin/AdminPharmaciesPage'
import { AdminPharmacistsPage } from './pages/admin/AdminPharmacistsPage'
import { AdminProductFormPage } from './pages/admin/AdminProductFormPage'
import { AdminProductsPage } from './pages/admin/AdminProductsPage'
import { AdminPromotionsPage } from './pages/admin/AdminPromotionsPage'
import { AdminReportsPage } from './pages/admin/AdminReportsPage'
import { AdminStockPage } from './pages/admin/AdminStockPage'
import { LoyaltyPage } from './pages/account/LoyaltyPage'
import { MyOrdersPage } from './pages/account/MyOrdersPage'
import { PrescriptionsPage } from './pages/account/PrescriptionsPage'
import { RemindersPage } from './pages/account/RemindersPage'
import { ProfilePage } from './pages/account/ProfilePage'
import { CartPage } from './pages/CartPage'
import { CheckoutPage } from './pages/CheckoutPage'
import { CatalogPage } from './pages/CatalogPage'
import { HomePage } from './pages/HomePage'
import { LoginPage } from './pages/LoginPage'
import { NotFoundPage } from './pages/NotFoundPage'
import { NotificationsPage } from './pages/NotificationsPage'
import { OrderPage } from './pages/OrderPage'
import { PharmaciesPage } from './pages/PharmaciesPage'
import { ProductPage } from './pages/ProductPage'
import { RegisterPage } from './pages/RegisterPage'
import { StaffOrderPage } from './pages/staff/StaffOrderPage'
import { StaffOrdersPage } from './pages/staff/StaffOrdersPage'
import { StockPage } from './pages/staff/StockPage'

export const router = createBrowserRouter([
  {
    element: <Layout />,
    children: [
      { index: true, element: <HomePage /> },
      { path: 'catalog', element: <CatalogPage /> },
      { path: 'products/:id', element: <ProductPage /> },
      { path: 'pharmacies', element: <PharmaciesPage /> },
      { path: 'login', element: <LoginPage /> },
      { path: 'register', element: <RegisterPage /> },
      {
        path: 'account',
        element: (
          <RequireAuth>
            <AccountLayout />
          </RequireAuth>
        ),
        children: [
          { index: true, element: <ProfilePage /> },
          {
            path: 'orders',
            element: (
              <RequireAuth roles={['Customer']}>
                <MyOrdersPage />
              </RequireAuth>
            ),
          },
          {
            path: 'prescriptions',
            element: (
              <RequireAuth roles={['Customer']}>
                <PrescriptionsPage />
              </RequireAuth>
            ),
          },
          {
            path: 'reminders',
            element: (
              <RequireAuth roles={['Customer']}>
                <RemindersPage />
              </RequireAuth>
            ),
          },
          {
            path: 'loyalty',
            element: (
              <RequireAuth roles={['Customer']}>
                <LoyaltyPage />
              </RequireAuth>
            ),
          },
        ],
      },
      {
        path: 'cart',
        element: (
          <RequireAuth roles={['Customer']}>
            <CartPage />
          </RequireAuth>
        ),
      },
      {
        path: 'checkout',
        element: (
          <RequireAuth roles={['Customer']}>
            <CheckoutPage />
          </RequireAuth>
        ),
      },
      {
        path: 'orders/:id',
        element: (
          <RequireAuth roles={['Customer']}>
            <OrderPage />
          </RequireAuth>
        ),
      },
      {
        path: 'staff/orders',
        element: (
          <RequireAuth roles={['Pharmacist', 'Admin']}>
            <StaffOrdersPage />
          </RequireAuth>
        ),
      },
      {
        path: 'staff/orders/:id',
        element: (
          <RequireAuth roles={['Pharmacist', 'Admin']}>
            <StaffOrderPage />
          </RequireAuth>
        ),
      },
      {
        path: 'staff/stock',
        element: (
          <RequireAuth roles={['Pharmacist']}>
            <StockPage />
          </RequireAuth>
        ),
      },
      {
        path: 'notifications',
        element: (
          <RequireAuth>
            <NotificationsPage />
          </RequireAuth>
        ),
      },
      {
        path: 'admin',
        element: (
          <RequireAuth roles={['Admin']}>
            <AdminLayout />
          </RequireAuth>
        ),
        children: [
          { index: true, element: <AdminDashboardPage /> },
          { path: 'products', element: <AdminProductsPage /> },
          { path: 'products/new', element: <AdminProductFormPage /> },
          { path: 'products/:id', element: <AdminProductFormPage /> },
          { path: 'categories', element: <AdminCategoriesPage /> },
          { path: 'manufacturers', element: <AdminManufacturersPage /> },
          { path: 'pharmacies', element: <AdminPharmaciesPage /> },
          { path: 'pharmacists', element: <AdminPharmacistsPage /> },
          { path: 'stock', element: <AdminStockPage /> },
          { path: 'promotions', element: <AdminPromotionsPage /> },
          { path: 'customers', element: <AdminCustomersPage /> },
          { path: 'reports', element: <AdminReportsPage /> },
        ],
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
])
