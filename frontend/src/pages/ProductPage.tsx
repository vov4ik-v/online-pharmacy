import { useState } from 'react'
import { Link, useParams } from 'react-router'
import { catalogApi } from '../api/catalog'
import { ApiError } from '../api/client'
import { useApi } from '../api/useApi'
import { MAX_QUANTITY_PER_ITEM } from '../cart/CartContext'
import { AddToCartButton } from '../components/cart/AddToCartButton'
import { QuantityStepper } from '../components/cart/QuantityStepper'
import { NotifyWhenAvailable } from '../components/catalog/NotifyWhenAvailable'
import { AvailabilityList } from '../components/catalog/AvailabilityList'
import { ProductBadges } from '../components/catalog/ProductBadges'
import { ProductImage } from '../components/catalog/ProductCard'
import { LocationPicker } from '../components/LocationPicker'
import { StatusMessage } from '../components/StatusMessage'
import { useDocumentTitle } from '../hooks/useDocumentTitle'
import { useUserLocation } from '../location/useUserLocation'
import { formatPrice } from '../utils/format'
import { NotFoundPage } from './NotFoundPage'

const typeNames = { Medicine: 'Лікарський засіб', Vitamin: 'Вітаміни та добавки', MedicalDevice: 'Медичний виріб' }

export function ProductPage() {
  const id = Number(useParams().id)
  const [quantity, setQuantity] = useState(1)
  const product = useApi((signal) => catalogApi.getProduct(id, signal), `product-${id}`)
  useDocumentTitle(product.data?.name)
  const { userLocation, locating, error: locationError, setLocation, detect } = useUserLocation()
  const location = userLocation?.location
  const availability = useApi(
    (signal) => catalogApi.getAvailability(id, location, signal),
    `availability-${id}-${location?.lat}-${location?.lng}`,
  )

  if (!Number.isInteger(id) || (product.error instanceof ApiError && product.error.status === 404)) {
    return <NotFoundPage />
  }

  const p = product.data
  if (!p) return <StatusMessage loading={product.loading} error={product.error} />

  return (
    <article className="product-page">
      <nav className="breadcrumbs" aria-label="Шлях">
        <Link to="/catalog">Каталог</Link>
        {p.categoryPath.map((c) => (
          <span key={c.id}>
            <span className="breadcrumbs__sep">›</span>
            <Link to={`/catalog?categoryId=${c.id}`}>{c.name}</Link>
          </span>
        ))}
      </nav>

      <div className="product-page__main">
        <div className="card product-page__image">
          <ProductImage type={p.type} imageUrl={p.imageUrl} name={p.name} />
        </div>

        <div className="product-page__info">
          <ProductBadges
            requiresPrescription={p.requiresPrescription}
            isSocial={p.isSocial}
            inStock={p.totalAvailable > 0}
          />
          <h1>{p.name}</h1>
          <p className="muted">
            {typeNames[p.type]} · {p.manufacturer.name} ({p.manufacturer.country})
          </p>
          <p className="product-page__price">{formatPrice(p.price)}</p>
          <p className={p.totalAvailable > 0 ? 'stock stock--in' : 'stock stock--out'}>
            {p.totalAvailable > 0
              ? `В наявності в ${p.pharmaciesInStock} ${p.pharmaciesInStock === 1 ? 'аптеці' : 'аптеках'}`
              : 'Немає в наявності'}
          </p>
          {p.totalAvailable > 0 && (
            <div className="product-page__buy">
              <QuantityStepper
                value={quantity}
                max={Math.min(MAX_QUANTITY_PER_ITEM, p.totalAvailable)}
                onChange={setQuantity}
              />
              <AddToCartButton productId={p.id} quantity={quantity} inStock />
            </div>
          )}
          {p.totalAvailable === 0 && <NotifyWhenAvailable productId={p.id} />}
          {p.requiresPrescription && (
            <p className="notice">
              Препарат відпускається за рецептом лікаря. Під час отримання потрібно пред'явити рецепт.
            </p>
          )}
          {p.isSocial && (
            <p className="notice notice--info">
              Препарат соціальної програми: для клієнтів соціальної категорії діє знижка.
            </p>
          )}

          {Object.keys(p.attributes).length > 0 && (
            <dl className="details product-page__attributes">
              {Object.entries(p.attributes).map(([name, value]) => (
                <div key={name} className="details__row">
                  <dt>{name}</dt>
                  <dd>{value}</dd>
                </div>
              ))}
            </dl>
          )}
        </div>
      </div>

      {p.description && (
        <section className="card product-page__section">
          <h2>Опис</h2>
          <p>{p.description}</p>
        </section>
      )}

      <section className="card product-page__section">
        <div className="product-page__section-head">
          <h2>Наявність в аптеках</h2>
          <LocationPicker
            value={userLocation}
            locating={locating}
            error={locationError}
            onChange={setLocation}
            onDetect={detect}
          />
        </div>
        {!location && (
          <p className="muted">Оберіть район або визначте місцезнаходження, щоб побачити найближчі аптеки.</p>
        )}
        <StatusMessage
          loading={availability.loading && !availability.data}
          error={availability.error}
          empty={availability.data?.length === 0}
          emptyText="Зараз товару немає в жодній аптеці мережі."
        />
        {availability.data && availability.data.length > 0 && <AvailabilityList items={availability.data} />}
      </section>
    </article>
  )
}
