import { NavLink, Outlet } from 'react-router'

const linkClass = ({ isActive }: { isActive: boolean }) =>
  isActive ? 'account-nav__link account-nav__link--active' : 'account-nav__link'

export function AdminLayout() {
  return (
    <div className="account-layout admin-layout">
      <nav className="card account-nav" aria-label="Розділи адмінки">
        <span className="admin-layout__title">Адмінка</span>
        <NavLink to="/admin" end className={linkClass}>
          Огляд
        </NavLink>
        <NavLink to="/staff/orders" className={linkClass}>
          Замовлення
        </NavLink>
        <NavLink to="/admin/products" className={linkClass}>
          Товари
        </NavLink>
        <NavLink to="/admin/categories" className={linkClass}>
          Категорії
        </NavLink>
        <NavLink to="/admin/manufacturers" className={linkClass}>
          Виробники
        </NavLink>
        <NavLink to="/admin/pharmacies" className={linkClass}>
          Аптеки
        </NavLink>
        <NavLink to="/admin/pharmacists" className={linkClass}>
          Фармацевти
        </NavLink>
        <NavLink to="/admin/stock" className={linkClass}>
          Залишки
        </NavLink>
        <NavLink to="/admin/promotions" className={linkClass}>
          Акції
        </NavLink>
        <NavLink to="/admin/customers" className={linkClass}>
          Клієнти
        </NavLink>
        <NavLink to="/admin/reports" className={linkClass}>
          Звіти
        </NavLink>
      </nav>
      <div className="account-layout__content">
        <Outlet />
      </div>
    </div>
  )
}
