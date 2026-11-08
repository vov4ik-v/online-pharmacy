interface Props {
  loading?: boolean
  error?: Error | null
  empty?: boolean
  emptyText?: string
}

export function StatusMessage({ loading, error, empty, emptyText = 'Нічого не знайдено' }: Props) {
  if (loading) return <p className="status">Завантаження…</p>
  if (error) return <p className="status status--error">{error.message}</p>
  if (empty) return <p className="status">{emptyText}</p>
  return null
}
