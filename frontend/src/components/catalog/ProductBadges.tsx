interface Props {
  requiresPrescription: boolean
  isSocial: boolean
  inStock: boolean
}

export function ProductBadges({ requiresPrescription, isSocial, inStock }: Props) {
  return (
    <div className="badges">
      {requiresPrescription && <span className="badge badge--rx">За рецептом</span>}
      {isSocial && <span className="badge badge--social">Соціальний</span>}
      {!inStock && <span className="badge badge--out">Немає в наявності</span>}
    </div>
  )
}
