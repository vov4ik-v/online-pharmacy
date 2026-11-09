import { useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router'
import { useAuth } from '../auth/useAuth'
import { FormField } from '../components/forms/FormField'
import { fieldErrorsOf, generalErrorOf } from '../components/forms/fieldErrors'

interface RegisterForm {
  fullName: string
  email: string
  phone: string
  password: string
  confirmPassword: string
}

const emptyForm: RegisterForm = { fullName: '', email: '', phone: '', password: '', confirmPassword: '' }

export function RegisterPage() {
  const { user, register } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const from = (location.state as { from?: string } | null)?.from ?? '/'

  const [form, setForm] = useState<RegisterForm>(emptyForm)
  const [error, setError] = useState<unknown>(null)
  const [mismatch, setMismatch] = useState(false)
  const [submitting, setSubmitting] = useState(false)

  if (user) return <Navigate to={from} replace />

  const update = (field: keyof RegisterForm) => (e: React.ChangeEvent<HTMLInputElement>) =>
    setForm((f) => ({ ...f, [field]: e.target.value }))

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    if (form.password !== form.confirmPassword) {
      setMismatch(true)
      return
    }
    setMismatch(false)
    setSubmitting(true)
    try {
      await register({
        fullName: form.fullName,
        email: form.email,
        phone: form.phone || undefined,
        password: form.password,
      })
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
      <h1>Реєстрація</h1>
      <form className="form" onSubmit={handleSubmit} noValidate>
        <FormField
          label="Ім'я та прізвище"
          name="fullName"
          autoComplete="name"
          value={form.fullName}
          onChange={update('fullName')}
          errors={fieldErrors.fullName}
          required
        />
        <FormField
          label="Email"
          name="email"
          type="email"
          autoComplete="email"
          value={form.email}
          onChange={update('email')}
          errors={fieldErrors.email}
          required
        />
        <FormField
          label="Телефон (необов'язково)"
          name="phone"
          type="tel"
          autoComplete="tel"
          placeholder="+380…"
          value={form.phone}
          onChange={update('phone')}
          errors={fieldErrors.phone}
        />
        <FormField
          label="Пароль"
          name="password"
          type="password"
          autoComplete="new-password"
          value={form.password}
          onChange={update('password')}
          errors={fieldErrors.password}
          required
        />
        <p className="muted form__hint">Щонайменше 8 символів, літери й цифри.</p>
        <FormField
          label="Повторіть пароль"
          name="confirmPassword"
          type="password"
          autoComplete="new-password"
          value={form.confirmPassword}
          onChange={update('confirmPassword')}
          errors={mismatch ? ['Паролі не збігаються.'] : undefined}
          required
        />
        {generalError && <p className="form__error">{generalError}</p>}
        <button className="button" type="submit" disabled={submitting}>
          {submitting ? 'Реєстрація…' : 'Зареєструватися'}
        </button>
      </form>
      <p className="muted">
        Вже є акаунт? <Link to="/login" state={location.state}>Увійти</Link>
      </p>
    </section>
  )
}
