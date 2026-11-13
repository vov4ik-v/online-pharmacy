import { isRouteErrorResponse, Link, useRouteError } from 'react-router'
import { useDocumentTitle } from '../hooks/useDocumentTitle'

export function RouteErrorPage() {
  const error = useRouteError()
  useDocumentTitle('Помилка')
  const message = isRouteErrorResponse(error)
    ? `${error.status} ${error.statusText}`
    : error instanceof Error
      ? error.message
      : 'Невідома помилка'

  return (
    <div className="container route-error">
      <div className="card">
        <h1>Щось пішло не так</h1>
        <p>Сторінка не змогла відобразитися. Спробуйте оновити її або поверніться на головну.</p>
        <p className="muted route-error__details">{message}</p>
        <div className="inline-form">
          <button type="button" className="button" onClick={() => window.location.reload()}>
            Оновити сторінку
          </button>
          <Link to="/" className="button button--ghost">
            На головну
          </Link>
        </div>
      </div>
    </div>
  )
}
