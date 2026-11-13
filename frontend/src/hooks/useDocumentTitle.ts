import { useEffect } from 'react'

export const APP_NAME = 'Інтернет-аптека'

export function setDocumentTitle(title?: string | null) {
  document.title = title ? `${title} · ${APP_NAME}` : APP_NAME
}

export function useDocumentTitle(title?: string | null) {
  useEffect(() => {
    if (title) setDocumentTitle(title)
  }, [title])
}
