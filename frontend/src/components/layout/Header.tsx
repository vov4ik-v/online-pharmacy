import { Link, NavLink, useNavigate } from 'react-router'
import { useAuth } from '../../auth/useAuth'
import { useCart } from '../../cart/useCart'
import { NotificationBell } from '../../notifications/NotificationBell'

const navClass = ({ isActive }: { isActive: boolean }) => (isActive ? 'nav__link nav__link--active' : 'nav__link')

export function Header() {
  const { user, initializing, logout } = useAuth()
  const { cart } = useCart()
  const cartCount = cart?.totalQuantity ?? 0
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/')
  }

  return (
    <header className="header">
      <div className="container header__inner">
        <Link to="/" className="logo">
          <span className="logo__mark">+</span>
          <span className="logo__text">Аптека</span>
        </Link>
        <nav className="nav">
          <NavLink to="/catalog" className={navClass}>
            Каталог
          </NavLink>
          <NavLink to="/pharmacies" className={navClass}>
            Аптеки
          </NavLink>
          {user && user.role !== 'Customer' && (
            <NavLink to="/staff/orders" className={navClass}>
              Замовлення
            </NavLink>
          )}
          {user?.role === 'Admin' && (
            <NavLink to="/admin" className={navClass}>
              Адмінка
            </NavLink>
          )}
          {user?.role === 'Pharmacist' && (
            <NavLink to="/staff/stock" className={navClass}>
              Залишки
            </NavLink>
          )}
        </nav>
        <div className="header__actions">
          {!initializing && (!user || user.role === 'Customer') && (
            <Link to="/cart" className="header__cart" aria-label={`Кошик, товарів: ${cartCount}`}>
              <span aria-hidden="true">🛒</span>
              {cartCount > 0 && <span className="header__cart-badge">{cartCount}</span>}
            </Link>
          )}
          {!initializing && user && <NotificationBell userId={user.id} />}
          {initializing ? null : user ? (
            <>
              <Link to="/account" className="header__user">
                {user.fullName}
              </Link>
              <button type="button" className="button button--ghost" onClick={handleLogout}>
                Вийти
              </button>
            </>
          ) : (
            <Link to="/login" className="button button--ghost">
              Увійти
            </Link>
          )}
        </div>
      </div>
    </header>
  )
}
