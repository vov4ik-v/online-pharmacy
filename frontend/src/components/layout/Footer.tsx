export function Footer() {
  return (
    <footer className="footer">
      <div className="container footer__inner">
        <span>© {new Date().getFullYear()} Інтернет-аптека</span>
        <span>Доставка кур'єром або самовивіз з аптеки поруч</span>
      </div>
    </footer>
  )
}
