import { Outlet } from 'react-router'
import { Footer } from './Footer'
import { Header } from './Header'

export function Layout() {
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
