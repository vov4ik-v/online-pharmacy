import { loyaltyApi } from '../../api/loyalty'
import type { CustomerCategory } from '../../api/types'
import { useApi } from '../../api/useApi'
import { formatBonus, formatPrice } from '../../utils/format'
import { StatusMessage } from '../StatusMessage'

const categoryClass: Record<CustomerCategory, string> = {
  Regular: 'loyalty-card--regular',
  Social: 'loyalty-card--social',
  Premium: 'loyalty-card--premium',
}

const dateFormat = new Intl.DateTimeFormat('uk-UA', { dateStyle: 'short', timeStyle: 'short' })

const formatCardNumber = (value: string) => value.replace(/^(\d)(\d{6})(\d{6})$/, '$1 $2 $3')

export function LoyaltyCardPanel() {
  const { data: card, loading, error } = useApi((signal) => loyaltyApi.me(signal), 'loyalty-me')

  if (!card) return <StatusMessage loading={loading} error={error} />

  const { rules } = card

  return (
    <section className="loyalty">
      <div className={`loyalty-card ${categoryClass[rules.category]}`}>
        <div className="loyalty-card__top">
          <span>Бонусна картка</span>
          <span className="loyalty-card__category">{rules.categoryName}</span>
        </div>
        <p className="loyalty-card__balance">
          {formatBonus(card.bonusBalance)} <small>бонусів</small>
        </p>
        <p className="loyalty-card__number">{formatCardNumber(card.cardNumber)}</p>
      </div>

      <div className="card loyalty__rules">
        <h2>Ваші умови</h2>
        <ul>
          <li>{rules.discountDescription}</li>
          <li>Нарахування бонусів: {Math.round(rules.bonusAccrualRate * 100)}% від суми замовлення</li>
          <li>Бонусами можна оплатити до {Math.round(rules.maxRedeemShare * 100)}% замовлення (1 бонус = 1 грн)</li>
          <li>
            Доставка кур'єром:{' '}
            {rules.courierFee === 0
              ? 'безкоштовно'
              : `${formatPrice(rules.courierFee)}, безкоштовно від ${formatPrice(rules.freeDeliveryFrom ?? 0)}`}
          </li>
        </ul>
      </div>

      <div className="card loyalty__history">
        <h2>Історія бонусів</h2>
        {card.recentTransactions.length === 0 ? (
          <p className="muted">Операцій ще не було.</p>
        ) : (
          <div className="table-wrap">
            <table className="table">
              <thead>
                <tr>
                  <th>Дата</th>
                  <th>Операція</th>
                  <th className="table__num">Бонуси</th>
                  <th className="table__num">Баланс</th>
                </tr>
              </thead>
              <tbody>
                {card.recentTransactions.map((t) => (
                  <tr key={t.id}>
                    <td>{dateFormat.format(new Date(t.createdAt))}</td>
                    <td>{t.description}</td>
                    <td className={`table__num ${t.amount > 0 ? 'amount--plus' : 'amount--minus'}`}>
                      {t.amount > 0 ? '+' : '−'}
                      {formatBonus(Math.abs(t.amount))}
                    </td>
                    <td className="table__num">{formatBonus(t.balanceAfter)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </section>
  )
}
