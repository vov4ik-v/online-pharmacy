import { Link, NavLink, useNavigate } from 'react-router'
import { useAuth } from '../../auth/useAuth'

const navClass = ({ isActive }: { isActive: boolean }) => (isActive ? 'nav__link nav__link--active' : 'nav__link')

export function Header() {
  const { user, initializing, logout } = useAuth()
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
        </nav>
        <div className="header__actions">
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
