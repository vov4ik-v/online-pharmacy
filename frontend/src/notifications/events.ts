const EVENT = 'pharmacy:notifications-changed'

export const notifyNotificationsChanged = () => window.dispatchEvent(new Event(EVENT))

export function onNotificationsChanged(handler: () => void) {
  window.addEventListener(EVENT, handler)
  return () => window.removeEventListener(EVENT, handler)
}
