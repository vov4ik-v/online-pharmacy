import { useEffect, useState } from 'react'

type Health = { status: string; time: string }

function App() {
  const [health, setHealth] = useState<Health | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    fetch('/api/health')
      .then((r) => (r.ok ? r.json() : Promise.reject(r.statusText)))
      .then(setHealth)
      .catch(() => setError('API недоступне'))
  }, [])

  return (
    <main className="container">
      <h1>Інтернет-аптека</h1>
      <p>Каталог медикаментів, замовлення з доставкою або самовивозом.</p>
      <p className="status">
        API: {health ? `${health.status} (${new Date(health.time).toLocaleTimeString()})` : error ?? 'перевірка…'}
      </p>
    </main>
  )
}

export default App
