import { NavLink, Link } from 'react-router'

const navClass = ({ isActive }: { isActive: boolean }) => (isActive ? 'nav__link nav__link--active' : 'nav__link')

export function Header() {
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
          <Link to="/login" className="button button--ghost">
            Увійти
          </Link>
        </div>
      </div>
    </header>
  )
}
