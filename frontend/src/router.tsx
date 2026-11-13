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
import { RouteErrorPage } from './pages/RouteErrorPage'
import { StaffOrderPage } from './pages/staff/StaffOrderPage'
import { StaffOrdersPage } from './pages/staff/StaffOrdersPage'
import { StockPage } from './pages/staff/StockPage'

export const router = createBrowserRouter([
  {
    element: <Layout />,
    errorElement: <RouteErrorPage />,
    children: [
      { index: true, handle: { title: '' }, element: <HomePage /> },
      { path: 'catalog', handle: { title: 'Каталог' }, element: <CatalogPage /> },
      { path: 'products/:id', element: <ProductPage /> },
      { path: 'pharmacies', handle: { title: 'Аптеки' }, element: <PharmaciesPage /> },
      { path: 'login', handle: { title: 'Вхід' }, element: <LoginPage /> },
      { path: 'register', handle: { title: 'Реєстрація' }, element: <RegisterPage /> },
      {
        path: 'account',
        element: (
          <RequireAuth>
            <AccountLayout />
          </RequireAuth>
        ),
        children: [
          { index: true, handle: { title: 'Профіль' }, element: <ProfilePage /> },
          {
            path: 'orders',
            handle: { title: 'Мої замовлення' },
            element: (
              <RequireAuth roles={['Customer']}>
                <MyOrdersPage />
              </RequireAuth>
            ),
          },
          {
            path: 'prescriptions',
            handle: { title: 'Мої рецепти' },
            element: (
              <RequireAuth roles={['Customer']}>
                <PrescriptionsPage />
              </RequireAuth>
            ),
          },
          {
            path: 'reminders',
            handle: { title: 'Нагадування' },
            element: (
              <RequireAuth roles={['Customer']}>
                <RemindersPage />
              </RequireAuth>
            ),
          },
          {
            path: 'loyalty',
            handle: { title: 'Бонусна картка' },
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
        handle: { title: 'Кошик' },
        element: (
          <RequireAuth roles={['Customer']}>
            <CartPage />
          </RequireAuth>
        ),
      },
      {
        path: 'checkout',
        handle: { title: 'Оформлення замовлення' },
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
        handle: { title: 'Замовлення' },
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
        handle: { title: 'Залишки аптеки' },
        element: (
          <RequireAuth roles={['Pharmacist']}>
            <StockPage />
          </RequireAuth>
        ),
      },
      {
        path: 'notifications',
        handle: { title: 'Сповіщення' },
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
          { index: true, handle: { title: 'Адмінка' }, element: <AdminDashboardPage /> },
          { path: 'products', handle: { title: 'Товари' }, element: <AdminProductsPage /> },
          { path: 'products/new', handle: { title: 'Новий товар' }, element: <AdminProductFormPage /> },
          { path: 'products/:id', handle: { title: 'Редагування товару' }, element: <AdminProductFormPage /> },
          { path: 'categories', handle: { title: 'Категорії' }, element: <AdminCategoriesPage /> },
          { path: 'manufacturers', handle: { title: 'Виробники' }, element: <AdminManufacturersPage /> },
          { path: 'pharmacies', handle: { title: 'Аптеки' }, element: <AdminPharmaciesPage /> },
          { path: 'pharmacists', handle: { title: 'Фармацевти' }, element: <AdminPharmacistsPage /> },
          { path: 'stock', handle: { title: 'Залишки' }, element: <AdminStockPage /> },
          { path: 'promotions', handle: { title: 'Акції' }, element: <AdminPromotionsPage /> },
          { path: 'customers', handle: { title: 'Клієнти' }, element: <AdminCustomersPage /> },
          { path: 'reports', handle: { title: 'Звіти' }, element: <AdminReportsPage /> },
        ],
      },
      { path: '*', handle: { title: 'Сторінку не знайдено' }, element: <NotFoundPage /> },
    ],
  },
])
