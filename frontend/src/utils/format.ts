const priceFormat = new Intl.NumberFormat('uk-UA', { style: 'currency', currency: 'UAH', minimumFractionDigits: 2 })

export const formatPrice = (value: number) => priceFormat.format(value)

export const formatDistance = (km: number) => (km < 1 ? `${Math.round(km * 1000)} м` : `${km.toFixed(1)} км`)

const bonusFormat = new Intl.NumberFormat('uk-UA', { minimumFractionDigits: 2, maximumFractionDigits: 2 })

export const formatBonus = (value: number) => bonusFormat.format(value)
