import { NavLink, Outlet } from 'react-router'
import { useAuth } from '../../auth/useAuth'

const linkClass = ({ isActive }: { isActive: boolean }) =>
  isActive ? 'account-nav__link account-nav__link--active' : 'account-nav__link'

export function AccountLayout() {
  const { user } = useAuth()
  const isCustomer = user?.role === 'Customer'

  return (
    <div className="account-layout">
      <nav className="card account-nav" aria-label="Розділи кабінету">
        <NavLink to="/account" end className={linkClass}>
          Профіль
        </NavLink>
        {isCustomer && (
          <>
            <NavLink to="/account/orders" className={linkClass}>
              Мої замовлення
            </NavLink>
            <NavLink to="/account/loyalty" className={linkClass}>
              Бонусна картка
            </NavLink>
            <NavLink to="/account/prescriptions" className={linkClass}>
              Рецепти
            </NavLink>
            <NavLink to="/account/reminders" className={linkClass}>
              Нагадування
            </NavLink>
          </>
        )}
        <NavLink to="/notifications" className={linkClass}>
          Сповіщення
        </NavLink>
      </nav>
      <div className="account-layout__content">
        <Outlet />
      </div>
    </div>
  )
}
