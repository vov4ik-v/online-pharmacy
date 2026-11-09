interface Props {
  value: number
  max: number
  disabled?: boolean
  onChange: (value: number) => void
}

export function QuantityStepper({ value, max, disabled, onChange }: Props) {
  return (
    <div className="stepper" role="group" aria-label="Кількість">
      <button
        type="button"
        className="stepper__button"
        aria-label="Менше"
        disabled={disabled || value <= 1}
        onClick={() => onChange(value - 1)}
      >
        −
      </button>
      <span className="stepper__value" aria-live="polite">
        {value}
      </span>
      <button
        type="button"
        className="stepper__button"
        aria-label="Більше"
        disabled={disabled || value >= max}
        onClick={() => onChange(value + 1)}
      >
        +
      </button>
    </div>
  )
}
