import { useState } from 'react'
import { Link, useLocation } from 'react-router'
import type { CartItem, RepeatOrderNote } from '../api/types'
import { MAX_QUANTITY_PER_ITEM } from '../cart/CartContext'
import { useCart } from '../cart/useCart'
import { QuantityStepper } from '../components/cart/QuantityStepper'
import { ProductBadges } from '../components/catalog/ProductBadges'
import { StatusMessage } from '../components/StatusMessage'
import { formatBonus, formatPrice } from '../utils/format'

export function CartPage() {
  const { cart, loading, busy, changeQuantity, remove, clear } = useCart()
  const [error, setError] = useState<string | null>(null)
  const [confirmClear, setConfirmClear] = useState(false)
  const repeat = useLocation().state as { repeatedFrom?: string; notes?: RepeatOrderNote[]; added?: number } | null

  if (!cart)
    return <StatusMessage loading={loading} error={loading ? null : new Error('Не вдалося завантажити кошик')} />

  const attempt = async (action: () => Promise<void>) => {
    setError(null)
    try {
      await action()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося оновити кошик')
    }
  }

  if (cart.items.length === 0) {
    return (
      <section className="card cart-empty">
        <h1>Кошик порожній</h1>
        <p className="muted">Додайте товари з каталогу, щоб оформити замовлення.</p>
        <Link to="/catalog" className="button">
          Перейти до каталогу
        </Link>
      </section>
    )
  }

  const { loyalty } = cart
  const freeDeliveryLeft =
    loyalty.freeDeliveryFrom && loyalty.courierFee > 0 ? loyalty.freeDeliveryFrom - cart.total : 0

  return (
    <div className="cart">
      <div className="page-head">
        <h1>Кошик</h1>
        {confirmClear ? (
          <div className="cart__confirm">
            <span>Видалити всі товари?</span>
            <button
              type="button"
              className="button button--small button--danger"
              disabled={busy}
              onClick={() => attempt(clear).then(() => setConfirmClear(false))}
            >
              Так, очистити
            </button>
            <button type="button" className="button button--small button--ghost" onClick={() => setConfirmClear(false)}>
              Скасувати
            </button>
          </div>
        ) : (
          <button type="button" className="button button--small button--ghost" onClick={() => setConfirmClear(true)}>
            Очистити кошик
          </button>
        )}
      </div>

      {repeat?.repeatedFrom && (
        <div className="notice notice--info repeat-notice">
          <p>
            Товари із замовлення {repeat.repeatedFrom} додано в кошик за поточними цінами (позицій: {repeat.added ?? 0}
            ).
          </p>
          {repeat.notes && repeat.notes.length > 0 && (
            <ul>
              {repeat.notes.map((n) => (
                <li key={n.productId}>
                  «{n.productName}»: {n.reason}
                </li>
              ))}
            </ul>
          )}
        </div>
      )}
      {error && <p className="status status--error">{error}</p>}

      <div className="cart__body">
        <ul className="cart__items">
          {cart.items.map((item) => (
            <CartLine
              key={item.productId}
              item={item}
              busy={busy}
              onQuantity={(q) => attempt(() => changeQuantity(item.productId, q))}
              onRemove={() => attempt(() => remove(item.productId))}
            />
          ))}
        </ul>

        <aside className="card cart__summary">
          <h2>Разом</h2>
          <dl className="summary">
            <dt>Товарів</dt>
            <dd>{cart.totalQuantity} шт.</dd>
            <dt>Сума</dt>
            <dd>{formatPrice(cart.subtotal)}</dd>
            {cart.promotionDiscount > 0 && (
              <>
                <dt>Акції</dt>
                <dd className="summary__discount">−{formatPrice(cart.promotionDiscount)}</dd>
              </>
            )}
            {cart.loyaltyDiscount > 0 && (
              <>
                <dt>Знижка ({loyalty.categoryName.toLowerCase()})</dt>
                <dd className="summary__discount">−{formatPrice(cart.loyaltyDiscount)}</dd>
              </>
            )}
            <dt className="summary__total">До сплати</dt>
            <dd className="summary__total">{formatPrice(cart.total)}</dd>
          </dl>

          <div className="cart__perks">
            <p>
              <strong>Категорія: {loyalty.categoryName}.</strong> {loyalty.discountDescription}.
            </p>
            <p>
              Буде нараховано <strong>{formatBonus(loyalty.bonusToAccrue)} бонусів</strong> (
              {Math.round(loyalty.bonusAccrualRate * 100)}% від суми).
            </p>
            <p>
              Доставка кур'єром: {loyalty.courierFee > 0 ? formatPrice(loyalty.courierFee) : 'безкоштовно'}
              {freeDeliveryLeft > 0 && <>, до безкоштовної ще {formatPrice(freeDeliveryLeft)}</>}. Самовивіз з аптеки
              безкоштовний.
            </p>
          </div>

          {cart.hasPrescriptionItems && (
            <p className="notice">У кошику є рецептурні препарати: під час оформлення потрібно буде додати рецепт.</p>
          )}

          <Link to="/checkout" className="button cart__checkout">
            Оформити замовлення
          </Link>
        </aside>
      </div>
    </div>
  )
}

interface LineProps {
  item: CartItem
  busy: boolean
  onQuantity: (quantity: number) => void
  onRemove: () => void
}

function CartLine({ item, busy, onQuantity, onRemove }: LineProps) {
  const max = Math.max(1, Math.min(MAX_QUANTITY_PER_ITEM, item.available))
  const shortage = item.quantity > item.available

  return (
    <li className="card cart-line">
      <div className="cart-line__info">
        <Link to={`/products/${item.productId}`} className="cart-line__name">
          {item.name}
        </Link>
        <p className="muted cart-line__meta">
          {item.manufacturerName} · {formatPrice(item.unitPrice)} / шт.
        </p>
        <ProductBadges requiresPrescription={item.requiresPrescription} isSocial={item.isSocial} inStock />
        {item.promotionTitle && <span className="badge badge--promo">Акція: {item.promotionTitle}</span>}
        {shortage && (
          <p className="field__error">
            {item.available === 0 ? 'Товар закінчився' : `Доступно лише ${item.available} шт.`}
          </p>
        )}
      </div>
      <QuantityStepper value={item.quantity} max={max} disabled={busy} onChange={onQuantity} />
      <div className="cart-line__price">
        {item.discount > 0 ? (
          <>
            <s className="muted">{formatPrice(item.lineTotal)}</s>
            <strong>{formatPrice(item.lineTotal - item.discount)}</strong>
          </>
        ) : (
          <strong>{formatPrice(item.lineTotal)}</strong>
        )}
      </div>
      <button type="button" className="cart-line__remove" aria-label="Видалити" disabled={busy} onClick={onRemove}>
        ✕
      </button>
    </li>
  )
}
