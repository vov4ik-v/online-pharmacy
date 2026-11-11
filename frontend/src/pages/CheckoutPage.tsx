import { useEffect, useMemo, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { catalogApi } from '../api/catalog'
import { ApiError } from '../api/client'
import { ordersApi } from '../api/orders'
import { prescriptionsApi } from '../api/prescriptions'
import type { CheckoutIssue, CheckoutPayload, CheckoutPreview, DeliveryMethod, PaymentMethod } from '../api/types'
import { useApi } from '../api/useApi'
import { useAuth } from '../auth/useAuth'
import { useCart } from '../cart/useCart'
import { StatusMessage } from '../components/StatusMessage'
import { useUserLocation } from '../location/useUserLocation'
import { clearCheckoutPrefill, readCheckoutPrefill } from '../orders/checkoutPrefill'
import { formatBonus, formatDistance, formatPrice } from '../utils/format'

const today = () => new Date().toISOString().slice(0, 10)
const addDays = (date: string, days: number) => {
  const d = new Date(date)
  d.setDate(d.getDate() + days)
  return d.toISOString().slice(0, 10)
}

export function CheckoutPage() {
  const { user } = useAuth()
  const { cart, reload } = useCart()
  const navigate = useNavigate()
  const { userLocation } = useUserLocation()
  const location = userLocation?.location
  const pharmacies = useApi(
    (signal) => catalogApi.getPharmacies(location, signal),
    `checkout-pharmacies-${location?.lat}-${location?.lng}`,
  )

  const [prefill] = useState(readCheckoutPrefill)
  useEffect(() => clearCheckoutPrefill(), [])
  const [method, setMethod] = useState<DeliveryMethod>(prefill?.method ?? 'Courier')
  const [address, setAddress] = useState(prefill?.address ?? user?.deliveryAddress ?? '')
  const [pharmacyId, setPharmacyId] = useState<number | null>(prefill?.pharmacyId ?? null)
  const [recipientName, setRecipientName] = useState(prefill?.recipientName ?? user?.fullName ?? '')
  const [recipientPhone, setRecipientPhone] = useState(prefill?.recipientPhone ?? user?.phone ?? '')
  const [bonuses, setBonuses] = useState(0)
  const saved = useApi((signal) => prescriptionsApi.mine(signal), 'checkout-prescriptions')
  const usablePrescriptions = (saved.data ?? []).filter((p) => p.isValidToday && p.status !== 'Rejected')
  const [rxChoice, setRxChoice] = useState<number | 'new' | null>(null)
  const [rxNumber, setRxNumber] = useState('')
  const [rxDoctor, setRxDoctor] = useState('')
  const [rxIssuedOn, setRxIssuedOn] = useState(today())
  const [rxValidUntil, setRxValidUntil] = useState(addDays(today(), 30))
  const [paymentMethod, setPaymentMethod] = useState<PaymentMethod>('CashOnDelivery')
  const [cardNumber, setCardNumber] = useState('')
  const [cardHolder, setCardHolder] = useState('')
  const [comment, setComment] = useState('')

  const [preview, setPreview] = useState<CheckoutPreview | null>(null)
  const [previewError, setPreviewError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)
  const [submitIssues, setSubmitIssues] = useState<CheckoutIssue[]>([])
  const [submitError, setSubmitError] = useState<string | null>(null)

  const selectedPharmacyId = pharmacyId ?? pharmacies.data?.[0]?.id ?? null
  const needsPrescription = preview?.requiresPrescription ?? false
  const selectedRx = rxChoice ?? usablePrescriptions[0]?.id ?? 'new'

  const payload = useMemo<CheckoutPayload>(
    () => ({
      delivery:
        method === 'Courier'
          ? { method, city: 'Львів', address, recipientName, recipientPhone }
          : { method, pharmacyId: selectedPharmacyId ?? undefined, recipientName, recipientPhone },
      paymentMethod,
      card: paymentMethod === 'Card' ? { number: cardNumber, holder: cardHolder } : undefined,
      bonusesToRedeem: bonuses,
      prescriptionId: needsPrescription && selectedRx !== 'new' ? selectedRx : undefined,
      newPrescription:
        needsPrescription && selectedRx === 'new' && rxNumber.trim() && rxDoctor.trim()
          ? { number: rxNumber, doctorName: rxDoctor, issuedOn: rxIssuedOn, validUntil: rxValidUntil }
          : undefined,
      comment: comment.trim() || undefined,
    }),
    [
      method,
      address,
      recipientName,
      recipientPhone,
      selectedPharmacyId,
      paymentMethod,
      cardNumber,
      cardHolder,
      bonuses,
      needsPrescription,
      selectedRx,
      rxNumber,
      rxDoctor,
      rxIssuedOn,
      rxValidUntil,
      comment,
    ],
  )

  const previewKey = JSON.stringify({ ...payload, card: undefined, comment: undefined, cart: cart?.totalQuantity })

  useEffect(() => {
    let cancelled = false
    const timer = setTimeout(() => {
      ordersApi
        .preview(JSON.parse(previewKey) as CheckoutPayload)
        .then((result) => {
          if (cancelled) return
          setPreview(result)
          setPreviewError(null)
        })
        .catch((e: unknown) => {
          if (!cancelled) setPreviewError(e instanceof Error ? e.message : 'Не вдалося розрахувати замовлення')
        })
    }, 300)
    return () => {
      cancelled = true
      clearTimeout(timer)
    }
  }, [previewKey])

  if (cart && cart.items.length === 0 && !submitting) {
    return (
      <section className="card cart-empty">
        <h1>Немає що оформлювати</h1>
        <p className="muted">Кошик порожній.</p>
        <Link to="/catalog" className="button">
          Перейти до каталогу
        </Link>
      </section>
    )
  }

  const issues = submitIssues.length > 0 ? submitIssues : (preview?.issues ?? [])
  const cardMissing = paymentMethod === 'Card' && (!cardNumber.trim() || !cardHolder.trim())
  const canSubmit = preview !== null && issues.length === 0 && !cardMissing && !submitting

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    if (!canSubmit) return
    setSubmitting(true)
    setSubmitIssues([])
    setSubmitError(null)
    try {
      const order = await ordersApi.place(payload)
      await reload().catch(() => undefined)
      navigate(`/orders/${order.id}`, { state: { placed: true } })
    } catch (e) {
      if (e instanceof ApiError && e.issues.length > 0) setSubmitIssues(e.issues)
      else setSubmitError(e instanceof Error ? e.message : 'Не вдалося оформити замовлення')
      setSubmitting(false)
    }
  }

  const option = (m: DeliveryMethod) => preview?.deliveryOptions.find((o) => o.method === m)

  return (
    <form className="checkout" onSubmit={handleSubmit} noValidate>
      <div className="page-head">
        <h1>Оформлення замовлення</h1>
        <Link to="/cart">← Повернутися до кошика</Link>
      </div>

      <div className="checkout__body">
        <div className="checkout__steps">
          <section className="card checkout__section">
            <h2>1. Спосіб отримання</h2>
            <div className="choice-list">
              {(['Courier', 'Pickup'] as DeliveryMethod[]).map((m) => {
                const o = option(m)
                return (
                  <label key={m} className={method === m ? 'choice choice--active' : 'choice'}>
                    <input
                      type="radio"
                      name="delivery"
                      checked={method === m}
                      onChange={() => {
                        setMethod(m)
                        setSubmitIssues([])
                      }}
                    />
                    <span className="choice__title">
                      {m === 'Courier' ? 'Кур’єром по Львову' : 'Самовивіз з аптеки'}
                    </span>
                    <span className="choice__meta">
                      {o ? (o.fee > 0 ? formatPrice(o.fee) : 'Безкоштовно') : '…'} · {o?.estimate ?? ''}
                    </span>
                  </label>
                )
              })}
            </div>

            {method === 'Courier' ? (
              <div className="form-grid">
                <label className="field">
                  <span className="field__label">Місто</span>
                  <input className="input" value="Львів" disabled />
                </label>
                <label className="field field--wide">
                  <span className="field__label">Адреса (вулиця, будинок, квартира)</span>
                  <input
                    className="input"
                    value={address}
                    onChange={(e) => setAddress(e.target.value)}
                    placeholder="вул. Городоцька, 10, кв. 5"
                    maxLength={250}
                  />
                </label>
              </div>
            ) : (
              <div className="field">
                <span className="field__label">Аптека</span>
                <StatusMessage loading={pharmacies.loading && !pharmacies.data} error={pharmacies.error} />
                {pharmacies.data && (
                  <select
                    className="select"
                    value={selectedPharmacyId ?? ''}
                    onChange={(e) => setPharmacyId(Number(e.target.value))}
                  >
                    {pharmacies.data.map((p) => (
                      <option key={p.id} value={p.id}>
                        {p.name}, {p.address}
                        {p.distanceKm !== null ? ` (${formatDistance(p.distanceKm)})` : ''}
                      </option>
                    ))}
                  </select>
                )}
                {!location && (
                  <span className="form__hint">
                    Оберіть район на сторінці «Аптеки», щоб найближчі аптеки були першими.
                  </span>
                )}
              </div>
            )}

            <div className="form-grid">
              <label className="field">
                <span className="field__label">Отримувач</span>
                <input
                  className="input"
                  value={recipientName}
                  onChange={(e) => setRecipientName(e.target.value)}
                  maxLength={150}
                />
              </label>
              <label className="field">
                <span className="field__label">Телефон</span>
                <input
                  className="input"
                  type="tel"
                  value={recipientPhone}
                  onChange={(e) => setRecipientPhone(e.target.value)}
                  placeholder="+380…"
                  maxLength={30}
                />
              </label>
            </div>
          </section>

          {needsPrescription && (
            <section className="card checkout__section">
              <h2>2. Рецепт</h2>
              <p className="notice">
                У замовленні є рецептурні препарати. Вкажіть дані рецепта, оригінал покажете фармацевту під час
                отримання.
              </p>
              {usablePrescriptions.length > 0 && (
                <label className="field">
                  <span className="field__label">Рецепт</span>
                  <select
                    className="select"
                    value={selectedRx}
                    onChange={(e) => setRxChoice(e.target.value === 'new' ? 'new' : Number(e.target.value))}
                  >
                    {usablePrescriptions.map((p) => (
                      <option key={p.id} value={p.id}>
                        №{p.number}, {p.doctorName} (до {p.validUntil})
                      </option>
                    ))}
                    <option value="new">Ввести новий рецепт</option>
                  </select>
                </label>
              )}
              {selectedRx === 'new' && (
                <div className="form-grid">
                  <label className="field">
                    <span className="field__label">Номер рецепта</span>
                    <input
                      className="input"
                      value={rxNumber}
                      onChange={(e) => setRxNumber(e.target.value)}
                      maxLength={50}
                    />
                  </label>
                  <label className="field">
                    <span className="field__label">Лікар</span>
                    <input
                      className="input"
                      value={rxDoctor}
                      onChange={(e) => setRxDoctor(e.target.value)}
                      placeholder="Прізвище та ініціали"
                      maxLength={150}
                    />
                  </label>
                  <label className="field">
                    <span className="field__label">Дата виписки</span>
                    <input
                      className="input"
                      type="date"
                      value={rxIssuedOn}
                      onChange={(e) => setRxIssuedOn(e.target.value)}
                    />
                  </label>
                  <label className="field">
                    <span className="field__label">Дійсний до</span>
                    <input
                      className="input"
                      type="date"
                      value={rxValidUntil}
                      onChange={(e) => setRxValidUntil(e.target.value)}
                    />
                  </label>
                </div>
              )}
            </section>
          )}

          <section className="card checkout__section">
            <h2>{needsPrescription ? '3' : '2'}. Бонуси та оплата</h2>
            {preview && preview.bonusBalance > 0 ? (
              <div className="bonus-input">
                <label className="field">
                  <span className="field__label">
                    Списати бонусів (на картці {formatBonus(preview.bonusBalance)}, можна до{' '}
                    {formatBonus(preview.maxBonusesToRedeem)})
                  </span>
                  <input
                    className="input"
                    type="number"
                    min={0}
                    max={preview.maxBonusesToRedeem}
                    step="0.01"
                    value={bonuses}
                    onChange={(e) =>
                      setBonuses(Math.min(Math.max(Number(e.target.value) || 0, 0), preview.maxBonusesToRedeem))
                    }
                  />
                </label>
                <button
                  type="button"
                  className="button button--small button--ghost"
                  onClick={() => setBonuses(preview.maxBonusesToRedeem)}
                >
                  Максимум
                </button>
              </div>
            ) : (
              <p className="muted">На картці поки немає бонусів.</p>
            )}

            <div className="choice-list">
              {(['CashOnDelivery', 'Card'] as PaymentMethod[]).map((m) => (
                <label key={m} className={paymentMethod === m ? 'choice choice--active' : 'choice'}>
                  <input
                    type="radio"
                    name="payment"
                    checked={paymentMethod === m}
                    onChange={() => setPaymentMethod(m)}
                  />
                  <span className="choice__title">{m === 'Card' ? 'Карткою онлайн' : 'Під час отримання'}</span>
                  <span className="choice__meta">{m === 'Card' ? 'Visa / Mastercard' : 'Готівкою або карткою'}</span>
                </label>
              ))}
            </div>

            {paymentMethod === 'Card' && (
              <div className="form-grid">
                <label className="field">
                  <span className="field__label">Номер картки</span>
                  <input
                    className="input"
                    inputMode="numeric"
                    autoComplete="cc-number"
                    value={cardNumber}
                    onChange={(e) => setCardNumber(e.target.value)}
                    placeholder="4242 4242 4242 4242"
                    maxLength={23}
                  />
                </label>
                <label className="field">
                  <span className="field__label">Власник картки</span>
                  <input
                    className="input"
                    autoComplete="cc-name"
                    value={cardHolder}
                    onChange={(e) => setCardHolder(e.target.value)}
                    placeholder="IVAN PETRENKO"
                    maxLength={100}
                  />
                </label>
                <p className="form__hint field--wide">
                  Тестовий платіжний шлюз: 4242 4242 4242 4242 проходить, 4000 0000 0000 0002 відхиляється.
                </p>
              </div>
            )}

            <label className="field">
              <span className="field__label">Коментар до замовлення</span>
              <textarea
                className="input textarea"
                value={comment}
                onChange={(e) => setComment(e.target.value)}
                maxLength={500}
                rows={2}
              />
            </label>
          </section>
        </div>

        <aside className="card cart__summary">
          <h2>Ваше замовлення</h2>
          {!preview && <StatusMessage loading={!previewError} error={previewError ? new Error(previewError) : null} />}
          {preview && (
            <>
              <ul className="checkout__lines">
                {preview.lines.map((l) => (
                  <li key={l.productId}>
                    <span>
                      {l.name} × {l.quantity}
                    </span>
                    <span>{formatPrice(l.total)}</span>
                  </li>
                ))}
              </ul>
              <dl className="summary">
                <dt>Сума</dt>
                <dd>{formatPrice(preview.subtotal)}</dd>
                {preview.promotionDiscount > 0 && (
                  <>
                    <dt>Акції</dt>
                    <dd className="summary__discount">−{formatPrice(preview.promotionDiscount)}</dd>
                  </>
                )}
                {preview.loyaltyDiscount > 0 && (
                  <>
                    <dt>Знижка категорії</dt>
                    <dd className="summary__discount">−{formatPrice(preview.loyaltyDiscount)}</dd>
                  </>
                )}
                {preview.bonusesRedeemed > 0 && (
                  <>
                    <dt>Бонусами</dt>
                    <dd className="summary__discount">−{formatPrice(preview.bonusesRedeemed)}</dd>
                  </>
                )}
                <dt>Доставка</dt>
                <dd>{preview.deliveryFee > 0 ? formatPrice(preview.deliveryFee) : 'безкоштовно'}</dd>
                <dt className="summary__total">До сплати</dt>
                <dd className="summary__total">{formatPrice(preview.total)}</dd>
              </dl>
              <p className="muted checkout__accrual">
                Після виконання замовлення буде нараховано {formatBonus(preview.bonusesToAccrue)} бонусів.
              </p>
            </>
          )}

          {issues.length > 0 && (
            <ul className="checkout__issues" role="alert">
              {issues.map((i, index) => (
                <li key={`${i.code}-${index}`}>{i.message}</li>
              ))}
            </ul>
          )}
          {submitError && <p className="status status--error">{submitError}</p>}
          {previewError && preview && <p className="status status--error">{previewError}</p>}

          <button type="submit" className="button cart__checkout" disabled={!canSubmit}>
            {submitting ? 'Оформлюємо…' : `Підтвердити замовлення${preview ? ` на ${formatPrice(preview.total)}` : ''}`}
          </button>
          {cardMissing && <p className="form__hint">Введіть дані картки.</p>}
        </aside>
      </div>
    </form>
  )
}
