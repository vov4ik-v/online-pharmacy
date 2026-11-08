import { Link } from 'react-router'

export function NotFoundPage() {
  return (
    <section className="not-found">
      <h1>404</h1>
      <p>Такої сторінки не існує.</p>
      <Link to="/" className="button">
        На головну
      </Link>
    </section>
  )
}
