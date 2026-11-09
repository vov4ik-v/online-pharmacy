import { useState, type FormEvent } from 'react'

interface Props {
  value: string
  onSearch: (value: string) => void
}

export function SearchBox({ value, onSearch }: Props) {
  const [text, setText] = useState(value)
  const [lastValue, setLastValue] = useState(value)

  if (value !== lastValue) {
    setLastValue(value)
    setText(value)
  }

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    onSearch(text.trim())
  }

  return (
    <form className="search-box" onSubmit={handleSubmit} role="search">
      <input
        className="input"
        type="search"
        placeholder="Назва або діюча речовина"
        value={text}
        onChange={(e) => setText(e.target.value)}
        aria-label="Пошук товарів"
      />
      <button className="button" type="submit">
        Знайти
      </button>
    </form>
  )
}
