import type { InputHTMLAttributes } from 'react'

interface Props extends InputHTMLAttributes<HTMLInputElement> {
  label: string
  name: string
  errors?: string[]
}

export function FormField({ label, name, errors, ...input }: Props) {
  const hasError = errors !== undefined && errors.length > 0
  return (
    <label className="field">
      <span className="field__label">{label}</span>
      <input name={name} className={hasError ? 'input input--error' : 'input'} aria-invalid={hasError} {...input} />
      {hasError && <span className="field__error">{errors.join(' ')}</span>}
    </label>
  )
}
