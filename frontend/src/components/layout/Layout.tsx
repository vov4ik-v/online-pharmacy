import { useEffect } from 'react'
import { Outlet, useMatches } from 'react-router'
import { setDocumentTitle } from '../../hooks/useDocumentTitle'
import { Footer } from './Footer'
import { Header } from './Header'

export interface RouteHandle {
  title?: string
}

export function Layout() {
  const matches = useMatches()
  const deepest = matches[matches.length - 1]
  const title = (deepest?.handle as RouteHandle | undefined)?.title

  useEffect(() => {
    if (title !== undefined) setDocumentTitle(title || null)
  }, [title])

  return (
    <div className="layout">
      <Header />
      <main className="main container">
        <Outlet />
      </main>
      <Footer />
    </div>
  )
}
