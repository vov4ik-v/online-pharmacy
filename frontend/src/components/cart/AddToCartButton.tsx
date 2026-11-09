import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router'
import { useAuth } from '../../auth/useAuth'
import { useCart } from '../../cart/useCart'

interface Props {
  productId: number
  quantity?: number
  inStock: boolean
  compact?: boolean
}

export function AddToCartButton({ productId, quantity = 1, inStock, compact }: Props) {
  const { user } = useAuth()
  const { cart, add, busy } = useCart()
  const navigate = useNavigate()
  const location = useLocation()
  const [error, setError] = useState<string | null>(null)
  const [added, setAdded] = useState(false)

  useEffect(() => {
    if (!added) return
    const timer = setTimeout(() => setAdded(false), 2000)
    return () => clearTimeout(timer)
  }, [added])

  if (user && user.role !== 'Customer') return null

  const inCart = cart?.items.find((i) => i.productId === productId)?.quantity ?? 0
  const className = compact ? 'button button--small' : 'button'

  const handleClick = async () => {
    if (!user) {
      navigate('/login', { state: { from: location.pathname + location.search } })
      return
    }
    setError(null)
    try {
      await add(productId, quantity)
      setAdded(true)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Не вдалося додати товар')
    }
  }

  return (
    <div className="add-to-cart">
      <button type="button" className={className} disabled={!inStock || busy} onClick={handleClick}>
        {!inStock ? 'Немає в наявності' : added ? '✓ Додано' : 'У кошик'}
      </button>
      {inCart > 0 && !compact && (
        <Link to="/cart" className="add-to-cart__hint">
          У кошику: {inCart} шт.
        </Link>
      )}
      {error && <p className="field__error">{error}</p>}
    </div>
  )
}
