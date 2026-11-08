import { Link } from 'react-router'
import { catalogApi } from '../api/catalog'
import { useApi } from '../api/useApi'
import { StatusMessage } from '../components/StatusMessage'

export function HomePage() {
  const categories = useApi((signal) => catalogApi.getCategories(signal), 'categories')

  return (
    <>
      <section className="hero">
        <h1>Ліки, вітаміни та медичні вироби</h1>
        <p>Замовляйте з доставкою кур'єром або бронюйте в найближчій аптеці мережі.</p>
        <Link to="/catalog" className="button">
          Перейти до каталогу
        </Link>
      </section>

      <section>
        <h2>Категорії</h2>
        <StatusMessage loading={categories.loading} error={categories.error} />
        <div className="category-grid">
          {categories.data?.map((root) => (
            <div key={root.id} className="card category-card">
              <Link to={`/catalog?categoryId=${root.id}`} className="category-card__title">
                {root.name} <span className="muted">({root.productCount})</span>
              </Link>
              <ul className="category-card__list">
                {root.children.map((child) => (
                  <li key={child.id}>
                    <Link to={`/catalog?categoryId=${child.id}`}>{child.name}</Link>
                  </li>
                ))}
              </ul>
            </div>
          ))}
        </div>
      </section>
    </>
  )
}
