import { useState, type FormEvent } from 'react'
import { useAuth } from '../../auth/useAuth'
import { FormField } from '../../components/forms/FormField'
import { fieldErrorsOf, generalErrorOf } from '../../components/forms/fieldErrors'

const roleNames = { Customer: 'Клієнт', Pharmacist: 'Фармацевт', Admin: 'Адміністратор' } as const

export function ProfilePage() {
  const { user, updateProfile } = useAuth()
  const [fullName, setFullName] = useState(user?.fullName ?? '')
  const [phone, setPhone] = useState(user?.phone ?? '')
  const [city, setCity] = useState(user?.deliveryCity ?? 'Львів')
  const [address, setAddress] = useState(user?.deliveryAddress ?? '')
  const [saving, setSaving] = useState(false)
  const [saved, setSaved] = useState(false)
  const [error, setError] = useState<unknown>(null)

  if (!user) return null
  const isCustomer = user.role === 'Customer'
  const errors = fieldErrorsOf(error)

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setSaving(true)
    setSaved(false)
    setError(null)
    try {
      await updateProfile({
        fullName: fullName.trim(),
        phone: phone.trim() || undefined,
        deliveryCity: isCustomer ? city.trim() || undefined : undefined,
        deliveryAddress: isCustomer ? address.trim() || undefined : undefined,
      })
      setSaved(true)
    } catch (e) {
      setError(e)
    } finally {
      setSaving(false)
    }
  }

  return (
    <section className="card account">
      <h1>Профіль</h1>
      <dl className="details">
        <dt>Email</dt>
        <dd>{user.email}</dd>
        <dt>Роль</dt>
        <dd>{roleNames[user.role]}</dd>
      </dl>

      <form className="form" onSubmit={handleSubmit} noValidate>
        <FormField
          label="Ім'я та прізвище"
          name="fullName"
          value={fullName}
          onChange={(e) => setFullName(e.target.value)}
          errors={errors.fullName}
          required
          maxLength={150}
        />
        <FormField
          label="Телефон"
          name="phone"
          type="tel"
          value={phone}
          onChange={(e) => setPhone(e.target.value)}
          errors={errors.phone}
          placeholder="+380…"
          maxLength={30}
        />
        {isCustomer && (
          <>
            <FormField
              label="Місто доставки"
              name="deliveryCity"
              value={city}
              onChange={(e) => setCity(e.target.value)}
              errors={errors.deliveryCity}
              maxLength={80}
            />
            <FormField
              label="Адреса доставки за замовчуванням"
              name="deliveryAddress"
              value={address}
              onChange={(e) => setAddress(e.target.value)}
              errors={errors.deliveryAddress}
              placeholder="вул. Городоцька, 10, кв. 5"
              maxLength={250}
            />
          </>
        )}
        {generalErrorOf(error) && <p className="form__error">{generalErrorOf(error)}</p>}
        {saved && <p className="status">Зміни збережено.</p>}
        <button type="submit" className="button" disabled={saving}>
          {saving ? 'Збереження…' : 'Зберегти'}
        </button>
      </form>
    </section>
  )
}
