import { Link } from 'react-router'
import type { ProductListItem, ProductType } from '../../api/types'
import { formatPrice } from '../../utils/format'
import { AddToCartButton } from '../cart/AddToCartButton'
import { ProductBadges } from './ProductBadges'

const typeIcon: Record<ProductType, string> = {
  Medicine: '💊',
  Vitamin: '🍊',
  MedicalDevice: '🩺',
}

export function ProductImage({ type, imageUrl, name }: { type: ProductType; imageUrl: string | null; name: string }) {
  if (imageUrl) return <img className="product-image" src={imageUrl} alt={name} />
  return (
    <div className="product-image product-image--placeholder" aria-hidden="true">
      {typeIcon[type]}
    </div>
  )
}

export function ProductCard({ product }: { product: ProductListItem }) {
  return (
    <article className="card product-card">
      <Link to={`/products/${product.id}`} className="product-card__link">
        <ProductImage type={product.type} imageUrl={product.imageUrl} name={product.name} />
        <ProductBadges
          requiresPrescription={product.requiresPrescription}
          isSocial={product.isSocial}
          inStock={product.inStock}
        />
        <h3 className="product-card__name">{product.name}</h3>
        <p className="product-card__meta muted">{product.manufacturerName}</p>
      </Link>
      <div className="product-card__footer">
        <p className="product-card__price">{formatPrice(product.price)}</p>
        <AddToCartButton productId={product.id} inStock={product.inStock} compact />
      </div>
    </article>
  )
}
