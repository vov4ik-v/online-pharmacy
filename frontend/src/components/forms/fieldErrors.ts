import { ApiError } from '../../api/client'

export function fieldErrorsOf(error: unknown): Record<string, string[]> {
  if (!(error instanceof ApiError)) return {}
  const result: Record<string, string[]> = {}
  for (const [key, messages] of Object.entries(error.fieldErrors)) {
    const field = key.charAt(0).toLowerCase() + key.slice(1)
    result[field] = [...(result[field] ?? []), ...messages]
  }
  return result
}

export function generalErrorOf(error: unknown): string | null {
  if (!error) return null
  if (error instanceof ApiError && Object.keys(error.fieldErrors).length > 0) return null
  return error instanceof Error ? error.message : 'Сталася помилка'
}
