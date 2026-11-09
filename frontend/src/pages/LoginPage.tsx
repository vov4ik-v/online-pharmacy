import { useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router'
import { useAuth } from '../auth/useAuth'
import { FormField } from '../components/forms/FormField'
import { fieldErrorsOf, generalErrorOf } from '../components/forms/fieldErrors'

export function LoginPage() {
  const { user, login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const from = (location.state as { from?: string } | null)?.from ?? '/'

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<unknown>(null)
  const [submitting, setSubmitting] = useState(false)

  if (user) return <Navigate to={from} replace />

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setSubmitting(true)
    setError(null)
    try {
      await login({ email, password })
      navigate(from, { replace: true })
    } catch (e) {
      setError(e)
    } finally {
      setSubmitting(false)
    }
  }

  const fieldErrors = fieldErrorsOf(error)
  const generalError = generalErrorOf(error)

  return (
    <section className="auth-card card">
      <h1>Вхід</h1>
      <form className="form" onSubmit={handleSubmit} noValidate>
        <FormField
          label="Email"
          name="email"
          type="email"
          autoComplete="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          errors={fieldErrors.email}
          required
        />
        <FormField
          label="Пароль"
          name="password"
          type="password"
          autoComplete="current-password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          errors={fieldErrors.password}
          required
        />
        {generalError && <p className="form__error">{generalError}</p>}
        <button className="button" type="submit" disabled={submitting}>
          {submitting ? 'Вхід…' : 'Увійти'}
        </button>
      </form>
      <p className="muted">
        Немає акаунта? <Link to="/register" state={location.state}>Зареєструватися</Link>
      </p>
    </section>
  )
}
